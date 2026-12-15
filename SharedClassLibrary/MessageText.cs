using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageText: MessageBase
    {
        public string Text { get; set; }

        public MessageText() : this(string.Empty)
        { }

        public MessageText(string text) : base()
        {
            Text = text;
        }
    }
}
