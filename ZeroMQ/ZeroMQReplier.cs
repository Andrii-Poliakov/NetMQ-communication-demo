using System;
using NetMQ;
using NetMQ.Sockets;

namespace ZeroMQ
{
    /// <summary>
    /// REP endpoint: handles incoming requests and allows sending a reply.
    /// Runs a NetMQPoller and raises RequestReceived on background thread.
    /// </summary>
    public sealed class ZeroMQReplier : IZeroMqReplier
    {
        public sealed class ZeroMqRequestReceivedEventArgs : EventArgs
        {
            public string EndpointName { get; }
            public Guid CorrelationId { get; }
            public object Payload { get; }
            public ZeroMqRequestReceivedEventArgs(string endpointName, Guid correlationId, object payload)
            {
                EndpointName = endpointName; CorrelationId = correlationId; Payload = payload;
            }
        }

        private readonly object _sync = new object();
        private ResponseSocket _socket;
        private NetMQPoller _poller;
        private bool _disposed;

        public string Name { get; }
        public string Address { get; }
        public EndpointKind Kind => EndpointKind.Replier;
        public bool IsStarted { get; private set; }

        public event EventHandler<ZeroMqRequestReceivedEventArgs> RequestReceived;

        public ZeroMQReplier(string name, string bindAddress)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException(nameof(name)) : name;
            Address = string.IsNullOrWhiteSpace(bindAddress) ? throw new ArgumentException(nameof(bindAddress)) : bindAddress;
        }

        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(nameof(ZeroMQReplier)); }

        public void Start()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                if (IsStarted) return;
                try
                {
                    _socket = new ResponseSocket();
                    _socket.Options.Linger = TimeSpan.Zero;
                    _socket.Bind(Address);
                    _socket.ReceiveReady += OnReceiveReady;

                    _poller = new NetMQPoller { _socket };
                    _poller.RunAsync();

                    IsStarted = true;
                }
                catch
                {
                    try
                    {
                        if (_socket != null)
                        {
                            _socket.ReceiveReady -= OnReceiveReady;
                            _socket.Dispose();
                        }
                        _poller?.Dispose();
                    }
                    catch { }
                    _socket = null; _poller = null; IsStarted = false;
                    throw;
                }
            }
        }

        private void OnReceiveReady(object sender, NetMQSocketEventArgs e)
        {
            try
            {
                var msg = e.Socket.ReceiveMultipartMessage();         // [corrId][type][json]
                var (corrId, payload) = ZeroMqEnvelope.Parse(msg);
                RequestReceived?.Invoke(this, new ZeroMqRequestReceivedEventArgs(Name, corrId, payload));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ZeroMQ REP receive error: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a reply to the most recently received request (on this socket).
        /// The correlation id should match the one from RequestReceived.
        /// </summary>
        public void SendReply(Guid correlationId, object reply)
        {
            ThrowIfDisposed();
            if (reply == null) throw new ArgumentNullException(nameof(reply));

            lock (_sync)
            {
                if (!IsStarted || _socket == null)
                    throw new InvalidOperationException("Replier is not started.");

                var msg = ZeroMqEnvelope.Build(correlationId, reply);
                _socket.SendMultipartMessage(msg);
            }
        }

        public void Stop()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                if (!IsStarted) return;
                IsStarted = false;

                if (_poller != null)
                {
                    if (_poller.IsRunning) _poller.Stop();
                    if (_socket != null) _poller.Remove(_socket);
                    _poller.Dispose();
                    _poller = null;
                }

                if (_socket != null)
                {
                    _socket.ReceiveReady -= OnReceiveReady; // important: unsubscribe before dispose
                    _socket.Dispose();
                    _socket = null;
                }
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            try { Stop(); } catch { }
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
