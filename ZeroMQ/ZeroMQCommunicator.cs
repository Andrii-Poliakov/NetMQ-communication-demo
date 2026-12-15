using System;
using System.Collections.Generic;

namespace ZeroMQ
{
    public sealed class ZeroMQCommunicator : IDisposable
    {
        // Event handler delegate for data received from any endpoint
        public delegate void DataReceivedEventHandler(object sender, string name, object dataObject);

        // Internal storage of endpoints by name
        private readonly Dictionary<string, IZeroMqEndpoint> _endpoints = new Dictionary<string, IZeroMqEndpoint>(StringComparer.OrdinalIgnoreCase);

        // keep handlers so we can unsubscribe later
        private readonly Dictionary<string, EventHandler<object>> _rxHandlers = new Dictionary<string, EventHandler<object>>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, EventHandler<ZeroMQReplier.ZeroMqRequestReceivedEventArgs>> _repHandlers = new(StringComparer.OrdinalIgnoreCase);

        // Synchronization object
        private readonly object _sync = new object();

        // Disposal flag
        private bool _disposed;

        /// <summary> Occurs when data is received. </summary>
        public event DataReceivedEventHandler DataReceived;

        public event EventHandler<(string name, Guid correlationId, object payload)> RequestReceived;

        /// <summary>
        /// Unified endpoint registration by kind.
        /// For Puller we BIND to address (e.g. "tcp://*:5555"), for Pusher we CONNECT (e.g. "tcp://host:5555").
        /// Extend factory as new kinds appear.
        /// </summary>
        public IZeroMqEndpoint Add(EndpointKind kind, string name, string address)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Address is required.", nameof(address));
            
            ThrowIfDisposed();

            IZeroMqEndpoint endpoint = CreateEndpoint(kind, name, address);

            lock (_sync)
            {
                if (_endpoints.ContainsKey(name))
                    throw new InvalidOperationException($"Endpoint '{name}' already exists.");
                
                _endpoints.Add(name, endpoint);
            }

            // Wire receiver event once (outside lock)
            if (endpoint is IZeroMqReceiver rx)
            {
                // create handler instance and store it for future unsubscribe
                EventHandler<object> h = 
                    (s, payload) => DataReceived?.Invoke(this, name, payload);
                rx.DataReceived += h;
                _rxHandlers[name] = h;
            }

            if (endpoint is IZeroMqReplier rep)
            {
                EventHandler<ZeroMQReplier.ZeroMqRequestReceivedEventArgs> h =
                    (s, e) => RequestReceived?.Invoke(this, (name, e.CorrelationId, e.Payload));
                rep.RequestReceived += h;
                _repHandlers[name] = h;
            }

            return endpoint;
        }

