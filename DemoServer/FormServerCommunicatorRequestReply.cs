using SharedClassLibrary;
using System.Diagnostics;
using System.Xml.Linq;
using ZeroMQ;
using static System.Net.Mime.MediaTypeNames;

namespace DemoServer
{
    public partial class FormServerCommunicatorRequestReply : Form
    {
        ZeroMQCommunicator zeroMQServerCommunicator;


        public FormServerCommunicatorRequestReply()
        {
            InitializeComponent();
        }

        private void FormServer_Load(object sender, EventArgs e)
        {
            CteartePullPushCommunicator();
            zeroMQServerCommunicator.StartAll();
        }

        private void CteartePullPushCommunicator()
        {
            if (zeroMQServerCommunicator == null)
            {
                zeroMQServerCommunicator = new ZeroMQCommunicator();
                WriteLine("zeroMQServerCommunicator created");
                zeroMQServerCommunicator.AddReplier(
                    name: "ClientResponses",
                    port: 5600);
                WriteLine("The Puller endpoint 'ClientRequests' added on port 5600");

                zeroMQServerCommunicator.RequestReceived += ZeroMQServerCommunicator_RequestReceived;
                    //.DataReceived += ZeroMQServerCommunicator_DataReceived;
            }
        }

        private void ZeroMQServerCommunicator_RequestReceived(object? sender, (string name, Guid correlationId, object payload) e)
        {
            if (e.payload != null
                && e.payload is MessageBase)
            {
                MessageBase messageBody = (MessageBase)e.payload;
                switch (messageBody)
                {
                    case MessageClientRequestTextStatus request:
                        WriteLine($"from Server '{e.name}' {request.TextStatus}");
                        Thread.Sleep(1000); // Simulate processing time
                                            // Send a reply
                        MessageServerResponseTextStatus reply = new MessageServerResponseTextStatus($"{request.TextStatus} - {textBoxReply.Text}'");
                        zeroMQServerCommunicator.Reply(e.name, e.correlationId, reply);
                        break;
                    default:
                        break;
                }
            }
        }

        private void DestroyPullPushCommunicator()
        {
            if (zeroMQServerCommunicator != null)
            {
                zeroMQServerCommunicator.StopAll();
                //zeroMQServerCommunicator.DataReceived -= ZeroMQServerCommunicator_DataReceived;
                zeroMQServerCommunicator.RequestReceived -= ZeroMQServerCommunicator_RequestReceived;
                zeroMQServerCommunicator.Dispose();
                zeroMQServerCommunicator = null;
                WriteLine("zeroMQServerCommunicator destroyed");
            }
        }


        private void buttonCreate_Click(object sender, EventArgs e)
        {
            CteartePullPushCommunicator();
        }
        private void buttonDestroy_Click(object sender, EventArgs e)
        {
            DestroyPullPushCommunicator();
        }


        private void WriteLine(string text)
        {
            try
            {
                if (this.textBoxLog.IsHandleCreated)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        textBoxLog.AppendText(text + Environment.NewLine);
                    });
                }

                Debug.WriteLine(text);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("WriteLine Error: " + ex.Message);
            }

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxLog.Clear();
        }

        private void FormServerCommunicatorTest_FormClosed(object sender, FormClosedEventArgs e)
        {
            DestroyPullPushCommunicator();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            if (zeroMQServerCommunicator != null)
                zeroMQServerCommunicator.StopAll();
            else
                WriteLine("zeroMQServerCommunicator already destroyed");
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (zeroMQServerCommunicator != null)
                zeroMQServerCommunicator.StartAll();
            else
                WriteLine("zeroMQServerCommunicator already destroyed");
        }
    }
}
