using ZeroMQ;
using SharedClassLibrary;
using System.Diagnostics;

namespace DemoClient
{
    public partial class FormClientCommunicatorTest : Form
    {

        ZeroMQPointToPointCommunicator clienPointToPointCommunicator;

        ZeroMqRequestResponseCommunicator clienRequestResponseCommunicator;


        public FormClientCommunicatorTest()
        {
            InitializeComponent();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (clienPointToPointCommunicator == null)
            {
                clienPointToPointCommunicator = new ZeroMQPointToPointCommunicator(
                    outgoingEndpoint: Constants.NetMqPointToPointClientServerConnect,
                    incomingEndpoint: Constants.NetMqPointToPointClientBind);
                clienPointToPointCommunicator.DataReceived += this.ClienPointToPointCommunicator_DataReceived;
                clienPointToPointCommunicator.Start();
                WriteLine("clienPointToPointCommunicator created");
            }
            else
            {
                MessageBox.Show("clienPointToPointCommunicator already created");
                WriteLine("clienPointToPointCommunicator already created");
            }


            if (clienRequestResponseCommunicator == null)
            {
                clienRequestResponseCommunicator = new ZeroMqRequestResponseCommunicator(
                    outgoingEndpoint: Constants.NetMqRequestResponseClientServerConnect,
                    incomingEndpoint: Constants.NetMqRequestResponseClientBind);
                clienRequestResponseCommunicator.RequestReceived += ClienRequestResponseCommunicator_RequestReceived;
                clienRequestResponseCommunicator.Start();
                WriteLine("clienRequestResponseCommunicator created");
            }
            else
            {
                MessageBox.Show("clienRequestResponseCommunicator already created");
                WriteLine("clienRequestResponseCommunicator already created");
            }
        }

        private void ClienRequestResponseCommunicator_RequestReceived(object sender, object requestObject, string correlationId)
        {
            //if (requestObject != null
            //    && requestObject is BaseMessage)
            //{

            //    BaseMessage messageBody = (BaseMessage)requestObject;
            //    switch (messageBody)
            //    {
            //        case ClientRequestTextStatusMessage clientRequestTextStatusMessage:
            //            WriteLine($"from RequestResponse Client {clientRequestTextStatusMessage.TextStatus}");
            //            ResponseTextStatus(clientRequestTextStatusMessage, correlationId);
            //            break;


            //        default:
            //            break;
            //    }
            //}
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

        private void buttonDestroy_Click(object sender, EventArgs e)
        {
            if (clienPointToPointCommunicator != null)
            {
                clienPointToPointCommunicator.Stop();
                clienPointToPointCommunicator.DataReceived -= this.ClienPointToPointCommunicator_DataReceived;
                clienPointToPointCommunicator.Dispose();
                clienPointToPointCommunicator = null;
                WriteLine("clienPointToPointCommunicator destroyed");
            }
            else
            {
                MessageBox.Show("clienPointToPointCommunicator already destroyed");
                WriteLine("clienPointToPointCommunicator already destroyed");
            }

            if (clienRequestResponseCommunicator != null)
            {
                clienRequestResponseCommunicator.Stop();
                clienRequestResponseCommunicator.RequestReceived -= ClienRequestResponseCommunicator_RequestReceived;
                clienRequestResponseCommunicator.Dispose();
                clienRequestResponseCommunicator = null;
                WriteLine("clienRequestResponseCommunicator destroyed");
            }
            else
            {
                MessageBox.Show("clienRequestResponseCommunicator already destroyed");
                WriteLine("clienRequestResponseCommunicator already destroyed");
            }

        }

        private void buttonSendTextMessage_Click(object sender, EventArgs e)
        {
            if (clienPointToPointCommunicator != null)
            {
                string text = $"TEXT : {DateTime.Now.ToString("HH:mm:ss")}";
                MessageClientText clientTextMessage = new MessageClientText(text);
                try
                {
                    clienPointToPointCommunicator.SendMessage(clientTextMessage);
                    WriteLine("PointToPoint -> " + text);
                }
                catch (Exception ex)
                {

                    WriteLine("Error: " + ex.Message);
                }
            }
            else
            {
                WriteLine("clienPointToPointCommunicator already destroyed");
            }
        }

        private void buttonSendDateTime_Click(object sender, EventArgs e)
        {
            if (clienPointToPointCommunicator != null)
            {
                DateTime dateTime = DateTime.Now;
                MessageClientCurrentTime clientCurrentTimeMessage = new MessageClientCurrentTime(dateTime);
                try
                {
                    clienPointToPointCommunicator.SendMessage(clientCurrentTimeMessage);
                    WriteLine("PointToPoint -> " + dateTime.ToString());
                }
                catch (Exception ex)
                {

                    WriteLine("Error: " + ex.Message);
                }
            }
            else
            {
                WriteLine("clienPointToPointCommunicator already destroyed");
            }
        }

        private void FormClient_Load(object sender, EventArgs e)
        {
            buttonCreate_Click(sender, e);
        }

        private void ClienPointToPointCommunicator_DataReceived(object sender, object dataObject)
        {
            if (dataObject != null
                && dataObject is MessageBase)
            {

                MessageBase messageBody = (MessageBase)dataObject;
                switch (messageBody)
                {
                    case MessageServerText serverTextMessage:
                        WriteLine($"from PointToPoint Server: {serverTextMessage.Text}");
                        break;

                    case MessageServerCurrentTime serverCurrentTimeMessage:
                        WriteLine($"from PointToPoint Server: {serverCurrentTimeMessage.CurrentDateTime}");
                        break;

                    default:
                        break;
                }
            }
        }

        private async void buttonRequestTextStatus_Click(object sender, EventArgs e)
        {
            if (clienRequestResponseCommunicator != null)
            {
                string text = $"TEXT SATUS REQUEST: {DateTime.Now.ToString("HH:mm:ss")}";
                MessageClientRequestTextStatus clientRequestTextStatusMessage = new MessageClientRequestTextStatus(text);
                WriteLine("RequestResponse -> " + text);

                object serverResponseTextStatusObj = null;

                try
                {
                    serverResponseTextStatusObj = await clienRequestResponseCommunicator.SendRequestAndReceiveResponseAsync(clientRequestTextStatusMessage);

                }
                catch (Exception ex)
                {

                    WriteLine("Error: " + ex.Message);
                }

                if (serverResponseTextStatusObj != null
                    && serverResponseTextStatusObj is MessageServerResponseTextStatus)
                {
                    MessageServerResponseTextStatus serverResponseTextStatusMessage = (MessageServerResponseTextStatus)serverResponseTextStatusObj;
                    WriteLine("from RequestResponse Server " + serverResponseTextStatusMessage.TextStatus);
                }
                else
                {
                    WriteLine("from RequestResponse Server " + "No response");
                }

            }
            else
            {
                WriteLine("clienRequestResponseCommunicator already destroyed");
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            clienPointToPointCommunicator?.Start();
            clienRequestResponseCommunicator?.Start();

        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            clienPointToPointCommunicator?.Stop();
            clienRequestResponseCommunicator?.Stop();
        }

        private void FormClientCommunicatorTest_FormClosed(object sender, FormClosedEventArgs e)
        {
            clienPointToPointCommunicator?.Stop();
            clienRequestResponseCommunicator?.Stop();
        }
    }
}
