using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageServerResponseTextStatus : MessageBase
    {
        public string TextStatus { get; set; }

        public MessageServerResponseTextStatus() : this(string.Empty)
        { }

        public MessageServerResponseTextStatus(string textStatus) : base()
        {
            TextStatus = textStatus;
        }
    }
}
