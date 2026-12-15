using NetMQ;
using NetMQ.Sockets;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ZeroMQ
{
    /// <summary>
    /// Provides a communication mechanism for sending and receiving messages using ZeroMQ in a request-response
    /// pattern.
    /// </summary>
    /// <remarks>This class facilitates asynchronous request-response communication over ZeroMQ sockets. It
    /// supports sending requests and awaiting responses, as well as handling incoming requests and sending
    /// corresponding responses. The class is designed to work with a pair of ZeroMQ endpoints: one for outgoing
    /// messages and one for incoming messages.  The communicator must be started using the <see cref="Start"/> method
    /// before sending or receiving messages, and stopped using the <see cref="Stop"/> method when communication is no
    /// longer needed. It is also disposable, so ensure proper disposal to release resources.  Thread Safety: This class
    /// is not thread-safe. Ensure that all operations are performed on the same thread or use appropriate
    /// synchronization mechanisms.</remarks>
    public sealed class ZeroMqRequestResponseCommunicator : IDisposable
    {
        /// <summary>
        /// The request received event handler delegate.
        /// </summary>
        public delegate void RequestReceivedEventHandler(object sender, object requestObject, string correlationId);

        private readonly string _outgoingEndpoint;
        private readonly string _incomingEndpoint;
        private readonly ConcurrentDictionary<string, TaskCompletionSource<object>> _pendingRequests = new();

        private PushSocket? _outgoingSocket;
        private PullSocket? _incomingSocket;
        private NetMQPoller? _poller;
        private bool _disposed;
        private bool _listening;

        private int _defaultTimeoutMilliseconds = 60 * 1000;

        /// <summary>
        /// Occurs when a request message is received.
        /// </summary>
        public event RequestReceivedEventHandler? RequestReceived;

        /// <summary>
        /// Initializes a new instance of the <see cref="ZeroMqRequestResponseCommunicator"/> class.
        /// </summary>
        /// <param name="outgoingEndpoint">ZeroMQ endpoint used to send messages.</param>
        /// <param name="incomingEndpoint">ZeroMQ endpoint used to receive messages.</param>
        public ZeroMqRequestResponseCommunicator(string outgoingEndpoint, string incomingEndpoint)
        {
            _outgoingEndpoint = string.IsNullOrWhiteSpace(outgoingEndpoint)
                ? throw new ArgumentException("Outgoing endpoint must be provided.", nameof(outgoingEndpoint))
                : outgoingEndpoint;

            _incomingEndpoint = string.IsNullOrWhiteSpace(incomingEndpoint)
                ? throw new ArgumentException("Incoming endpoint must be provided.", nameof(incomingEndpoint))
                : incomingEndpoint;
        }

        /// <summary>
        /// Starts listening for incoming requests and responses.
        /// </summary>
        public void Start()
        {
            ThrowIfDisposed();

            if (_listening)
            {
                return;
            }

            _incomingSocket = new PullSocket();
            BindOrConnect(_incomingSocket, _incomingEndpoint);
            _incomingSocket.ReceiveReady += OnIncomingReady;

            _outgoingSocket = new PushSocket();
            BindOrConnect(_outgoingSocket, _outgoingEndpoint);

            _poller = new NetMQPoller { _incomingSocket };
            _poller.RunAsync();
            _listening = true;
        }

        /// <summary>
        /// Stops listening for incoming messages.
        /// </summary>
        public void Stop()
        {
            if (!_listening)
            {
                return;
            }

            _listening = false;

            if (_poller != null)
            {
                if (_poller.IsRunning)
                {
                    _poller.Stop();
                }

                _poller.Dispose();
                _poller = null;
            }

            if (_incomingSocket != null)
            {
                _incomingSocket.ReceiveReady -= OnIncomingReady;
                _incomingSocket.Dispose();
                _incomingSocket = null;
            }

            _outgoingSocket?.Dispose();
            _outgoingSocket = null;

        }

        /// <summary>
        /// Sends a request message and asynchronously awaits the response.
        /// </summary>
        /// <param name="requestObject">The payload to send as a request.</param>
        /// <param name="timeoutMilliseconds">Optional timeout in milliseconds. Defaults to 60 seconds.</param>
        public async Task<object> SendRequestAndReceiveResponseAsync(object requestObject, int timeoutMilliseconds = 0)
        {
            ThrowIfDisposed();

            if (!_listening)
            {
                throw new InvalidOperationException("The communicator has not been started.");
            }

            if (_outgoingSocket == null)
            {
                throw new InvalidOperationException("Outgoing socket is not available.");
            }

            if (requestObject == null)
            {
                throw new ArgumentNullException(nameof(requestObject));
            }

            if (timeoutMilliseconds <= 0)
            {
                timeoutMilliseconds = _defaultTimeoutMilliseconds;
            }

            var correlationId = Guid.NewGuid().ToString("N");
            var tcs = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingRequests[correlationId] = tcs;

            try
            {
                var message = SerializeMessage("Request", correlationId, requestObject);
                _outgoingSocket.SendMultipartMessage(message);

                var timeoutTask = Task.Delay(timeoutMilliseconds);
                var completedTask = await Task.WhenAny(tcs.Task, timeoutTask).ConfigureAwait(false);

                if (completedTask == timeoutTask)
                {
                    throw new TimeoutException("Response not received within the allotted time.");
                }

                return await tcs.Task.ConfigureAwait(false);
            }
            catch
            {
                if (_pendingRequests.TryRemove(correlationId, out var pending))
                {
                    pending.TrySetCanceled();
                }

                throw;
            }
        }

        /// <summary>
        /// Sends a response to the specified request.
        /// </summary>
        /// <param name="responseObject">The response payload.</param>
        /// <param name="correlationId">The correlation identifier supplied with the request.</param>
        public void SendResponse(object responseObject, string correlationId)
        {
            ThrowIfDisposed();

            if (!_listening)
            {
                throw new InvalidOperationException("The communicator has not been started.");
            }

            if (_outgoingSocket == null)
            {
                throw new InvalidOperationException("Outgoing socket is not available.");
            }

            if (responseObject == null)
            {
                throw new ArgumentNullException(nameof(responseObject));
            }

            if (string.IsNullOrWhiteSpace(correlationId))
            {
                throw new ArgumentException("Correlation id must be provided.", nameof(correlationId));
            }

            var message = SerializeMessage("Response", correlationId, responseObject);
            _outgoingSocket.SendMultipartMessage(message);
        }

        private void OnIncomingReady(object? sender, NetMQSocketEventArgs e)
        {
            try
            {
                var message = e.Socket.ReceiveMultipartMessage();
                if (message.FrameCount < 4)
                {
                    throw new InvalidOperationException("Invalid ZeroMQ request/response message format.");
                }

                var messageType = message.Pop().ConvertToString();
                var correlationId = message.Pop().ConvertToString();
                var payload = DeserializeObject(message);

                if (string.Equals(messageType, "Request", StringComparison.OrdinalIgnoreCase))
                {
                    RequestReceived?.Invoke(this, payload, correlationId);
                }
                else if (string.Equals(messageType, "Response", StringComparison.OrdinalIgnoreCase))
                {
                    if (_pendingRequests.TryRemove(correlationId, out var tcs))
                    {
                        tcs.TrySetResult(payload);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ZeroMQ receive error: {ex.Message}");
            }
        }

        private static NetMQMessage SerializeMessage(string messageType, string correlationId, object payload)
        {
            var type = payload.GetType();
            var typeName = type.AssemblyQualifiedName ?? type.FullName ?? throw new InvalidOperationException("Unable to determine the payload type.");
            var json = JsonSerializer.Serialize(payload, type);

            var message = new NetMQMessage(4);
            message.Append(messageType);
            message.Append(correlationId);
            message.Append(typeName);
            message.Append(json);
            return message;
        }

        private static object DeserializeObject(NetMQMessage message)
        {
            if (message.FrameCount < 2)
            {
                throw new InvalidOperationException("Invalid ZeroMQ message payload format.");
            }

            var typeName = message.Pop().ConvertToString();
            var payloadJson = message.Pop().ConvertToString();

            var type = Type.GetType(typeName, throwOnError: false);
            if (type == null)
            {
                throw new InvalidOperationException($"Unable to resolve type '{typeName}'.");
            }

            return JsonSerializer.Deserialize(payloadJson, type)!
                ?? throw new InvalidOperationException("Deserialized payload is null.");
        }

        private static void BindOrConnect(NetMQSocket socket, string endpoint)
        {
            if (endpoint.Contains("*", StringComparison.Ordinal) || endpoint.Contains("+", StringComparison.Ordinal))
            {
                socket.Bind(endpoint);
            }
            else
            {
                socket.Connect(endpoint);
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ZeroMqRequestResponseCommunicator));
            }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Stop();

            foreach (var pending in _pendingRequests.Values)
            {
                pending.TrySetCanceled();
            }

            _pendingRequests.Clear();
            _disposed = true;
        }
    }
}
