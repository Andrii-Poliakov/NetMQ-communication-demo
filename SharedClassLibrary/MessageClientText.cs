using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageClientText: MessageBase
    {
        public string Text { get; set; }

        public MessageClientText() : this(string.Empty)
        { }

        public MessageClientText(string text) : base()
        {
            Text = text;
        }
    }
}
