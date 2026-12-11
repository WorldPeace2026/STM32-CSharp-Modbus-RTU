using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Math_user;

namespace MODBUS_RTU
{
    public partial class Form1 : Form
    {
        byte[]ReBuffer = new byte[520];
        int RebufferIndex = 0;//接收缓冲区指针
            int RebufferIndex_Backup = 0;//接收缓冲区指针备份
        byte Re_TimeOut =0;
        //__________________________
        byte[] SendBuffer = new byte[256];
        int SendBufferLen = 0;
        //____________________________
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            byte CH=0,CL=0;
            int Val = 0;
            if (RebufferIndex > 0)
            {
                if(RebufferIndex != RebufferIndex_Backup)
                {
                    //接收缓冲区有了新数据
                    Re_TimeOut = 0;
                    RebufferIndex_Backup= RebufferIndex;
                }
                else
                {
                    Re_TimeOut++;
                    if(Re_TimeOut >= 4)
                    {
                        //超时4ms未收到新数据
                        // 计算CRC，注意：这里传入的是从0到ReBufferIndex-2的数据（排除最后两个字节的CRC）
                        // 注意：我们只计算从0到ReBufferIndex-2的CRC，然后和最后两个字节比较
                        Func_user.ModBusCrc(ReBuffer,RebufferIndex - 2,ref CH,ref CL);
                        //进行数据处理
                        if (CH == ReBuffer[RebufferIndex - 2]&&CL == ReBuffer[RebufferIndex - 1])
                        {
                            // 按 Modbus 功能码分发解析应答载荷
                            switch (ReBuffer[1])//根据功能码分别执行相应的任务
                            {
                                case 03:// 0x03 功能码：解析读保持寄存器返回帧
                                    StringBuilder str = new StringBuilder("");
                                    for (int i = 0; i < RebufferIndex; i++)
                                    {
                                        str.Append(string.Format("{0:X2}", ReBuffer[i]).ToUpper() + "");

                                    }
                                    txtReDataEX.Text = str.ToString();//显示Hex数据帧

                                    int RegNum = ReBuffer[2];
                                    //数据字节数
                                    str.Clear();
                                    for (int i = 0; i < RegNum; i +=2)
                                    {
                                        Val = ReBuffer[3 + i] * 256 + ReBuffer[4 + i];
                                        str.Append(string.Format("Reg{0:d}值={1:d}:", i / 2, Val));
                                    }
                                    
                                    
                            txtReDataEX.Text = str.ToString();
                            break;
                                case 06:
                                    // 0x06 功能码：解析写单个保持寄存器回显帧
                                    Process06FunctionCode();
                                    break;
                            }

                    
                           
                        }
                        RebufferIndex = 0;//处理完后，接收指针从零开始
                        RebufferIndex_Backup = 0;
                    }

                }
            }
        }
        // 新增：06功能码响应处理方法
        private void Process06FunctionCode()
        {
            StringBuilder str = new StringBuilder();

            try
            {
                // 显示接收到的完整Hex帧
                for (int i = 0; i < RebufferIndex; i++)
                {
                    str.Append(string.Format("{0:X2} ", ReBuffer[i]));
                }
                txtReceive.Text = str.ToString();

                // 解析响应数据
                if (RebufferIndex >= 8)  // 06功能码响应应该是8字节
                {
                    // 响应格式：从站地址(1) + 功能码(1) + 寄存器地址(2) + 寄存器值(2) + CRC(2)
                    UInt16 respAddr = (UInt16)(ReBuffer[2] * 256 + ReBuffer[3]);
                    UInt16 respValue = (UInt16)(ReBuffer[4] * 256 + ReBuffer[5]);

                    // 显示解析结果
                    str.Clear();
                    str.AppendLine($"06功能码响应：");
                    str.AppendLine($"寄存器地址: {respAddr}");
                    str.AppendLine($"写入数值: {respValue}");
                    str.AppendLine($"写入成功！");

                    txtReDataEX.Text = str.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("解析06功能码响应错误: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 5; i <= 8; i++)
            {
                cbDataBits.Items.Add(i.ToString());
            }
            cbDataBits.SelectedIndex = 3; // 默认选择8
            string[] bandrate = { "1200", "2400", "4800", "9600", "19200" };
            string[] str = SerialPort.GetPortNames();
            if (str.Length != 0)
            {
                foreach (string s in str)
                {
                    cbSerialPort.Items.Add(s);
                }
                cbSerialPort.SelectedIndex = 0;
            }
            //添加奇偶校验的选项
            foreach (int myCode in Enum.GetValues(typeof(System.IO.Ports.Parity)))
            {
                string strName = Enum.GetName(typeof(System.IO.Ports.Parity), myCode);
                string strValue = myCode.ToString();//获取值>0
                cbParity.Items.Add(strName);
            }
            //添加停止位选项
            foreach(int myCode in Enum.GetValues(typeof(System.IO.Ports.StopBits)))
                {
                string strName = Enum.GetName(typeof(System.IO.Ports.StopBits), myCode);
                cbStop.Items.Add(strName);


            }
            //添加波特率
            foreach (string s in bandrate)
            {
                cbBaudRate.Items.Add(s);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {


        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cbBaudRate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbBaudRate_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbBaudRate.SelectedIndex = 3;
           
        }

        private void cbParity_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbParity.SelectedIndex = 0;
        }

        private void cbStop_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbStop.SelectedIndex = 1;
        }

        private void cbDataBits_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void cbSerialPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_SearchSerialPort_Click(object sender, EventArgs e)
        {
            int i;
            string[] ports = System.IO.Ports.SerialPort.GetPortNames();
            cbSerialPort.Items.Clear();
            for(i = 0; i < ports.Length; i++)
            {
                cbSerialPort.Items.Add(ports[i]);
            }//动态新增串口
            cbSerialPort.SelectedIndex = cbSerialPort.Items.Count - 1;
        }

        private void btnswitch_Click(object sender, EventArgs e)
        {
            // 在btnswitch_Click中添加
            if (cbDataBits.SelectedItem == null)
            {
                MessageBox.Show("请选择数据位(5-8)");
                return;
            }
            int dataBits = Convert.ToInt32(cbDataBits.SelectedItem);
            if (dataBits < 5 || dataBits > 8)
            {
                MessageBox.Show("数据位必须是5、6、7或8");
                return;
            }
            if (btnswitch.Text == "打开串口")
            {
                if (serialPort1.IsOpen == false)
                {
                    try//设置波特率等参数
                    {
                        serialPort1.BaudRate = Convert.ToInt32(cbBaudRate.SelectedItem);
                        //设置sp1的端口号
                        serialPort1.PortName = cbSerialPort.SelectedItem.ToString();
                        serialPort1.DataBits = Convert.ToInt32(cbDataBits.SelectedItem);
                        //设置奇偶校验位
                        switch (cbParity.SelectedIndex.ToString().ToUpper())
                        {
                            case "NONE":
                                serialPort1.Parity = Parity.None;
                                break;
                            case "ODD":
                                serialPort1.Parity = Parity.Odd;
                                break;
                            case "EVEN":
                                serialPort1.Parity = Parity.Even;
                                break;
                            case "MARK":
                                serialPort1.Parity = Parity.Mark;
                                break;
                            case "SPACE":
                                serialPort1.Parity = Parity.Space;
                                break;
                            default:
                                serialPort1.Parity = Parity.None; // 默认无校验
                                break;
                        }
                        //设置停止位
                        switch (cbStop.SelectedIndex.ToString().ToUpper())
                        {
                            case "1":
                                serialPort1.StopBits = StopBits.One;
                                break;
                            case "1.5":
                                serialPort1.StopBits = StopBits.OnePointFive;
                                break;
                            case "2":
                                serialPort1.StopBits = StopBits.Two;
                                break;
                            default:
                                serialPort1.StopBits = StopBits.One; // 默认1位停止位
                                break;
                        }
                        serialPort1.Handshake = Handshake.None;
                        serialPort1.ReceivedBytesThreshold = 1;
                        serialPort1.Open();
                        Application.DoEvents();

                    }
                    catch (Exception ex) {
                        MessageBox.Show(ex.Message.ToString());
                    }
                }
                else
                {
                    btnswitch.Text = "关闭串口";
                    timer1.Enabled = true;//第一步
                    }
                }
            else//关闭串口的
            {
                if (serialPort1.IsOpen == true)
                {
                    serialPort1.Close();
                    Application.DoEvents();
                }
                else //关闭串口的，然后连接还失败的
                {
                    btnswitch.Text = "打开串口";
                    timer1.Enabled = false;
                }
            }
            }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            byte[] ReceiveData = new byte[sp.BytesToRead];
            sp.Read(ReceiveData, 0, sp.BytesToRead);
            foreach (byte Val in ReceiveData) {
                if (RebufferIndex < ReBuffer.Length)
                {
                    ReBuffer[RebufferIndex++] = Val;
                }   
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void btn_03Cmd_Click(object sender, EventArgs e)
        {
            UInt16 RegAddr = 0, RegNum = 0, i = 0;
            byte CH = 0, CL = 0;
            if(serialPort1.IsOpen == false) {
            }
            StringBuilder str =     new StringBuilder();
            try
            {
                SendBuffer[0] = Convert.ToByte(txt_SlaveNum.Text.Trim());
                SendBuffer[1] = 0x03;
                RegAddr = Convert.ToUInt16(txt_ReadRegAddr.Text.Trim());
                SendBuffer[2] = Convert.ToByte(RegAddr / 256);
                SendBuffer[3] = Convert.ToByte(RegAddr % 256);
                //____________________________________
                RegNum = Convert.ToUInt16(this.txt_ReadRegNum.Text.Trim());
                SendBuffer[4] = Convert.ToByte(RegNum / 256);
                SendBuffer[5] = Convert.ToByte(RegNum % 256);
                //____________________________________-
                SendBufferLen = 8;
                Func_user.ModBusCrc(SendBuffer, SendBufferLen - 2, ref CH, ref CL);
                SendBuffer[6] = CH;
                SendBuffer[7] = CL;
                //_______________________
                for( i =0; i<SendBufferLen;i++)
                {
                    str.Append(string.Format("{0:X2}", SendBuffer[i]).ToUpper() + "");
                }
                txtSendComFrame.Text = str.ToString();
                //_______________________________
                serialPort1.Write(SendBuffer, 0, SendBufferLen);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void txt_SlaveNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
                UInt16 RegAddr = 0, RegValue = 0;
                byte CH = 0, CL = 0;

                if (serialPort1.IsOpen == false)
                {
                    MessageBox.Show("请先打开串口！");
                    return;
                }

                StringBuilder str = new StringBuilder();

                try
                {
                    // 1. 从站地址
                    SendBuffer[0] = Convert.ToByte(txt_SlaveNum.Text.Trim());
                    // 2. 功能码：06
                    SendBuffer[1] = 0x06;

                    // 3. 寄存器地址（2字节）
                    RegAddr = Convert.ToUInt16(txt_WriteRegAddr.Text.Trim());
                    SendBuffer[2] = Convert.ToByte(RegAddr / 256);     // 地址高字节
                    SendBuffer[3] = Convert.ToByte(RegAddr % 256);     // 地址低字节

                    // 4. 要写入的数值（2字节）
                    RegValue = Convert.ToUInt16(txt_WriteRegValue.Text.Trim());
                    SendBuffer[4] = Convert.ToByte(RegValue / 256);    // 数值高字节
                    SendBuffer[5] = Convert.ToByte(RegValue % 256);    // 数值低字节

                    // 5. 计算CRC校验（前6个字节）
                    SendBufferLen = 8;
                    Func_user.ModBusCrc(SendBuffer, SendBufferLen - 2, ref CH, ref CL);
                    SendBuffer[6] = CL;  // CRC低字节在前
                    SendBuffer[7] = CH;  // CRC高字节在后

                    // 6. 显示发送的Hex数据
                    str.Clear();
                    for (int i = 0; i < SendBufferLen; i++)
                    {
                        str.Append(string.Format("{0:X2} ", SendBuffer[i]));
                    }
                    txtSendComFrame.Text = str.ToString();

                    // 7. 通过串口发送
                    serialPort1.Write(SendBuffer, 0, SendBufferLen);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("写入数据错误: " + ex.Message);
                
            }
        }

        private void txt_WriteRegValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_WriteRegAddr_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSendComFrame_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }


