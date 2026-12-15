using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageClientCurrentTime: MessageBase
    {
        public DateTime CurrentDateTime { get; set; }

        public MessageClientCurrentTime() : this(DateTime.MinValue)
        { }

        public MessageClientCurrentTime(DateTime currentDateTime) : base()
        {
            CurrentDateTime = currentDateTime;
        }
    }
}
