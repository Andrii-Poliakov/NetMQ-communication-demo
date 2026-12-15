using SharedClassLibrary;
using System.Diagnostics;
using System.Xml.Linq;
using ZeroMQ;

namespace DemoClient
{
    public partial class FormClientCommunicatorRequestReply : Form
    {

        ZeroMQCommunicator zeroMQClientCommunicator;

        public FormClientCommunicatorRequestReply()
        {
            InitializeComponent();
        }

        private void FormClient_Load(object sender, EventArgs e)
        {
            InitRequestReplyCommunicator();
            zeroMQClientCommunicator.StartAll();
        }


        private void InitRequestReplyCommunicator()
        {
            if (zeroMQClientCommunicator == null)
            {
                zeroMQClientCommunicator = new ZeroMQCommunicator();
                WriteLine("zeroMQServerCommunicator created");
                zeroMQClientCommunicator.AddRequester(
                    name: "ServerRequests",
                    port: 5600);
                WriteLine("The Requester endpoint 'ServerRequests' added on port 5600");
            }
        }


        private void DestroyRequestReplyCommunicator()
        {
            if (zeroMQClientCommunicator != null)
            {
                zeroMQClientCommunicator.StopAll();
                zeroMQClientCommunicator.Dispose();
                zeroMQClientCommunicator = null;
                WriteLine("zeroMQServerCommunicator destroyed");
            }
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            InitRequestReplyCommunicator();
        }

        private void buttonDestroy_Click(object sender, EventArgs e)
        {
            DestroyRequestReplyCommunicator();
        }

        private void WriteLine(string text)
        {
            try
            {
                if (textBoxLog.IsHandleCreated)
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



        private void buttonRequest_Click(object sender, EventArgs e)
        {
            try
            {
                if (zeroMQClientCommunicator != null)
                {
                    string text = $"TEXT : {DateTime.Now.ToString("HH:mm:ss")}";
                    WriteLine("ClientResponses -> " + text);

                    MessageClientRequestTextStatus request = new MessageClientRequestTextStatus(text);
                    var response = (MessageServerResponseTextStatus)zeroMQClientCommunicator.Request("ServerRequests", request, TimeSpan.FromSeconds(10));
                    
                    WriteLine("from ServerResponses " + response.TextStatus);
                }
                else
                {
                    WriteLine("zeroMQServerCommunicator already destroyed");
                }
            }
            catch (Exception ex)
            {
                WriteLine("Request Error: " + ex.Message);
            }
        }
        private void FormClientCommunicatorTest_FormClosed(object sender, FormClosedEventArgs e)
        {
            DestroyRequestReplyCommunicator();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            if (zeroMQClientCommunicator != null)
                zeroMQClientCommunicator.StopAll();
            else
                WriteLine("zeroMQServerCommunicator already destroyed");
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (zeroMQClientCommunicator != null)
                zeroMQClientCommunicator.StartAll();
            else
                WriteLine("zeroMQServerCommunicator already destroyed");
        }

    }
}
