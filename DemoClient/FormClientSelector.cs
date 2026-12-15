using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZeroMQ;
using SharedClassLibrary;
using System.Diagnostics;

namespace DemoClient
{
    public partial class FormClientSelector : Form
    {
        #region Fields

        /// <summary> Represents the ZeroMQ communicator with server used for sending and receiving messages. </summary>
        ZeroMQCommunicator zeroMQClientCommunicator;

        /// <summary> Represents the form that is currently open. </summary>
        Form formToOpen;

        #endregion

        #region Constructors

        public FormClientSelector()
        {
            InitializeComponent();
            InitCommunicator();
        }

        #endregion

        #region Event handlers


        /// <summary>
        /// This event handler is triggered when data is received from the ZeroMQ client communicator.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="name"></param>
        /// <param name="dataObject"></param>
        private void ZeroMQClientCommunicator_DataReceived(object sender, string name, object dataObject)
        {
            if (dataObject is MessageBase messageBody)
            {
                if (name == "ServerPair")
                {
                    if (messageBody is MessageSelectorCommand cmd)
                    {
                        WriteLine($"From {name} {cmd.CommandName} | {cmd.CommandParameter}");
                        switch (cmd.CommandName)
                        {
                            case "setMouseOverEffect":
                                setMouseOverEffect(cmd.CommandParameter);
                                break;
                            case "formOpened":
                                if (cmd.CommandParameter == "FormServerCommunicatorTest")
                                    UIThreadSync(this, () => openTestForm(nameof(FormClientCommunicatorTest)));
                                if (cmd.CommandParameter == "FormServerCommunicatorRequestReply")
                                    UIThreadSync(this, () => openTestForm(nameof(FormClientCommunicatorRequestReply)));
                                break;
                            case "formClosed":
                                if (cmd.CommandParameter == "FormServerCommunicatorTest")
                                    UIThreadSync(this, () => closeTestForm(nameof(FormClientCommunicatorTest)));
                                if (cmd.CommandParameter == "FormServerCommunicatorRequestReply")
                                    UIThreadSync(this, () => closeTestForm(nameof(FormClientCommunicatorRequestReply)));
                                break;
                        }
                    }
                }
            }
        }


