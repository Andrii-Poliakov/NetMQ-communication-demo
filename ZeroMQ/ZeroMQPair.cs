using System;
using NetMQ;
using NetMQ.Sockets;

namespace ZeroMQ
{
    public sealed class ZeroMQPair : IZeroMqSender, IZeroMqReceiver
    {
        private readonly object _sync = new object();
        private PairSocket _socket;
        private NetMQQueue<NetMQMessage> _sendQueue;
        private NetMQPoller _poller;
        private EventHandler<NetMQQueueEventArgs<NetMQMessage>> _onQueueReady;
        private bool _disposed;

        public string Name { get; }
        public string Address { get; }
        public EndpointKind Kind { get; } // PairBind or PairConnect
        public bool IsStarted { get; private set; }

        public event EventHandler<object> DataReceived;

        public ZeroMQPair(string name, string address, EndpointKind kind)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException(nameof(address));
            if (kind != EndpointKind.PairBind && kind != EndpointKind.PairConnect)
                throw new ArgumentException("Kind must be PairBind or PairConnect.", nameof(kind));

            Name = name;
            Address = address;
            Kind = kind;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ZeroMQPair));
        }

        public void Start()
        {
            try
            {
                ThrowIfDisposed();
                lock (_sync)
                {
                    if (IsStarted) return;

                    try
                    {
                        _sendQueue = new NetMQQueue<NetMQMessage>();

                        _socket = new PairSocket();
                        _socket.Options.Linger = TimeSpan.Zero;

                        if (Kind == EndpointKind.PairBind) _socket.Bind(Address);
                        else _socket.Connect(Address);

                        _socket.ReceiveReady += OnReceiveReady;

                        
                        const int MaxBatch = 100;

                        _onQueueReady = (s, e) =>
                        {
                            for (int i = 0; i < MaxBatch && e.Queue.TryDequeue(out var msg, TimeSpan.Zero); i++)
                            {
                                // Non-blocking send attempt
                                if (!_socket.TrySendMultipartMessage(TimeSpan.Zero, msg))
                                {
                                    // Failed — return to the front of the queue and exit; try again in the next tick
                                    e.Queue.Enqueue(msg);
                                    break;
                                }
                            }


                            while (e.Queue.TryDequeue(out var msg, TimeSpan.Zero))
                                _socket.SendMultipartMessage(msg);
                        };
                        _sendQueue.ReceiveReady += _onQueueReady;

                        _poller = new NetMQPoller { _socket, _sendQueue };
                        _poller.RunAsync();

                        IsStarted = true;
                    }
                    catch
                    {
                        // rollback
                        try { if (_sendQueue != null && _onQueueReady != null) _sendQueue.ReceiveReady -= _onQueueReady; } catch { }
                        try { _poller?.Dispose(); } catch { }
                        try { if (_socket != null) { _socket.ReceiveReady -= OnReceiveReady; _socket.Dispose(); } } catch { }
                        try { _sendQueue?.Dispose(); } catch { }

                        _onQueueReady = null;
                        _poller = null; _socket = null; _sendQueue = null;
                        IsStarted = false;
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ZeroMQPair Start error: {ex}");
                throw;
            }
        }

        private void OnReceiveReady(object sender, NetMQSocketEventArgs e)
        {
            try
            {
                var msg = e.Socket.ReceiveMultipartMessage();   // [type][json]
                var payload = ZeroMQMessageSerializer.Deserialize(msg);
                DataReceived?.Invoke(this, payload);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ZeroMQ PAIR receive error: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a message to the connected endpoint.
        /// </summary>
        /// <remarks>The message is serialized before being enqueued for sending. Ensure the endpoint is
        /// started before calling this method.</remarks>
        /// <param name="message">The message to send. This must not be <see langword="null"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="message"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the endpoint is not started or has been stopped.</exception>
        public void Send(object message)
        {
            // Check disposed and arguments
            ThrowIfDisposed();
            if (message == null) throw new ArgumentNullException(nameof(message));


            var q = _sendQueue; // snapshot to avoid race with Stop()
            
            if (!IsStarted || q == null) throw new InvalidOperationException("Pair endpoint is not started.");

            q.Enqueue(ZeroMQMessageSerializer.Serialize(message));
        }

        public bool TrySend(object message, out Exception error)
        {
            try { Send(message); error = null; return true; }
            catch (Exception ex) { error = ex; return false; }
        }

        public void Stop()
        {
            try
            {
                ThrowIfDisposed();
                lock (_sync)
                {
                    if (!IsStarted) return;
                    IsStarted = false;

                    if (_poller != null)
                    {
                        if (_socket != null) _poller.Remove(_socket);
                        if (_sendQueue != null) _poller.Remove(_sendQueue);
                        if (_poller.IsRunning) _poller.Stop();
                        _poller.Dispose();
                        _poller = null;
                    }

                    if (_sendQueue != null && _onQueueReady != null)
                    {
                        try { _sendQueue.ReceiveReady -= _onQueueReady; } catch { }
                        _onQueueReady = null;
                    }

                    if (_socket != null)
                    {
                        _socket.ReceiveReady -= OnReceiveReady;
                        _socket.Dispose();
                        _socket = null;
                    }

                    _sendQueue?.Dispose(); _sendQueue = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ZeroMQPair Stop error: {ex}");
                throw;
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
