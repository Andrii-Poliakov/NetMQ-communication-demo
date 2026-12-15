namespace DemoClient
{
    partial class FormClientCommunicatorRequestReply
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
            buttonRequest = new Button();
            buttonCreate = new Button();
            buttonDestroy = new Button();
            buttonClear = new Button();
            textBoxLog = new TextBox();
            label1 = new Label();
            buttonStop = new Button();
            buttonStart = new Button();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // buttonRequest
            // 
            buttonRequest.Location = new Point(12, 76);
            buttonRequest.Name = "buttonRequest";
            buttonRequest.Size = new Size(114, 44);
            buttonRequest.TabIndex = 0;
            buttonRequest.Text = "Send text request";
            buttonRequest.UseVisualStyleBackColor = true;
            buttonRequest.Click += buttonRequest_Click;
            // 
            // buttonCreate
            // 
            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(12, 321);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(114, 44);
            buttonCreate.TabIndex = 1;
            buttonCreate.Text = "Create communicator";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonDestroy
            // 
            buttonDestroy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDestroy.Location = new Point(12, 271);
            buttonDestroy.Name = "buttonDestroy";
            buttonDestroy.Size = new Size(114, 44);
            buttonDestroy.TabIndex = 2;
            buttonDestroy.Text = "Destroy communicator";
            buttonDestroy.UseVisualStyleBackColor = true;
            buttonDestroy.Click += buttonDestroy_Click;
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
            buttonStop.Location = new Point(12, 147);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(114, 44);
            buttonStop.TabIndex = 8;
            buttonStop.Text = "Stop communicator";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonStart
            // 
            buttonStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonStart.Location = new Point(12, 197);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(114, 44);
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
            label2.Size = new Size(206, 15);
            label2.TabIndex = 17;
            label2.Text = "ZeroMQCommunicator RequestReply";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 58);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 20;
            label3.Text = "Requester";
            // 
            // FormClientCommunicatorRequestReply
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 486);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(buttonStart);
            Controls.Add(buttonStop);
            Controls.Add(label1);
            Controls.Add(textBoxLog);
            Controls.Add(buttonClear);
            Controls.Add(buttonDestroy);
            Controls.Add(buttonCreate);
            Controls.Add(buttonRequest);
            Name = "FormClientCommunicatorRequestReply";
            Text = "Form Client";
            FormClosed += FormClientCommunicatorTest_FormClosed;
            Load += FormClient_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonRequest;
        private Button buttonCreate;
        private Button buttonDestroy;
        private Button buttonClear;
        private TextBox textBoxLog;
        private Label label1;
        private Button buttonStop;
        private Button buttonStart;
        private Label label2;
        private Label label3;
    }
}
