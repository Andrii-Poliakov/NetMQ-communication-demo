using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageServerCurrentTime : MessageBase
    {
        public DateTime CurrentDateTime { get; set; }

        public MessageServerCurrentTime() : this(DateTime.MinValue)
        { }

        public MessageServerCurrentTime(DateTime currentDateTime) : base()
        {
            CurrentDateTime = currentDateTime;
        }
    }
}
