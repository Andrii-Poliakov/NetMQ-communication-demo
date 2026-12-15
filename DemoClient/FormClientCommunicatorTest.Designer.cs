namespace DemoClient
{
    partial class FormClientCommunicatorTest
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonSendTextMessage = new Button();
            buttonCreate = new Button();
            buttonDestroy = new Button();
            buttonRequestTextStatus = new Button();
            buttonSendDateTime = new Button();
            buttonClear = new Button();
            textBoxLog = new TextBox();
            label1 = new Label();
            buttonStop = new Button();
            buttonStart = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // buttonSendTextMessage
            // 
            buttonSendTextMessage.Location = new Point(12, 58);
            buttonSendTextMessage.Name = "buttonSendTextMessage";
            buttonSendTextMessage.Size = new Size(228, 35);
            buttonSendTextMessage.TabIndex = 0;
            buttonSendTextMessage.Text = "Send text message";
            buttonSendTextMessage.UseVisualStyleBackColor = true;
            buttonSendTextMessage.Click += buttonSendTextMessage_Click;
            // 
            // buttonCreate
            // 
            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(12, 439);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(228, 35);
            buttonCreate.TabIndex = 1;
            buttonCreate.Text = "Create communicator";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonDestroy
            // 
            buttonDestroy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDestroy.Location = new Point(12, 398);
            buttonDestroy.Name = "buttonDestroy";
            buttonDestroy.Size = new Size(228, 35);
            buttonDestroy.TabIndex = 2;
            buttonDestroy.Text = "Destroy communicator";
            buttonDestroy.UseVisualStyleBackColor = true;
            buttonDestroy.Click += buttonDestroy_Click;
            // 
            // buttonRequestTextStatus
            // 
            buttonRequestTextStatus.Location = new Point(12, 140);
            buttonRequestTextStatus.Name = "buttonRequestTextStatus";
            buttonRequestTextStatus.Size = new Size(228, 35);
            buttonRequestTextStatus.TabIndex = 3;
            buttonRequestTextStatus.Text = "Request Text Status message";
            buttonRequestTextStatus.UseVisualStyleBackColor = true;
            buttonRequestTextStatus.Click += buttonRequestTextStatus_Click;
            // 
            // buttonSendDateTime
            // 
            buttonSendDateTime.Location = new Point(12, 99);
            buttonSendDateTime.Name = "buttonSendDateTime";
            buttonSendDateTime.Size = new Size(228, 35);
            buttonSendDateTime.TabIndex = 4;
            buttonSendDateTime.Text = "Send DateTime message";
            buttonSendDateTime.UseVisualStyleBackColor = true;
            buttonSendDateTime.Click += buttonSendDateTime_Click;
            // 
            // buttonClear
            // 
            buttonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClear.Location = new Point(702, 14);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(101, 35);
            buttonClear.TabIndex = 5;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // textBoxLog
            // 
            textBoxLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxLog.Location = new Point(246, 55);
            textBoxLog.Multiline = true;
            textBoxLog.Name = "textBoxLog";
            textBoxLog.Size = new Size(557, 420);
            textBoxLog.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(70, 30);
            label1.TabIndex = 7;
            label1.Text = "Client";
            // 
            // buttonStop
            // 
            buttonStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonStop.Location = new Point(12, 298);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(228, 35);
            buttonStop.TabIndex = 8;
            buttonStop.Text = "Stop communicator";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonStart
            // 
            buttonStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonStart.Location = new Point(12, 339);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(228, 35);
            buttonStart.TabIndex = 9;
            buttonStart.Text = "Start communicator";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(246, 24);
            label2.Name = "label2";
            label2.Size = new Size(442, 15);
            label2.TabIndex = 10;
            label2.Text = "ZeroMQPointToPointCommunicator and ZeroMqRequestResponseCommunicator";
            // 
            // FormClientCommunicatorTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 486);
            Controls.Add(label2);
            Controls.Add(buttonStart);
            Controls.Add(buttonStop);
            Controls.Add(label1);
            Controls.Add(textBoxLog);
            Controls.Add(buttonClear);
            Controls.Add(buttonSendDateTime);
            Controls.Add(buttonRequestTextStatus);
            Controls.Add(buttonDestroy);
            Controls.Add(buttonCreate);
            Controls.Add(buttonSendTextMessage);
            Name = "FormClientCommunicatorTest";
            Text = "Form Client";
            FormClosed += FormClientCommunicatorTest_FormClosed;
            Load += FormClient_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSendTextMessage;
        private Button buttonCreate;
        private Button buttonDestroy;
        private Button buttonRequestTextStatus;
        private Button buttonSendDateTime;
        private Button buttonClear;
        private TextBox textBoxLog;
        private Label label1;
        private Button buttonStop;
        private Button buttonStart;
        private Label label2;
    }
}
