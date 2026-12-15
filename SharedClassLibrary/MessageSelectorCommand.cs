using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    [Serializable]
    public class MessageSelectorCommand : MessageBase
    {
        public string CommandName { get; set; }
        public string CommandParameter { get; set; }

        public MessageSelectorCommand() : this(string.Empty, string.Empty)
        { }

        public MessageSelectorCommand(string commandName, string commandParameter) : base()
        {
            CommandName = commandName;
            CommandParameter = commandParameter;
        }
    }
}
