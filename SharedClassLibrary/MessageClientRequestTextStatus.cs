using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageClientRequestTextStatus : MessageBase
    {
        public string TextStatus { get; set; }

        public MessageClientRequestTextStatus() : this(string.Empty)
        { }

        public MessageClientRequestTextStatus(string textStatus) : base()
        {
            TextStatus = textStatus;
        }
    }
}