        /// <summary>
        /// Handles the MouseEnter event for the button and applies a visual effect.
        /// </summary>
        /// <remarks>This method applies a mouse-over visual effect to the button and sends a
        /// corresponding command  with the button's name. Ensure that the sender is a <see cref="Button"/> before
        /// invoking this method.</remarks>
        /// <param name="sender">The source of the event, typically the button that triggered the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void buttonCommunicatorTest_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                setMouseOverEffect(btn.Name);
                sendMessageCommand("setMouseOverEffect", btn.Name);
            }
        }


        /// <summary>
        /// Handles the MouseLeave event for the buttonCommunicatorTest control. Removes the mouse-over effect and sends
        /// a command to clear the effect.
        /// </summary>
        /// <param name="sender">The source of the event, typically the buttonCommunicatorTest control.</param>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        private void buttonCommunicatorTest_MouseLeave(object sender, EventArgs e)
        {
            setMouseOverEffect(string.Empty);
            sendMessageCommand("setMouseOverEffect", "");

        }

        /// <summary>
        /// Handles the click event for the "Communicator Test" button.
        /// </summary>
        /// <param name="sender">The source of the event, typically the button that was clicked.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void buttonCommunicatorTest_Click(object sender, EventArgs e)
        {
            openTestForm(nameof(FormClientCommunicatorTest));
            sendMessageCommand("formOpened", nameof(FormClientCommunicatorTest));
        }

        private void buttonCommunicator_Click(object sender, EventArgs e)
        {
            openTestForm(nameof(FormClientCommunicatorRequestReply));
            sendMessageCommand("formOpened", nameof(FormClientCommunicatorRequestReply));
        }

        /// <summary>
        /// This event handler is triggered when the form is closed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormClientSelector_FormClosed(object sender, FormClosedEventArgs e)
        {
            zeroMQClientCommunicator.StopAll();

        }
        #endregion

        #region Methods

        /// <summary>
        /// This method initializes the ZeroMQ communicator for client-server communication.
        /// </summary>
        private void InitCommunicator()
        {


            if (zeroMQClientCommunicator == null)
            {
                zeroMQClientCommunicator = new ZeroMQCommunicator();
                WriteLine("zeroMQServerCommunicator created");
                zeroMQClientCommunicator.AddPairBind(
                    name: "ServerPair",
                    port: 5700);
                WriteLine("The PairBind endpoint 'ServerPair' added on port 5600");

                // Subscribe to the DataReceived event to handle incoming messages
                zeroMQClientCommunicator.DataReceived += ZeroMQClientCommunicator_DataReceived;

                // Start the communicator to begin sending and receiving messages
                zeroMQClientCommunicator.StartAll();
            }
            else
            {
                MessageBox.Show(EndpointKind.PairBind + " 'ServerPair' already created");
                WriteLine(EndpointKind.PairBind + " 'ServerPair' already created");
            }
        }



        /// <summary>
        /// Appends the specified text to the log display and writes it to the debug output.
        /// </summary>
        /// <remarks>If the log display control's handle is not created, the text will not be appended to
        /// the log display. The method ensures thread-safe updates to the log display by synchronizing with the UI
        /// thread.</remarks>
        /// <param name="text">The text to append to the log display and write to the debug output. Cannot be null.</param>
        private void WriteLine(string text)
        {
            try
            {
                if (this.textBoxLog.IsHandleCreated)
                    UIThreadSync(this.textBoxLog, () => textBoxLog.AppendText(text + Environment.NewLine));
                Debug.WriteLine(text);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("WriteLine Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Sets a visual effect on a button when the mouse hovers over it by changing its background color.
        /// </summary>
        /// <remarks>This method iterates through all controls in the current container and applies the
        /// hover effect only to buttons. The background color of the specified button is set to <see
        /// cref="Color.LightBlue"/>, while other buttons are reset to their default color.</remarks>
        /// <param name="buttonName">The name of the button to apply the hover effect to. The background color of this button will change to
        /// indicate the hover state.</param>
        private void setMouseOverEffect(string buttonName)
        {
            foreach (Control control in Controls)
            {
                if (control is Button btn)
                    btn.BackColor = btn.Name == buttonName ? Color.LightBlue : SystemColors.Control;
            }
        }

        /// <summary>
        /// Threads a command message to the server via the ZeroMQ client communicator.
        /// </summary>
        /// <param name="commandName"></param>
        /// <param name="commandParameter"></param>
        private void sendMessageCommand(string commandName, string commandParameter)
        {
            if (zeroMQClientCommunicator != null)
            {
                MessageSelectorCommand messageSelectorCommand = new MessageSelectorCommand(commandName, commandParameter);
                try
                {
                    zeroMQClientCommunicator.SendMessage("ServerPair", messageSelectorCommand);
                    WriteLine($"To ServerPair -> {commandName} | {commandParameter}");
                }
                catch (Exception ex)
                {

                    WriteLine("Error: " + ex.Message);
                }
            }
            else
            {
                WriteLine("serverPointToPointCommunicator already destroyed");
            }
        }

        /// <summary>
        /// Opens a specified test form by its name and manages its lifecycle.
        /// </summary>
        /// <remarks>The method hides the current form and displays the specified test form. When the test
        /// form is closed,  the current form is shown again, and a "formClosed" message is sent with the name of the
        /// closed form.</remarks>
        /// <param name="formName">The name of the form to open. Must match the name of a supported test form.</param>
        private void openTestForm(string formName)
        {

            switch (formName)
            {
                case nameof(FormClientCommunicatorTest):
                    formToOpen = new FormClientCommunicatorTest();
                    break;
                case nameof(FormClientCommunicatorRequestReply):
                    formToOpen = new FormClientCommunicatorRequestReply();
                    break;
                default:
                    break;
            }

            formToOpen.FormClosed += (s, args) =>
            {
                this.Show();
                formToOpen = null;
                sendMessageCommand("formClosed", s.GetType().Name);
            };
            formToOpen.StartPosition = FormStartPosition.Manual;
            formToOpen.Location = this.Location;
            formToOpen.Show();
            this.Hide();
        }

        /// <summary>
        /// Closes the currently open form if its name matches the specified form name.
        /// </summary>
        /// <remarks>If no form is currently open or the name does not match, the method performs no
        /// action.</remarks>
        /// <param name="formName">The name of the form to close. This must match the type name of the currently open form.</param>
        private void closeTestForm(string formName)
        {
            if (formToOpen != null
                && formToOpen.GetType().Name == formName)
            {
                formToOpen.Close();
                formToOpen = null;
            }
        }

        /// <summary>
        /// Executes the Action on the UI thread, block execution on the calling thread. <br/>
        /// Example: () =&gt; { this.myLabel.Text = "Text Goes Here"; ... }
        /// </summary>
        /// <param name="control"></param>
        /// <param name="action"></param>
        public void UIThreadSync(Control control, Action action)
        {
            if (control.InvokeRequired)
            {
                control.Invoke((MethodInvoker)delegate
                {
                    action();
                });
            }
            else
            {
                action();
            }
        }


        #endregion


    }
}
