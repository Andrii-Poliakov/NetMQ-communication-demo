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

namespace DemoServer
{
    public partial class FormServerSelector : Form
    {
        #region Fields

        /// <summary> Represents the ZeroMQ communicator with client used for sending and receiving messages. </summary>
        ZeroMQCommunicator zeroMQClientCommunicator;

        /// <summary> Represents the form that is currently open. </summary>
        Form formToOpen;

        #endregion

        #region Constructor

        public FormServerSelector()
        {
            InitializeComponent();
            InitCommunicator();
        }

        #endregion

        #region Event handlers

        /// <summary>
        /// This event handler is triggered when data is received by the ZeroMQ client communicator.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="name"></param>
        /// <param name="dataObject"></param>
        private void ZeroMQClientCommunicator_DataReceived(object sender, string name, object dataObject)
        {
            if (dataObject is MessageBase messageBody)
            {
                if (name == "ClientPair")
                {
                    if (messageBody is MessageSelectorCommand cmd)
                    {
                        WriteLine($"From {name} - {cmd.CommandName} | {cmd.CommandParameter}");
                        switch (cmd.CommandName)
                        {
                            case "setMouseOverEffect":
                                setMouseOverEffect(cmd.CommandParameter);
                                break;
                            case "formOpened":
                                if (cmd.CommandParameter == "FormClientCommunicatorTest")
                                    UIThreadSync(this, () => openTestForm(nameof(FormServerCommunicatorTest)));
                                if (cmd.CommandParameter == "FormClientCommunicatorRequestReply")
                                    UIThreadSync(this, () => openTestForm(nameof(FormServerCommunicatorRequestReply)));
                                break;
                            case "formClosed":
                                if (cmd.CommandParameter == "FormClientCommunicatorTest")
                                    UIThreadSync(this, () => closeTestForm(nameof(FormServerCommunicatorTest)));
                                if (cmd.CommandParameter == "FormClientCommunicatorRequestReply")
                                    UIThreadSync(this, () => closeTestForm(nameof(FormServerCommunicatorRequestReply)));
                                break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles the MouseEnter event for the button and applies a visual effect.
        /// </summary>
        /// <param name="sender">The button that triggered the event.</param>
        /// <param name="e">The event data associated with the MouseEnter event.</param>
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
        /// a command to notify the change.
        /// </summary>
        /// <param name="sender">The source of the event, typically the buttonCommunicatorTest control.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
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
            openTestForm(nameof(FormServerCommunicatorTest));
            sendMessageCommand("formOpened", nameof(FormServerCommunicatorTest));
        }

        private void buttonCommunicator_Click(object sender, EventArgs e)
        {
            openTestForm(nameof(FormServerCommunicatorRequestReply));
            sendMessageCommand("formOpened", nameof(FormServerCommunicatorRequestReply));
        }


        private void FormServerSelector_FormClosed(object sender, FormClosedEventArgs e)
        {
            zeroMQClientCommunicator.StopAll();
        }

        #endregion

        #region Methods

        /// <summary>
        /// This method initializes the ZeroMQ client communicator if it has not already been created.
        /// </summary>
        private void InitCommunicator()
        {
            if (zeroMQClientCommunicator == null)
            {
                zeroMQClientCommunicator = new ZeroMQCommunicator();
                WriteLine("zeroMQServerCommunicator created");
                zeroMQClientCommunicator.AddPairConnect(
                    name: "ClientPair",
                    port: 5700);
                WriteLine("The PairBind endpoint 'ClientPair' added on port 5600");

                // Subscribe to the DataReceived event to handle incoming messages
                zeroMQClientCommunicator.DataReceived += ZeroMQClientCommunicator_DataReceived;

                // Start the communicator to begin sending and receiving messages
                zeroMQClientCommunicator.StartAll();
            }
            else
            {
                MessageBox.Show(EndpointKind.PairBind + " 'ClientPair' already created");
                WriteLine(EndpointKind.PairBind + " 'ClientPair' already created");
            }
        }

        /// <summary>
        /// Appends the specified text to the log text box and writes it to the debug output.
        /// </summary>
        /// <remarks>If the log text box's handle is not created, the text will only be written to the
        /// debug output. This method ensures thread-safe updates to the log text box by invoking the operation on the
        /// UI thread.</remarks>
        /// <param name="text">The text to append to the log and write to the debug output. Cannot be null.</param>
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
        /// Updates the visual appearance of buttons to apply a "mouse over" effect for the specified button.
        /// </summary>
        /// <remarks>This method sets the background color of the specified button to indicate a "mouse
        /// over" state,  while resetting the background color of all other buttons to their default state.</remarks>
        /// <param name="buttonName">The name of the button to highlight with the "mouse over" effect.</param>
        private void setMouseOverEffect(string buttonName)
        {
            foreach (Control control in Controls)
            {
                if (control is Button btn)
                    btn.BackColor = btn.Name == buttonName ? Color.LightBlue : SystemColors.Control;
            }
        }

        /// <summary>
        /// Sends a command message to the server using the specified command name and parameter.
        /// </summary>
        /// <remarks>This method sends a <see cref="MessageSelectorCommand"/> to the server via the 
        /// <c>serverPointToPointCommunicator</c>. If the communicator is null, the method logs a message  indicating
        /// that the communicator has been destroyed. Any exceptions encountered during the  message transmission are
        /// caught and logged.</remarks>
        /// <param name="commandName">The name of the command to send. This value cannot be null or empty.</param>
        /// <param name="commandParameter">The parameter associated with the command. This value cannot be null or empty.</param>
        private void sendMessageCommand(string commandName, string commandParameter)
        {
            if (zeroMQClientCommunicator != null)
            {
                MessageSelectorCommand cmd = new MessageSelectorCommand(commandName, commandParameter);
                try
                {
                    zeroMQClientCommunicator.SendMessage("ClientPair", cmd);
                    WriteLine($"To ClientPair -> {commandName} | {commandParameter}");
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
        /// form is closed,  the current form is shown again, and a message is sent indicating that the form has been
        /// closed.</remarks>
        /// <param name="formName">The name of the form to open. Must match the name of a supported test form.</param>
        private void openTestForm(string formName)
        {

            switch (formName)
            {
                case nameof(FormServerCommunicatorTest):
                    formToOpen = new FormServerCommunicatorTest();
                    break;
                case nameof(FormServerCommunicatorRequestReply):
                    formToOpen = new FormServerCommunicatorRequestReply();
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
