using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZeroMQ
{
    /// <summary>Requester contract (REQ).</summary>
    public interface IZeroMqRequester : IZeroMqEndpoint
    {
        object Request(object request, TimeSpan timeout);
        bool TryRequest(object request, TimeSpan timeout, out object response, out Exception error);
    }
}
