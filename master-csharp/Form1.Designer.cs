namespace MODBUS_RTU
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txt_SlaveNum = new System.Windows.Forms.TextBox();
            this.cbSerialPort = new System.Windows.Forms.ComboBox();
            this.cbDataBits = new System.Windows.Forms.ComboBox();
            this.cbParity = new System.Windows.Forms.ComboBox();
            this.cbStop = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnswitch = new System.Windows.Forms.Button();
            this.cbBaudRate = new System.Windows.Forms.ComboBox();
            this.btn_SearchSerialPort = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtReDataEX = new System.Windows.Forms.TextBox();
            this.btn_03Cmd = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtReceive = new System.Windows.Forms.TextBox();
            this.txtSendComFrame = new System.Windows.Forms.TextBox();
            this.txt_ReadRegNum = new System.Windows.Forms.TextBox();
            this.txt_ReadRegAddr = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txt_WriteRegValue = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.Label155 = new System.Windows.Forms.Label();
            this.txt_WriteRegAddr = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // timer1
            // 
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "串口设置";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(109, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "串口";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "波特率";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "停止位";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(172, 108);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "校验位";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(172, 161);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 5;
            this.label6.Text = "数据位";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Location = new System.Drawing.Point(12, 12);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txt_SlaveNum);
            this.splitContainer1.Panel1.Controls.Add(this.cbSerialPort);
            this.splitContainer1.Panel1.Controls.Add(this.cbDataBits);
            this.splitContainer1.Panel1.Controls.Add(this.cbParity);
            this.splitContainer1.Panel1.Controls.Add(this.cbStop);
            this.splitContainer1.Panel1.Controls.Add(this.label8);
            this.splitContainer1.Panel1.Controls.Add(this.btnswitch);
            this.splitContainer1.Panel1.Controls.Add(this.cbBaudRate);
            this.splitContainer1.Panel1.Controls.Add(this.btn_SearchSerialPort);
            this.splitContainer1.Panel1.Controls.Add(this.label7);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.label6);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.label5);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            this.splitContainer1.Panel2Collapsed = true;
            this.splitContainer1.Size = new System.Drawing.Size(345, 367);
            this.splitContainer1.SplitterDistance = 226;
            this.splitContainer1.TabIndex = 6;
            // 
            // txt_SlaveNum
            // 
            this.txt_SlaveNum.Location = new System.Drawing.Point(151, 273);
            this.txt_SlaveNum.Name = "txt_SlaveNum";
            this.txt_SlaveNum.Size = new System.Drawing.Size(117, 25);
            this.txt_SlaveNum.TabIndex = 13;
            this.txt_SlaveNum.TextChanged += new System.EventHandler(this.txt_SlaveNum_TextChanged);
            // 
            // cbSerialPort
            // 
            this.cbSerialPort.FormattingEnabled = true;
            this.cbSerialPort.Location = new System.Drawing.Point(59, 63);
            this.cbSerialPort.Name = "cbSerialPort";
            this.cbSerialPort.Size = new System.Drawing.Size(50, 23);
            this.cbSerialPort.TabIndex = 11;
            this.cbSerialPort.SelectedIndexChanged += new System.EventHandler(this.cbSerialPort_SelectedIndexChanged);
            // 
            // cbDataBits
            // 
            this.cbDataBits.FormattingEnabled = true;
            this.cbDataBits.Location = new System.Drawing.Point(230, 153);
            this.cbDataBits.Name = "cbDataBits";
            this.cbDataBits.Size = new System.Drawing.Size(101, 23);
            this.cbDataBits.TabIndex = 10;
            this.cbDataBits.SelectedIndexChanged += new System.EventHandler(this.cbDataBits_SelectedIndexChanged);
            // 
            // cbParity
            // 
            this.cbParity.FormattingEnabled = true;
            this.cbParity.Location = new System.Drawing.Point(230, 105);
            this.cbParity.Name = "cbParity";
            this.cbParity.Size = new System.Drawing.Size(101, 23);
            this.cbParity.TabIndex = 9;
            this.cbParity.SelectedIndexChanged += new System.EventHandler(this.cbParity_SelectedIndexChanged);
            // 
            // cbStop
            // 
            this.cbStop.FormattingEnabled = true;
            this.cbStop.Location = new System.Drawing.Point(74, 153);
            this.cbStop.Name = "cbStop";
            this.cbStop.Size = new System.Drawing.Size(92, 23);
            this.cbStop.TabIndex = 7;
            this.cbStop.SelectedIndexChanged += new System.EventHandler(this.cbStop_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(30, 276);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 15);
            this.label8.TabIndex = 7;
            this.label8.Text = "从机0-254";
            // 
            // btnswitch
            // 
            this.btnswitch.ForeColor = System.Drawing.Color.IndianRed;
            this.btnswitch.Location = new System.Drawing.Point(194, 59);
            this.btnswitch.Name = "btnswitch";
            this.btnswitch.Size = new System.Drawing.Size(107, 28);
            this.btnswitch.TabIndex = 8;
            this.btnswitch.Text = "打开串口";
            this.btnswitch.UseVisualStyleBackColor = true;
            this.btnswitch.Click += new System.EventHandler(this.btnswitch_Click);
            // 
            // cbBaudRate
            // 
            this.cbBaudRate.FormattingEnabled = true;
            this.cbBaudRate.Location = new System.Drawing.Point(74, 105);
            this.cbBaudRate.Name = "cbBaudRate";
            this.cbBaudRate.Size = new System.Drawing.Size(92, 23);
            this.cbBaudRate.TabIndex = 7;
            this.cbBaudRate.SelectedIndexChanged += new System.EventHandler(this.cbBaudRate_SelectedIndexChanged);
            // 
            // btn_SearchSerialPort
            // 
            this.btn_SearchSerialPort.ForeColor = System.Drawing.Color.Gold;
            this.btn_SearchSerialPort.Location = new System.Drawing.Point(120, 59);
            this.btn_SearchSerialPort.Name = "btn_SearchSerialPort";
            this.btn_SearchSerialPort.Size = new System.Drawing.Size(59, 28);
            this.btn_SearchSerialPort.TabIndex = 7;
            this.btn_SearchSerialPort.Text = "刷新";
            this.btn_SearchSerialPort.UseVisualStyleBackColor = true;
            this.btn_SearchSerialPort.Click += new System.EventHandler(this.btn_SearchSerialPort_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 15);
            this.label7.TabIndex = 6;
            this.label7.Text = "串口";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtReDataEX);
            this.groupBox1.Controls.Add(this.btn_03Cmd);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtReceive);
            this.groupBox1.Controls.Add(this.txtSendComFrame);
            this.groupBox1.Controls.Add(this.txt_ReadRegNum);
            this.groupBox1.Controls.Add(this.txt_ReadRegAddr);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Location = new System.Drawing.Point(363, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(536, 276);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtReDataEX
            // 
            this.txtReDataEX.BackColor = System.Drawing.SystemColors.Menu;
            this.txtReDataEX.Location = new System.Drawing.Point(115, 212);
            this.txtReDataEX.Multiline = true;
            this.txtReDataEX.Name = "txtReDataEX";
            this.txtReDataEX.Size = new System.Drawing.Size(414, 58);
            this.txtReDataEX.TabIndex = 23;
            // 
            // btn_03Cmd
            // 
            this.btn_03Cmd.ForeColor = System.Drawing.Color.Coral;
            this.btn_03Cmd.Location = new System.Drawing.Point(441, 22);
            this.btn_03Cmd.Name = "btn_03Cmd";
            this.btn_03Cmd.Size = new System.Drawing.Size(88, 27);
            this.btn_03Cmd.TabIndex = 22;
            this.btn_03Cmd.Text = "读取";
            this.btn_03Cmd.UseVisualStyleBackColor = true;
            this.btn_03Cmd.Click += new System.EventHandler(this.btn_03Cmd_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(18, 202);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(82, 15);
            this.label14.TabIndex = 21;
            this.label14.Text = "数据解析：";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(18, 76);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(77, 15);
            this.label13.TabIndex = 20;
            this.label13.Text = "发送(Hex)";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(18, 144);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(77, 15);
            this.label12.TabIndex = 19;
            this.label12.Text = "接收(Hex)";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(216, 29);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(122, 15);
            this.label11.TabIndex = 18;
            this.label11.Text = "寄存器数量(Hex)";
            // 
            // txtReceive
            // 
            this.txtReceive.Location = new System.Drawing.Point(116, 121);
            this.txtReceive.Multiline = true;
            this.txtReceive.Name = "txtReceive";
            this.txtReceive.Size = new System.Drawing.Size(414, 58);
            this.txtReceive.TabIndex = 17;
            // 
            // txtSendComFrame
            // 
            this.txtSendComFrame.Location = new System.Drawing.Point(116, 71);
            this.txtSendComFrame.Multiline = true;
            this.txtSendComFrame.Name = "txtSendComFrame";
            this.txtSendComFrame.Size = new System.Drawing.Size(414, 28);
            this.txtSendComFrame.TabIndex = 16;
            this.txtSendComFrame.TextChanged += new System.EventHandler(this.txtSendComFrame_TextChanged);
            // 
            // txt_ReadRegNum
            // 
            this.txt_ReadRegNum.Location = new System.Drawing.Point(344, 22);
            this.txt_ReadRegNum.Name = "txt_ReadRegNum";
            this.txt_ReadRegNum.Size = new System.Drawing.Size(75, 25);
            this.txt_ReadRegNum.TabIndex = 15;
            // 
            // txt_ReadRegAddr
            // 
            this.txt_ReadRegAddr.Location = new System.Drawing.Point(131, 22);
            this.txt_ReadRegAddr.Name = "txt_ReadRegAddr";
            this.txt_ReadRegAddr.Size = new System.Drawing.Size(75, 25);
            this.txt_ReadRegAddr.TabIndex = 14;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 29);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 15);
            this.label10.TabIndex = 1;
            this.label10.Text = "寄存器起始(Hex)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(18, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(188, 15);
            this.label9.TabIndex = 0;
            this.label9.Text = "03功能码（读若干寄存器）";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBox4);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.textBox3);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.txt_WriteRegValue);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.Label155);
            this.groupBox2.Controls.Add(this.txt_WriteRegAddr);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Location = new System.Drawing.Point(363, 304);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(530, 194);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(110, 116);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(414, 58);
            this.textBox4.TabIndex = 24;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(18, 140);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(77, 15);
            this.label18.TabIndex = 26;
            this.label18.Text = "接收(Hex)";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(110, 73);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(414, 28);
            this.textBox3.TabIndex = 24;
            this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(18, 76);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(77, 15);
            this.label17.TabIndex = 24;
            this.label17.Text = "发送(Hex)";
            // 
            // txt_WriteRegValue
            // 
            this.txt_WriteRegValue.Location = new System.Drawing.Point(316, 27);
            this.txt_WriteRegValue.Name = "txt_WriteRegValue";
            this.txt_WriteRegValue.Size = new System.Drawing.Size(103, 25);
            this.txt_WriteRegValue.TabIndex = 25;
            this.txt_WriteRegValue.TextChanged += new System.EventHandler(this.txt_WriteRegValue_TextChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(262, 30);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(37, 15);
            this.label16.TabIndex = 24;
            this.label16.Text = "数值";
            // 
            // Label155
            // 
            this.Label155.AutoSize = true;
            this.Label155.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Label155.Location = new System.Drawing.Point(6, 31);
            this.Label155.Name = "Label155";
            this.Label155.Size = new System.Drawing.Size(112, 15);
            this.Label155.TabIndex = 24;
            this.Label155.Text = "写入寄存器地址";
            // 
            // txt_WriteRegAddr
            // 
            this.txt_WriteRegAddr.Location = new System.Drawing.Point(131, 24);
            this.txt_WriteRegAddr.Name = "txt_WriteRegAddr";
            this.txt_WriteRegAddr.Size = new System.Drawing.Size(75, 25);
            this.txt_WriteRegAddr.TabIndex = 24;
            this.txt_WriteRegAddr.TextChanged += new System.EventHandler(this.txt_WriteRegAddr_TextChanged);
            // 
            // button1
            // 
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.Location = new System.Drawing.Point(454, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(61, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "写入";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(27, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(188, 15);
            this.label15.TabIndex = 0;
            this.label15.Text = "06功能码（写单个寄存器）";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(911, 510);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "111";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbDataBits;
        private System.Windows.Forms.ComboBox cbParity;
        private System.Windows.Forms.ComboBox cbStop;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnswitch;
        private System.Windows.Forms.ComboBox cbBaudRate;
        private System.Windows.Forms.Button btn_SearchSerialPort;
        private System.Windows.Forms.ComboBox cbSerialPort;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_SlaveNum;
        private System.Windows.Forms.TextBox txtSendComFrame;
        private System.Windows.Forms.TextBox txt_ReadRegNum;
        private System.Windows.Forms.TextBox txt_ReadRegAddr;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtReceive;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btn_03Cmd;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtReDataEX;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label Label155;
        private System.Windows.Forms.TextBox txt_WriteRegAddr;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txt_WriteRegValue;
        private System.Windows.Forms.Label label16;
    }
}

