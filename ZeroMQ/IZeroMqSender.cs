using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZeroMQ
{
    /// <summary>Sender contract (PUSH, PUB, REQ...).</summary>
    public interface IZeroMqSender : IZeroMqEndpoint
    {
        void Send(object message);
    }
}
