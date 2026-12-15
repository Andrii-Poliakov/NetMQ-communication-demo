using SharedClassLibrary;
using System.Diagnostics;
using ZeroMQ;
using static System.Net.Mime.MediaTypeNames;

namespace DemoServer
{
    public partial class FormServerCommunicatorTest : Form
    {

        ZeroMQPointToPointCommunicator serverPointToPointCommunicator;

        ZeroMqRequestResponseCommunicator serverRequestResponseCommunicator;

        public FormServerCommunicatorTest()
        {
            InitializeComponent();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (serverPointToPointCommunicator == null)
            {
                serverPointToPointCommunicator = new ZeroMQPointToPointCommunicator(
                    outgoingEndpoint: Constants.NetMqPointToPointServerClientConnect,
                    incomingEndpoint: Constants.NetMqPointToPointServerBind);
                serverPointToPointCommunicator.DataReceived += this.ServerPointToPointCommunicator_DataReceived;
                serverPointToPointCommunicator.Start();
                WriteLine("serverPointToPointCommunicator created");
            }
            else
            {
                MessageBox.Show("serverPointToPointCommunicator already created");
                WriteLine("serverPointToPointCommunicator already created");
            }

            if (serverRequestResponseCommunicator == null)
            {
                serverRequestResponseCommunicator = new ZeroMqRequestResponseCommunicator(
                    outgoingEndpoint: Constants.NetMqRequestResponseServerClientConnect,
                    incomingEndpoint: Constants.NetMqRequestResponseServerBind);
                serverRequestResponseCommunicator.RequestReceived += ServerRequestResponseCommunicator_RequestReceived;
                serverRequestResponseCommunicator.Start();
                WriteLine("serverRequestResponseCommunicator created");
            }
            else
            {
                MessageBox.Show("serverRequestResponseCommunicator already created");
                WriteLine("serverRequestResponseCommunicator already created");
            }
        }

        private void ServerRequestResponseCommunicator_RequestReceived(object sender, object requestObject, string correlationId)
        {
            if (requestObject != null
                && requestObject is MessageBase)
            {

                MessageBase messageBody = (MessageBase)requestObject;
                switch (messageBody)
                {
                    case MessageClientRequestTextStatus clientRequestTextStatusMessage:
                        WriteLine($"from RequestResponse Client {clientRequestTextStatusMessage.TextStatus}");
                        ResponseTextStatus(clientRequestTextStatusMessage, correlationId);
                        break;


                    default:
                        break;
                }
            }
        }

        private void ServerPointToPointCommunicator_DataReceived(object sender, object dataObject)
        {
            if (dataObject != null
                && dataObject is MessageBase)
            {

                MessageBase messageBody = (MessageBase)dataObject;
                switch (messageBody)
                {
                    case MessageClientText clientTextMessage:
                        WriteLine($"from PointToPoint Client {clientTextMessage.Text}");
                        break;

                    case MessageClientCurrentTime clientCurrentTimeMessage:
                        WriteLine($"from PointToPoint Client {clientCurrentTimeMessage.CurrentDateTime}");
                        break;

                        break;

                    default:
                        break;
                }

            }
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

        private void buttonDestroy_Click(object sender, EventArgs e)
        {
            if (serverPointToPointCommunicator != null)
            {
                serverPointToPointCommunicator.Stop();
                serverPointToPointCommunicator.DataReceived -= this.ServerPointToPointCommunicator_DataReceived;
                serverPointToPointCommunicator.Dispose();
                serverPointToPointCommunicator = null;
                WriteLine("serverPointToPointCommunicator destroyed");
            }
            else
            {
                MessageBox.Show("serverPointToPointCommunicator already destroyed");
                WriteLine("serverPointToPointCommunicator already destroyed");
            }

            if (serverRequestResponseCommunicator != null)
            {
                serverRequestResponseCommunicator.Dispose();
                serverRequestResponseCommunicator = null;
                WriteLine("serverRequestResponseCommunicator destroyed");
            }
            else
            {
                MessageBox.Show("serverRequestResponseCommunicator already destroyed");
                WriteLine("serverRequestResponseCommunicator already destroyed");
            }
        }

        private void buttonSendTextMessage_Click(object sender, EventArgs e)
        {
            if (serverPointToPointCommunicator != null)
            {
                string text = $"TEXT : {DateTime.Now.ToString("HH:mm:ss")}";
                MessageServerText serverTextMessage = new MessageServerText(text);
                serverPointToPointCommunicator.SendMessage(serverTextMessage);
                WriteLine("PointToPoint -> " + text);
            }
            else
            {
                WriteLine("serverPointToPointCommunicator already destroyed");
            }
        }

        private void FormServer_Load(object sender, EventArgs e)
        {
            buttonCreate_Click(sender, e);
        }

        private void buttonSendDateTime_Click(object sender, EventArgs e)
        {
            if (serverPointToPointCommunicator != null)
            {
                DateTime dateTime = DateTime.Now;
                MessageServerCurrentTime serverCurrentTimeMessage = new MessageServerCurrentTime(dateTime);
                serverPointToPointCommunicator.SendMessage(serverCurrentTimeMessage);
                WriteLine("PointToPoint -> " + dateTime.ToString());
            }
            else
            {
                WriteLine("serverPointToPointCommunicator already destroyed");
            }
        }

        private void ResponseTextStatus(MessageClientRequestTextStatus clientRequestTextStatusMessage, string correlationId)
        {
            Task.Run(() =>
            {
                WriteLine("3 second sleep on server");
                Thread.Sleep(3000);

                if (serverRequestResponseCommunicator != null)
                {
                    string text = $"TEXT SATUS RESPONSE: {DateTime.Now.ToString("HH:mm:ss")} (Request:{clientRequestTextStatusMessage.TextStatus})";
                    MessageServerResponseTextStatus serverCurrentTimeMessage = new MessageServerResponseTextStatus(text);
                    serverRequestResponseCommunicator.SendResponse(serverCurrentTimeMessage, correlationId);
                    WriteLine("RequestResponse -> " + text);
                }
                else
                {
                    WriteLine("serverRequestResponseCommunicator already destroyed");
                }
            });


        }

        private void FormServerCommunicatorTest_FormClosed(object sender, FormClosedEventArgs e)
        {
            serverPointToPointCommunicator.Stop();
            serverRequestResponseCommunicator.Stop();
        }
    }
}
