using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZeroMQ
{
    /// <summary>Receiver contract (PULL, SUB, REP...).</summary>
    public interface IZeroMqReceiver : IZeroMqEndpoint
    {
        /// <summary>Raised on background thread of the endpoint.</summary>
        event EventHandler<object> DataReceived;
    }
}
