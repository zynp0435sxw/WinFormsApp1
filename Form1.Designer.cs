namespace WinFormsApp1
{
    partial class Form1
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
            btnReadReg_Click = new Button();
            btnConnect = new Button();
            txtRealtimePos = new TextBox();
            txtIp = new TextBox();
            txtRealtimeIO = new TextBox();
            txtRealtimeRegs = new TextBox();
            btnReadAlarms = new Button();
            btnReadPos = new Button();
            btnWritePos = new Button();
            btnReadReg = new Button();
            btnWriteReg = new Button();
            btnReadIO = new Button();
            txtLog = new TextBox();
            txtRegIndex = new TextBox();
            txtRegValue = new TextBox();
            textBox2 = new TextBox();
            txtPosWrite = new TextBox();
            chkAutoRefresh = new CheckBox();
            SuspendLayout();
            // 
            // btnReadReg_Click
            // 
            btnReadReg_Click.Location = new Point(12, 47);
            btnReadReg_Click.Name = "btnReadReg_Click";
            btnReadReg_Click.Size = new Size(94, 29);
            btnReadReg_Click.TabIndex = 0;
            btnReadReg_Click.Text = "读寄存器";
            btnReadReg_Click.UseVisualStyleBackColor = true;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(12, 12);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(94, 29);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "连接";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click_Click;
            // 
            // txtRealtimePos
            // 
            txtRealtimePos.Location = new Point(431, 84);
            txtRealtimePos.Name = "txtRealtimePos";
            txtRealtimePos.Size = new Size(364, 27);
            txtRealtimePos.TabIndex = 1;
            // 
            // txtIp
            // 
            txtIp.Location = new Point(112, 12);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(125, 27);
            txtIp.TabIndex = 1;
            txtIp.Text = "192.18.1.17";
            // 
            // txtRealtimeIO
            // 
            txtRealtimeIO.Location = new Point(431, 120);
            txtRealtimeIO.Name = "txtRealtimeIO";
            txtRealtimeIO.Size = new Size(125, 27);
            txtRealtimeIO.TabIndex = 1;
            // 
            // txtRealtimeRegs
            // 
            txtRealtimeRegs.Location = new Point(431, 156);
            txtRealtimeRegs.Name = "txtRealtimeRegs";
            txtRealtimeRegs.Size = new Size(125, 27);
            txtRealtimeRegs.TabIndex = 1;
            // 
            // btnReadAlarms
            // 
            btnReadAlarms.Location = new Point(12, 82);
            btnReadAlarms.Name = "btnReadAlarms";
            btnReadAlarms.Size = new Size(94, 29);
            btnReadAlarms.TabIndex = 0;
            btnReadAlarms.Text = "读报警";
            btnReadAlarms.UseVisualStyleBackColor = true;
            btnReadAlarms.Click += btnReadAlarms_Click;
            // 
            // btnReadPos
            // 
            btnReadPos.Location = new Point(12, 117);
            btnReadPos.Name = "btnReadPos";
            btnReadPos.Size = new Size(94, 29);
            btnReadPos.TabIndex = 0;
            btnReadPos.Text = "读位置";
            btnReadPos.UseVisualStyleBackColor = true;
            btnReadPos.Click += btnReadPos_ClickAsync;
            // 
            // btnWritePos
            // 
            btnWritePos.Location = new Point(12, 152);
            btnWritePos.Name = "btnWritePos";
            btnWritePos.Size = new Size(94, 29);
            btnWritePos.TabIndex = 0;
            btnWritePos.Text = "写位置";
            btnWritePos.UseVisualStyleBackColor = true;
            btnWritePos.Click += btnWritePos_Click;
            // 
            // btnReadReg
            // 
            btnReadReg.Location = new Point(12, 187);
            btnReadReg.Name = "btnReadReg";
            btnReadReg.Size = new Size(94, 29);
            btnReadReg.TabIndex = 0;
            btnReadReg.Text = "读R寄存器";
            btnReadReg.UseVisualStyleBackColor = true;
            // 
            // btnWriteReg
            // 
            btnWriteReg.Location = new Point(12, 222);
            btnWriteReg.Name = "btnWriteReg";
            btnWriteReg.Size = new Size(94, 29);
            btnWriteReg.TabIndex = 0;
            btnWriteReg.Text = "写R寄存器";
            btnWriteReg.UseVisualStyleBackColor = true;
            // 
            // btnReadIO
            // 
            btnReadIO.Location = new Point(12, 257);
            btnReadIO.Name = "btnReadIO";
            btnReadIO.Size = new Size(94, 29);
            btnReadIO.TabIndex = 0;
            btnReadIO.Text = "读IO";
            btnReadIO.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(283, 14);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(125, 27);
            txtLog.TabIndex = 1;
            txtLog.Text = "log";
            // 
            // txtRegIndex
            // 
            txtRegIndex.Location = new Point(112, 189);
            txtRegIndex.Name = "txtRegIndex";
            txtRegIndex.Size = new Size(125, 27);
            txtRegIndex.TabIndex = 1;
            txtRegIndex.Text = "寄存器号";
            // 
            // txtRegValue
            // 
            txtRegValue.Location = new Point(252, 189);
            txtRegValue.Name = "txtRegValue";
            txtRegValue.Size = new Size(125, 27);
            txtRegValue.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(603, 288);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 1;
            textBox2.Text = "寄存器号";
            // 
            // txtPosWrite
            // 
            txtPosWrite.Location = new Point(112, 153);
            txtPosWrite.Name = "txtPosWrite";
            txtPosWrite.Size = new Size(125, 27);
            txtPosWrite.TabIndex = 1;
            // 
            // chkAutoRefresh
            // 
            chkAutoRefresh.AutoSize = true;
            chkAutoRefresh.Location = new Point(392, 240);
            chkAutoRefresh.Name = "chkAutoRefresh";
            chkAutoRefresh.Size = new Size(109, 24);
            chkAutoRefresh.TabIndex = 2;
            chkAutoRefresh.Text = "checkBox1";
            chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chkAutoRefresh);
            Controls.Add(textBox2);
            Controls.Add(txtRegIndex);
            Controls.Add(txtLog);
            Controls.Add(txtPosWrite);
            Controls.Add(txtRegValue);
            Controls.Add(txtIp);
            Controls.Add(txtRealtimeRegs);
            Controls.Add(txtRealtimeIO);
            Controls.Add(txtRealtimePos);
            Controls.Add(btnConnect);
            Controls.Add(btnReadIO);
            Controls.Add(btnWriteReg);
            Controls.Add(btnReadReg);
            Controls.Add(btnWritePos);
            Controls.Add(btnReadPos);
            Controls.Add(btnReadAlarms);
            Controls.Add(btnReadReg_Click);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnReadReg_Click;
        private Button btnConnect;
        private TextBox txtRealtimePos;
        private TextBox txtIp;
        private TextBox txtRealtimeIO;
        private TextBox txtRealtimeRegs;
        private Button btnReadAlarms;
        private Button btnReadPos;
        private Button btnWritePos;
        private Button btnReadReg;
        private Button btnWriteReg;
        private Button btnReadIO;
        private TextBox txtLog;
        private TextBox txtRegIndex;
        private TextBox txtRegValue;
        private TextBox textBox2;
        private TextBox txtPosWrite;
        private CheckBox chkAutoRefresh;
    }
}
