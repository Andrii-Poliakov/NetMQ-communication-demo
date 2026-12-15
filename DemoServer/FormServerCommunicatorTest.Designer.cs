namespace DemoServer
{
    partial class FormServerCommunicatorTest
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
            label1 = new Label();
            textBoxLog = new TextBox();
            buttonClear = new Button();
            buttonSendDateTime = new Button();
            buttonDestroy = new Button();
            buttonSendTextMessage = new Button();
            buttonCreate = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(75, 30);
            label1.TabIndex = 14;
            label1.Text = "Server";
            // 
            // textBoxLog
            // 
            textBoxLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxLog.Location = new Point(246, 55);
            textBoxLog.Multiline = true;
            textBoxLog.Name = "textBoxLog";
            textBoxLog.Size = new Size(557, 420);
            textBoxLog.TabIndex = 13;
            // 
            // buttonClear
            // 
            buttonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClear.Location = new Point(702, 14);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(101, 35);
            buttonClear.TabIndex = 12;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonSendDateTime
            // 
            buttonSendDateTime.Location = new Point(12, 96);
            buttonSendDateTime.Name = "buttonSendDateTime";
            buttonSendDateTime.Size = new Size(228, 35);
            buttonSendDateTime.TabIndex = 11;
            buttonSendDateTime.Text = "Send DateTime message";
            buttonSendDateTime.UseVisualStyleBackColor = true;
            buttonSendDateTime.Click += buttonSendDateTime_Click;
            // 
            // buttonDestroy
            // 
            buttonDestroy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDestroy.Location = new Point(12, 398);
            buttonDestroy.Name = "buttonDestroy";
            buttonDestroy.Size = new Size(228, 35);
            buttonDestroy.TabIndex = 9;
            buttonDestroy.Text = "Destroy communicator";
            buttonDestroy.UseVisualStyleBackColor = true;
            buttonDestroy.Click += buttonDestroy_Click;
            // 
            // buttonSendTextMessage
            // 
            buttonSendTextMessage.Location = new Point(12, 55);
            buttonSendTextMessage.Name = "buttonSendTextMessage";
            buttonSendTextMessage.Size = new Size(228, 35);
            buttonSendTextMessage.TabIndex = 8;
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
            buttonCreate.TabIndex = 15;
            buttonCreate.Text = "Create communicator";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(246, 24);
            label2.Name = "label2";
            label2.Size = new Size(442, 15);
            label2.TabIndex = 16;
            label2.Text = "ZeroMQPointToPointCommunicator and ZeroMqRequestResponseCommunicator";
            // 
            // FormServerCommunicatorTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 486);
            Controls.Add(label2);
            Controls.Add(buttonCreate);
            Controls.Add(label1);
            Controls.Add(textBoxLog);
            Controls.Add(buttonClear);
            Controls.Add(buttonSendDateTime);
            Controls.Add(buttonDestroy);
            Controls.Add(buttonSendTextMessage);
            Name = "FormServerCommunicatorTest";
            Text = "Form Server";
            FormClosed += FormServerCommunicatorTest_FormClosed;
            Load += FormServer_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxLog;
        private Button buttonClear;
        private Button buttonSendDateTime;
        private Button buttonDestroy;
        private Button buttonSendTextMessage;
        private Button buttonCreate;
        private Label label2;
    }
}
