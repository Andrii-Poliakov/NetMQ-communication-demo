using NetMQ;
using NetMQ.Sockets;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace ZeroMQ
{
    /// <summary>
    /// Provides a point-to-point communication mechanism using ZeroMQ sockets.
    /// </summary>
    /// <remarks>This class facilitates sending and receiving messages between two endpoints using ZeroMQ.  It
    /// supports asynchronous message handling and raises the <see cref="DataReceived"/> event  when a message is
    /// received. The class is designed to be used in scenarios where reliable  point-to-point communication is
    /// required.  To use this class: 1. Instantiate it with the outgoing and incoming ZeroMQ endpoints. 2. Call <see
    /// cref="Start"/> to begin listening for incoming messages. 3. Use <see cref="SendMessage(object)"/> to send
    /// messages to the outgoing endpoint. 4. Handle the <see cref="DataReceived"/> event to process incoming messages.
    /// 5. Call <see cref="Stop"/> to stop listening, and <see cref="Dispose"/> to release resources when done.  This
    /// class is not thread-safe. Ensure proper synchronization if accessed from multiple threads.</remarks>
    public sealed class ZeroMQPointToPointCommunicator : IDisposable
    {
        /// <summary>
        /// The message received event handler delegate.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="dataObject">The received payload.</param>
        public delegate void DataReceivedEventHandler(object sender, object dataObject);

        private readonly string _outgoingEndpoint;
        private readonly string _incomingEndpoint;

        private PushSocket? _outgoingSocket;
        private PullSocket? _incomingSocket;
        private NetMQPoller? _poller;
        private bool _disposed;
        private bool _listening;

        /// <summary>
        /// Occurs when a message is received.
        /// </summary>
        public event DataReceivedEventHandler? DataReceived;

        /// <summary>
        /// Initializes a new instance of the <see cref="ZeroMQPointToPointCommunicator"/> class.
        /// </summary>
        /// <param name="outgoingEndpoint">The ZeroMQ endpoint used to send messages (e.g. <c>tcp://localhost:5555</c>).</param>
        /// <param name="incomingEndpoint">The ZeroMQ endpoint used to receive messages.</param>
        public ZeroMQPointToPointCommunicator(string outgoingEndpoint, string incomingEndpoint)
        {
            // Validate outgoing endpoint
            _outgoingEndpoint = string.IsNullOrWhiteSpace(outgoingEndpoint)
                ? throw new ArgumentException("Outgoing endpoint must be provided.", nameof(outgoingEndpoint))
                : outgoingEndpoint;

            // Validate incoming endpoint
            _incomingEndpoint = string.IsNullOrWhiteSpace(incomingEndpoint)
                ? throw new ArgumentException("Incoming endpoint must be provided.", nameof(incomingEndpoint))
                : incomingEndpoint;
        }

        /// <summary>
        /// Starts listening for incoming messages.
        /// </summary>
        public void Start()
        {
            // Check if already disposed
            ThrowIfDisposed();

            // If already listening, do nothing
            if (_listening) 
                return;

            // Initialize the incoming socket
            _incomingSocket = new PullSocket();
            _incomingSocket.Options.Linger = TimeSpan.Zero; // do not block on close
            _incomingSocket.Bind(_incomingEndpoint);
            _incomingSocket.ReceiveReady += OnIncomingReady;

            // Set up the poller to listen for incoming messages
            _poller = new NetMQPoller { _incomingSocket };
            _poller.RunAsync();
            _listening = true;

            // Initialize the outgoing socket
            _outgoingSocket = new PushSocket();
            _outgoingSocket.Connect(_outgoingEndpoint);
        }

        /// <summary>
        /// Stops listening for incoming messages.
        /// </summary>
        public void Stop()
        {
            // Check if already disposed
            ThrowIfDisposed();

            // If not listening, do nothing
            if (!_listening)
                return;

            // Update listening state
            _listening = false;

            // Clean up resources
            if (_poller != null)
            {
                if (_poller.IsRunning)
                    _poller.Stop();

                if (_incomingSocket != null)
                    _poller.Remove(_incomingSocket);

                _poller.Dispose();
                _poller = null;
            }

            // Clean up incoming socket
            if (_incomingSocket != null)
            {
                _incomingSocket.ReceiveReady -= OnIncomingReady;
                _incomingSocket.Dispose();
                _incomingSocket = null;
            }

            if(_outgoingEndpoint != null)
            {
                _outgoingSocket?.Dispose();
                _outgoingSocket = null;
            }
        }

        /// <summary>
        /// Sends a message to the configured outgoing endpoint.
        /// </summary>
        /// <param name="obj">The payload to send.</param>
        public void SendMessage(object obj)
        {
            ThrowIfDisposed();

            if (!_listening) throw new InvalidOperationException("The communicator has not been started.");

            if (_outgoingSocket == null) throw new InvalidOperationException("Outgoing socket is not available.");

            if (obj == null) throw new ArgumentNullException(nameof(obj));

            var message = SerializeObject(obj);
            _outgoingSocket.SendMultipartMessage(message);
        }

        /// <summary>
        /// Handles the event triggered when an incoming message is ready to be processed.
        /// </summary>
        /// <remarks>This method receives a multipart message from the socket, deserializes it, and raises
        /// the <see cref="DataReceived"/> event  with the deserialized payload. If an error occurs during message
        /// reception or deserialization, the exception is logged to the console.</remarks>
        /// <param name="sender">The source of the event, typically the socket that received the message. Can be <see langword="null"/>.</param>
        /// <param name="e">The event arguments containing the socket and additional context for the incoming message.</param>
        private void OnIncomingReady(object? sender, NetMQSocketEventArgs e)
        {
            try
            {
                var message = e.Socket.ReceiveMultipartMessage();
                var payload = DeserializeObject(message);

                DataReceived?.Invoke(this, payload);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ZeroMQ receive error: {ex.Message}");
            }
        }

        /// <summary>
        /// Serializes an object into a NetMQMessage containing the object's type information and JSON representation.
        /// </summary>
        /// <remarks>The method uses <see cref="System.Text.Json.JsonSerializer"/> to serialize the
        /// object, including its fields.  Ensure that the object and its type are serializable using the default JSON
        /// serialization options.</remarks>
        /// <param name="obj">The object to serialize. Must not be <see langword="null"/>.</param>
        /// <returns>A <see cref="NetMQMessage"/> containing two frames: the first frame holds the assembly-qualified name of the
        /// object's type,  and the second frame holds the JSON-serialized representation of the object.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the object's type information cannot be determined.</exception>
        private static NetMQMessage SerializeObject(object obj)
        {
            var type = obj.GetType();
            var typeName = type.AssemblyQualifiedName ?? type.FullName ?? throw new InvalidOperationException("Unable to determine the payload type.");
            var json = JsonSerializer.Serialize(obj, type, new JsonSerializerOptions { IncludeFields = true });

            var message = new NetMQMessage(2);
            message.Append(typeName);
            message.Append(json);
            return message;
        }

        /// <summary>
        /// Deserializes an object from a ZeroMQ message.
        /// </summary>
        /// <param name="message">The <see cref="NetMQMessage"/> containing the serialized object. The message must contain at least two
        /// frames: the first frame specifies the type name, and the second frame contains the JSON payload.</param>
        /// <returns>The deserialized object of the specified type.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the message format is invalid, the type specified in the message cannot be resolved, or the
        /// deserialized payload is null.</exception>
        private static object DeserializeObject(NetMQMessage message)
        {
            if (message.FrameCount < 2)
            {
                throw new InvalidOperationException("Invalid ZeroMQ message format.");
            }

            var typeName = message.Pop().ConvertToString();
            var payloadJson = message.Pop().ConvertToString();

            var type = Type.GetType(typeName, throwOnError: false);
            if (type == null)
            {
                throw new InvalidOperationException($"Unable to resolve type '{typeName}'.");
            }

            return JsonSerializer.Deserialize(payloadJson, type, new JsonSerializerOptions { IncludeFields = true })!
                ?? throw new InvalidOperationException("Deserialized payload is null.");
        }


        /// <summary>
        /// Throws an <see cref="ObjectDisposedException"/> if the current instance has been disposed.
        /// </summary>
        /// <remarks>This method should be called to ensure that the object is in a valid state before
        /// performing operations that require it to be undisposed. If the object has been disposed, an exception is
        /// thrown to prevent further usage.</remarks>
        /// <exception cref="ObjectDisposedException">Thrown if the current instance has been disposed.</exception>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ZeroMQPointToPointCommunicator));
            }
        }

        /// <summary>
        /// Releases all resources used by the current instance of the class.
        /// </summary>
        /// <remarks>This method should be called when the instance is no longer needed to free up
        /// resources.  After calling this method, the instance is in an unusable state and should not be used
        /// further.</remarks>
        public void Dispose()
        {
            if (_disposed)
                return;

            Stop();

            _disposed = true;
        }
    }
}
