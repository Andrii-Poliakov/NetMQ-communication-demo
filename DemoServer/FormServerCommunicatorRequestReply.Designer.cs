namespace DemoServer
{
    partial class FormServerCommunicatorRequestReply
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
            buttonDestroy = new Button();
            buttonCreate = new Button();
            label2 = new Label();
            buttonStop = new Button();
            buttonStart = new Button();
            label3 = new Label();
            textBoxReply = new TextBox();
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
            // buttonDestroy
            // 
            buttonDestroy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDestroy.Location = new Point(12, 278);
            buttonDestroy.Name = "buttonDestroy";
            buttonDestroy.Size = new Size(114, 44);
            buttonDestroy.TabIndex = 9;
            buttonDestroy.Text = "Destroy communicator";
            buttonDestroy.UseVisualStyleBackColor = true;
            buttonDestroy.Click += buttonDestroy_Click;
            // 
            // buttonCreate
            // 
            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(12, 328);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(114, 44);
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
            label2.Size = new Size(206, 15);
            label2.TabIndex = 16;
            label2.Text = "ZeroMQCommunicator RequestReply";
            // 
            // buttonStop
            // 
            buttonStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonStop.Location = new Point(12, 151);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(114, 44);
            buttonStop.TabIndex = 17;
            buttonStop.Text = "Stop communicator";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonStart
            // 
            buttonStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonStart.Location = new Point(12, 201);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(114, 44);
            buttonStart.TabIndex = 18;
            buttonStart.Text = "Start communicator";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 58);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 19;
            label3.Text = "Replyer";
            // 
            // textBoxReply
            // 
            textBoxReply.Location = new Point(15, 84);
            textBoxReply.Name = "textBoxReply";
            textBoxReply.Size = new Size(111, 23);
            textBoxReply.TabIndex = 20;
            textBoxReply.Text = "REPLAY TEXT";
            // 
            // FormServerCommunicatorRequestReply
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 486);
            Controls.Add(textBoxReply);
            Controls.Add(label3);
            Controls.Add(buttonStart);
            Controls.Add(buttonStop);
            Controls.Add(label2);
            Controls.Add(buttonCreate);
            Controls.Add(label1);
            Controls.Add(textBoxLog);
            Controls.Add(buttonClear);
            Controls.Add(buttonDestroy);
            Name = "FormServerCommunicatorRequestReply";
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
        private Button buttonDestroy;
        private Button buttonCreate;
        private Label label2;
        private Button buttonStop;
        private Button buttonStart;
        private Label label3;
        private TextBox textBoxReply;
    }
}
