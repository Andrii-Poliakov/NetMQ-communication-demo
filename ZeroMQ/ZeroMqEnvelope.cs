using System;
using NetMQ;

namespace ZeroMQ
{
    internal static class ZeroMqEnvelope
    {
        // Build [correlationId][type][json]
        public static NetMQMessage Build(Guid correlationId, object payload)
        {
            var inner = ZeroMQMessageSerializer.Serialize(payload); // [type][json]
            var msg = new NetMQMessage(inner.FrameCount + 1);
            msg.Append(correlationId.ToString("N"));
            foreach (var f in inner) msg.Append(f); // append type+json frames
            return msg;
        }

        // Extract correlationId and payload
        public static (Guid CorrelationId, object Payload) Parse(NetMQMessage msg)
        {
            if (msg == null || msg.FrameCount < 3)
                throw new InvalidOperationException("Invalid REQ/REP message format (need 3 frames).");

            var id = msg.Pop().ConvertToString();
            var guid = Guid.Parse(id);
            var payload = ZeroMQMessageSerializer.Deserialize(msg); // consumes [type][json]
            return (guid, payload);
        }
    }
}
