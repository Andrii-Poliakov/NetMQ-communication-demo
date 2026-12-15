using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageServerText : MessageBase
    {
        public string Text { get; set; }

        public MessageServerText() : this(string.Empty)
        { }

        public MessageServerText(string text) : base()
        {
            Text = text;
        }
    }
}
