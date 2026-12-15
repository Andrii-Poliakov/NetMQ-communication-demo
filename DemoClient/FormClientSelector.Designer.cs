namespace DemoClient
{
    partial class FormClientSelector
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonCommunicatorTest = new Button();
            textBoxLog = new TextBox();
            buttonCommunicator = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // buttonCommunicatorTest
            // 
            buttonCommunicatorTest.Location = new Point(11, 54);
            buttonCommunicatorTest.Name = "buttonCommunicatorTest";
            buttonCommunicatorTest.Size = new Size(247, 46);
            buttonCommunicatorTest.TabIndex = 2;
            buttonCommunicatorTest.Text = "ZeroMQPointToPointCommunicator\r\nZeroMqRequestResponseCommunicator";
            buttonCommunicatorTest.UseVisualStyleBackColor = true;
            buttonCommunicatorTest.Click += buttonCommunicatorTest_Click;
            buttonCommunicatorTest.MouseEnter += buttonCommunicatorTest_MouseEnter;
            buttonCommunicatorTest.MouseLeave += buttonCommunicatorTest_MouseLeave;
            // 
            // textBoxLog
            // 
            textBoxLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxLog.Location = new Point(264, 54);
            textBoxLog.Multiline = true;
            textBoxLog.Name = "textBoxLog";
            textBoxLog.Size = new Size(538, 420);
            textBoxLog.TabIndex = 7;
            // 
            // buttonCommunicator
            // 
            buttonCommunicator.Location = new Point(12, 106);
            buttonCommunicator.Name = "buttonCommunicator";
            buttonCommunicator.Size = new Size(246, 42);
            buttonCommunicator.TabIndex = 8;
            buttonCommunicator.Text = "ZeroMQCommunicator\r\nRequestReply";
            buttonCommunicator.UseVisualStyleBackColor = true;
            buttonCommunicator.Click += buttonCommunicator_Click;
            buttonCommunicator.MouseEnter += buttonCommunicatorTest_MouseEnter;
            buttonCommunicator.MouseLeave += buttonCommunicatorTest_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(199, 30);
            label1.TabIndex = 16;
            label1.Text = "Client Test Selector";
            // 
            // FormClientSelector
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 486);
            Controls.Add(label1);
            Controls.Add(buttonCommunicator);
            Controls.Add(textBoxLog);
            Controls.Add(buttonCommunicatorTest);
            Name = "FormClientSelector";
            Text = "FormClientSelector";
            FormClosed += FormClientSelector_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCommunicatorTest;
        private TextBox textBoxLog;
        private Button buttonCommunicator;
        private Label label1;
    }
}