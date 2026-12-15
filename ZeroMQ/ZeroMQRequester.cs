using System;
using NetMQ;
using NetMQ.Sockets;

namespace ZeroMQ
{
    /// <summary>
    /// REQ endpoint: synchronous request/response with correlation id.
    /// Thread-safe by internal lock around the socket.
    /// </summary>
    public sealed class ZeroMQRequester : IZeroMqRequester
    {
        private readonly object _sync = new object();
        private RequestSocket _socket;
        private bool _disposed;

        public string Name { get; }
        public string Address { get; }
        public EndpointKind Kind => EndpointKind.Requester;
        public bool IsStarted { get; private set; }

        public ZeroMQRequester(string name, string connectAddress)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException(nameof(name)) : name;
            Address = string.IsNullOrWhiteSpace(connectAddress) ? throw new ArgumentException(nameof(connectAddress)) : connectAddress;
        }

        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(nameof(ZeroMQRequester)); }

        public void Start()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                if (IsStarted) return;
                try
                {
                    _socket = new RequestSocket();
                    _socket.Options.Linger = TimeSpan.Zero;
                    _socket.Connect(Address);
                    IsStarted = true;
                }
                catch
                {
                    try { _socket?.Dispose(); } catch { }
                    _socket = null;
                    IsStarted = false;
                    throw;
                }
            }
        }

        public void Stop()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                if (!IsStarted) return;
                IsStarted = false;

                _socket?.Dispose();
                _socket = null;
            }
        }

        private void ResetSocket_NoLock()
        {
            try { _socket?.Dispose(); } catch { }
            _socket = new RequestSocket();
            _socket.Options.Linger = TimeSpan.Zero;
            _socket.Connect(Address);
        }

        /// <summary>
        /// Sends a request and waits for a reply within the given timeout.
        /// </summary>
        public object Request(object request, TimeSpan timeout)
        {
            ThrowIfDisposed();
            if (request == null) throw new ArgumentNullException(nameof(request));

            lock (_sync)
            {
                if (!IsStarted || _socket == null)
                    throw new InvalidOperationException("Requester is not started.");

                var corrId = Guid.NewGuid();
                var msg = ZeroMqEnvelope.Build(corrId, request);

                _socket.SendMultipartMessage(msg);

                NetMQMessage reply = null;
                if (_socket.TryReceiveMultipartMessage(timeout, ref reply))
                {
                    var (rid, payload) = ZeroMqEnvelope.Parse(reply);
                    if (rid != corrId)
                        throw new InvalidOperationException("Correlation id mismatch in reply.");
                    return payload;
                }

                // Reset socket on timeout to avoid (Req.XSend - cannot send another request)
                ResetSocket_NoLock();
                throw new TimeoutException($"Request timeout after {timeout}.");
            }
        }

        public bool TryRequest(object request, TimeSpan timeout, out object response, out Exception error)
        {
            try
            {
                response = Request(request, timeout);
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                response = null;
                error = ex;
                return false;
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
