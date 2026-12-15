using System;
using System.Text.Json;
using NetMQ;

namespace ZeroMQ
{
    internal static class ZeroMQMessageSerializer
    {
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            IncludeFields = true
        };

        // Build NetMQMessage with [type, json]
        public static NetMQMessage Serialize(object obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            var type = obj.GetType();
            var typeName = type.AssemblyQualifiedName ?? type.FullName
                ?? throw new InvalidOperationException("Unable to determine payload type.");

            var json = JsonSerializer.Serialize(obj, type, _jsonOptions);

            var message = new NetMQMessage(2);
            message.Append(typeName);
            message.Append(json);
            return message;
        }

        // Parse NetMQMessage back to object using the embedded type name
        public static object Deserialize(NetMQMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (message.FrameCount < 2)
                throw new InvalidOperationException("Invalid ZeroMQ message format (need 2 frames).");

            var typeName = message.Pop().ConvertToString();
            var payloadJson = message.Pop().ConvertToString();

            var type = Type.GetType(typeName, throwOnError: false)
                ?? throw new InvalidOperationException($"Unable to resolve type '{typeName}'.");

            return JsonSerializer.Deserialize(payloadJson, type, _jsonOptions)
                ?? throw new InvalidOperationException("Deserialized payload is null.");
        }
    }
}
