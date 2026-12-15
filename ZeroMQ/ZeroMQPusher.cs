using System;
using NetMQ;
using NetMQ.Sockets;

namespace ZeroMQ
{
    /// <summary>
    /// Sends messages to a single ZeroMQ endpoint using PUSH socket.
    /// Thread-safe for Send() via NetMQQueue and a background poller.
    /// </summary>
    public sealed class ZeroMQPusher : IZeroMqSender
    {
        private readonly object _sync = new object();
        //private readonly string _endpoint;

        private PushSocket _socket;
        private NetMQQueue<NetMQMessage> _sendQueue;
        private NetMQPoller _poller;
        // keep delegate instance to unsubscribe
        private EventHandler<NetMQQueueEventArgs<NetMQMessage>> _onQueueReady;
        private bool _disposed;

        public string Name { get; }
        public string Address { get; }
        public EndpointKind Kind => EndpointKind.Pusher;
        public bool IsStarted { get; private set; }

        public ZeroMQPusher(string name, string address)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException(nameof(name)) : name;
            Address = string.IsNullOrWhiteSpace(address) ? throw new ArgumentException(nameof(address)) : address;
        }

        /// <summary>
        /// Starts the PUSH socket and the internal poller.
        /// </summary>
        public void Start()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                // Already started
                if (IsStarted) return;

                // Create queue and socket
                _sendQueue = new NetMQQueue<NetMQMessage>();
                _socket = new PushSocket();
                _socket.Options.Linger = TimeSpan.Zero; // do not block on close
                _socket.Connect(Address);

                // Keep delegate reference for unsubscribe on Stop
                _onQueueReady = (s, e) =>
                {
                    while (e.Queue.TryDequeue(out var msg, TimeSpan.Zero))
                        // Send as multi-part message
                        _socket.SendMultipartMessage(msg);
                };

                // When queue has items, forward to PUSH socket
                _sendQueue.ReceiveReady += _onQueueReady;

                // Create poller to handle queue events
                _poller = new NetMQPoller { _sendQueue };
                _poller.RunAsync();

                IsStarted = true;
            }
        }



        /// <summary>
        /// Stops the poller and disposes the socket/queue.
        /// </summary>
        public void Stop()
        {
            ThrowIfDisposed();

            lock (_sync)
            {
                // Not started
                if (!IsStarted) return;

                // Stop and dispose resources
                IsStarted = false;

                // Stop poller
                if (_poller != null)
                {
                    if (_poller.IsRunning) _poller.Stop();
                    _poller.Dispose();
                    _poller = null;
                }

                // Unsubscribe queue event
                if (_sendQueue != null && _onQueueReady != null)
                {
                    try { _sendQueue.ReceiveReady -= _onQueueReady; } catch { }
                    _onQueueReady = null;
                }

                // Dispose queue
                _sendQueue?.Dispose();
                _sendQueue = null;

                // Dispose socket
                _socket?.Dispose();
                _socket = null;
            }
        }

        /// <summary>
        /// Enqueues an object to be sent. Safe to call from any thread.
        /// </summary>
        public void Send(object payload)
        {
            ThrowIfDisposed();

            // Check started
            if (!IsStarted) throw new InvalidOperationException("Pusher is not started.");

            // Serialize the payload
            var message = ZeroMQMessageSerializer.Serialize(payload);

            // Enqueue the message for sending
            _sendQueue.Enqueue(message);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ZeroMQPusher));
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
