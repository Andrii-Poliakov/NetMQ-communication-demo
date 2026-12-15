using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZeroMQ
{
    /// <summary>Base endpoint contract.</summary>
    public interface IZeroMqEndpoint : IDisposable
    {
        string Name { get; }
        string Address { get; }
        EndpointKind Kind { get; }
        bool IsStarted { get; }
        void Start();
        void Stop();
    }
}