        public IZeroMqEndpoint Add(EndpointKind kind, string name, int port)
        {
            if (port <= 0 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            string address = kind switch
            {
                EndpointKind.Puller => $"tcp://*:{port}",                                       // BIND
                EndpointKind.Pusher => $"tcp://{System.Net.IPAddress.Loopback}:{port}",         // CONNECT
                EndpointKind.Replier => $"tcp://*:{port}",                                      // BIND
                EndpointKind.Requester => $"tcp://{System.Net.IPAddress.Loopback}:{port}",      // CONNECT
                EndpointKind.PairBind => $"tcp://*:{port}",                                     // BIND
                EndpointKind.PairConnect => $"tcp://{System.Net.IPAddress.Loopback}:{port}",    // CONNECT
                _ => throw new NotSupportedException($"Endpoint kind '{kind}' is not supported yet."),
                };
            return Add(kind, name, address);
        }


        public IZeroMqEndpoint AddPuller(string name, string bindAddress) =>
            Add(EndpointKind.Puller, name, bindAddress);

        public IZeroMqEndpoint AddPuller(string name, int port) =>
            Add(EndpointKind.Puller, name, port);

        public IZeroMqEndpoint AddPusher(string name, string connectAddress) =>
            Add(EndpointKind.Pusher, name, connectAddress);

        public IZeroMqEndpoint AddPusher(string name, int port) =>
            Add(EndpointKind.Pusher, name, port);

        public IZeroMqEndpoint AddPairBind(string name, string address) =>
            Add(EndpointKind.PairBind, name, address);

        public IZeroMqEndpoint AddPairBind(string name, int port) =>
            Add(EndpointKind.PairBind, name, port);

        public IZeroMqEndpoint AddPairConnect(string name, string address) =>
            Add(EndpointKind.PairConnect, name, address);

        public IZeroMqEndpoint AddPairConnect(string name, int port) =>
            Add(EndpointKind.PairConnect, name, port);


        public IZeroMqEndpoint AddReplier(string name, string bindAddress) =>
            Add(EndpointKind.Replier, name, bindAddress);

        public IZeroMqEndpoint AddReplier(string name, int port) =>
            Add(EndpointKind.Replier, name, port);

        public IZeroMqEndpoint AddRequester(string name, string connectAddress) =>
            Add(EndpointKind.Requester, name, connectAddress);

        public IZeroMqEndpoint AddRequester(string name, int port) =>
            Add(EndpointKind.Requester, name, port);



        public void Start(string name) => GetEndpoint(name).Start();

        public void Stop(string name) => GetEndpoint(name).Stop();

        public void StartAll() => ForEach(ep => ep.Start());

        public void StopAll() => ForEach(ep => ep.Stop());



        public void SendMessage(string name, object messageObject)
        {
            var ep = GetEndpoint(name);
            if (ep is IZeroMqSender sender)
                sender.Send(messageObject);
            else
                throw new InvalidOperationException($"Endpoint '{name}' is not a sender ({ep.Kind}).");
        }

        public object Request(string requesterName, object request, TimeSpan? timeout = null)
        {
            var ep = GetEndpoint(requesterName);
            if (ep is ZeroMQRequester req)
                return req.Request(request, timeout ?? TimeSpan.FromSeconds(5));
            throw new InvalidOperationException($"Endpoint '{requesterName}' is not a requester ({ep.Kind}).");
        }

        public bool TryRequest(string requesterName, object request, TimeSpan timeout,
                               out object response, out Exception error)
        {
            var ep = GetEndpoint(requesterName);
            if (ep is ZeroMQRequester req)
                return req.TryRequest(request, timeout, out response, out error);
            response = null;
            error = new InvalidOperationException($"Endpoint '{requesterName}' is not a requester ({ep.Kind}).");
            return false;
        }

        public void Reply(string replierName, Guid correlationId, object reply)
        {
            var ep = GetEndpoint(replierName);
            if (ep is ZeroMQReplier rep)
            {
                rep.SendReply(correlationId, reply);
                return;
            }
            throw new InvalidOperationException($"Endpoint '{replierName}' is not a replier ({ep.Kind}).");
        }



        public void Remove(string name)
        {
            IZeroMqEndpoint ep;
            EventHandler<object> h = null;

            lock (_sync)
            {
                ThrowIfDisposed();

                if (!_endpoints.TryGetValue(name, out ep))
                    throw new KeyNotFoundException($"Endpoint '{name}' not found.");

                // unsubscribe first (inside lock)
                if (ep is IZeroMqReceiver rx 
                    && _rxHandlers.TryGetValue(name, out h))
                {
                    rx.DataReceived -= h;
                    _rxHandlers.Remove(name);
                }

                // unsubscribe replier handler
                if (ep is IZeroMqReplier rep
                    && _repHandlers.TryGetValue(name, out var rh))
                {
                    rep.RequestReceived -= rh;
                    _repHandlers.Remove(name);
                }

                _endpoints.Remove(name);
            }
            try { ep.Stop(); } catch { }
            ep.Dispose();
        }

        // ------- internals -------

        private IZeroMqEndpoint CreateEndpoint(EndpointKind kind, string name, string address)
        {
            switch (kind)
            {
                case EndpointKind.Pusher: return new ZeroMQPusher(name, address);           // CONNECT to address
                case EndpointKind.Puller: return new ZeroMQPuller(name, address);           // BIND to address
                case EndpointKind.Requester: return new ZeroMQRequester(name, address);     // CONNECT to address
                case EndpointKind.Replier: return new ZeroMQReplier(name, address);         // BIND to address
                case EndpointKind.PairConnect: return new ZeroMQPair(name, address, EndpointKind.PairConnect); // CONNECT to address
                case EndpointKind.PairBind: return new ZeroMQPair(name, address, EndpointKind.PairBind); // BIND to address
                default:
                    throw new NotSupportedException($"Endpoint kind '{kind}' is not supported yet.");
            }
        }

        private IZeroMqEndpoint GetEndpoint(string name)
        {
            lock (_sync)
            {
                ThrowIfDisposed();
                if (!_endpoints.TryGetValue(name, out var ep))
                    throw new KeyNotFoundException($"Endpoint '{name}' not found.");
                return ep;
            }
        }

        private void ForEach(Action<IZeroMqEndpoint> action)
        {
            List<IZeroMqEndpoint> snapshot;
            lock (_sync)
            {
                ThrowIfDisposed();
                snapshot = new List<IZeroMqEndpoint>(_endpoints.Values);
            }
            foreach (var ep in snapshot) action(ep);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ZeroMQCommunicator));
        }

        public void Dispose()
        {
            if (_disposed) return;

            List<(IZeroMqEndpoint ep, EventHandler<object> h)> snapshotRx = new();
            List<(IZeroMqEndpoint ep, EventHandler<ZeroMQReplier.ZeroMqRequestReceivedEventArgs> h)> snapshotRep = new();

            lock (_sync)
            {
                foreach (var kv in _endpoints)
                {
                    var name = kv.Key;
                    var ep = kv.Value;

                    if (ep is IZeroMqReceiver rx 
                        && _rxHandlers.TryGetValue(name, out var h))
                        snapshotRx.Add((ep, h));
                    if (ep is IZeroMqReplier rep
                        && _repHandlers.TryGetValue(name, out var rh))
                        snapshotRep.Add((ep, rh));
                }

                _disposed = true;
            }

            // Unsubscribe + stop + dispose outside lock
            foreach (var (ep, h) in snapshotRx)
            {
                try
                {
                    if (ep is IZeroMqReceiver rx) rx.DataReceived -= h;
                }
                catch { }
            }

            // Unsubscribe replier handlers
            foreach (var (ep, h) in snapshotRep)
            {
                try
                {
                    if (ep is IZeroMqReplier rep) rep.RequestReceived -= h;
                }
                catch { }
            }


            lock (_sync)
            {
                foreach (var ep in _endpoints.Values)
                {
                    try { ep.Stop(); } catch { }
                    ep.Dispose();
                }
                _endpoints.Clear();
                _rxHandlers.Clear();
            }
        }
    }
}
