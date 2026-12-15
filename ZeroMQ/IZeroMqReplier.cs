using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZeroMQ
{
    /// <summary>Replier contract (REP).</summary>
    public interface IZeroMqReplier : IZeroMqEndpoint
    {
        event EventHandler<ZeroMQReplier.ZeroMqRequestReceivedEventArgs> RequestReceived;
        void SendReply(Guid correlationId, object reply);
    }
}
