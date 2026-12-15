using System;
using NetMQ;
using NetMQ.Sockets;

namespace ZeroMQ
{
    /// <summary>
    /// Receives messages from a ZeroMQ endpoint using PULL socket.
    /// Raises DataReceived on background poller thread (marshal to UI if needed).
    /// </summary>
    public sealed class ZeroMQPuller : IZeroMqReceiver
    {
        private readonly object _sync = new object();
        private PullSocket _socket;
        private NetMQPoller _poller;

        public string Name { get; }
        public string Address { get; }
        public EndpointKind Kind => EndpointKind.Puller;
        public bool IsStarted { get; private set; }


        //private readonly string _bindEndpoint;

        private bool _disposed;

        /// <summary>
        /// Occurs when a message is received and deserialized.
        /// </summary>
        public event EventHandler<object> DataReceived;

        public ZeroMQPuller(string name, string bindAddress)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException(nameof(name)) : name;
            Address = string.IsNullOrWhiteSpace(bindAddress) ? throw new ArgumentException(nameof(bindAddress)) : bindAddress;
        }

        /// <summary>
        /// Starts PULL socket, binds endpoint and runs poller.
        /// </summary>
        public void Start()
        {
            ThrowIfDisposed();

            lock (_sync)
            {
                // Already started
                if (IsStarted) return;

                _socket = new PullSocket();
                _socket.Options.Linger = TimeSpan.Zero; // do not block on close
                _socket.Bind(Address);
                _socket.ReceiveReady += OnReceiveReady;

                _poller = new NetMQPoller { _socket };
                _poller.RunAsync();

                IsStarted = true;
            }
        }

        /// <summary>
        /// Stops poller and disposes socket.
        /// </summary>
        public void Stop()
        {
            ThrowIfDisposed();

            lock (_sync)
            {
                // Not started
                if (!IsStarted) return;

                // Stop poller and dispose socket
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
                    _socket.ReceiveReady -= OnReceiveReady;
                    _socket.Dispose();
                    _socket = null;
                }
            }
        }

        /// <summary>
        /// Handles the event triggered when the socket is ready to receive data.
        /// </summary>
        /// <remarks>This method processes a multipart message received from the socket, deserializes it, 
        /// and raises the <see cref="DataReceived"/> event with the deserialized payload.</remarks>
        /// <param name="sender">The source of the event, typically the socket that is ready to receive data.</param>
        /// <param name="e">The event arguments containing the socket and additional context for the receive operation.</param>
        private void OnReceiveReady(object sender, NetMQSocketEventArgs e)
        {
            try
            {
                // Receive one multipart message [type, json]
                var msg = e.Socket.ReceiveMultipartMessage();

                // Deserialize payload
                var payload = ZeroMQMessageSerializer.Deserialize(msg);

                // Raise DataReceived event
                DataReceived?.Invoke(this, payload);
            }
            catch (Exception ex)
            {
                // Keep receiver alive; log as needed
                System.Diagnostics.Debug.WriteLine($"ZeroMQ receive error: {ex.Message}");
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ZeroMQPuller));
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
