using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    /// <summary>
    /// The base class for all DTOs
    /// </summary>
    [Serializable]
    public class MessageBase
    {
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public long CounterBase { get; set; }
        public long Counter { get; set; }

        public MessageBase()
        {
#if DEBUG
            InstanceCounter.Instance.Increment(this.GetType());
            CounterBase = InstanceCounter.Instance.GetTotalCount();
            Counter = InstanceCounter.Instance.GetCount(this.GetType());
#endif
        }
    }
}
