using Microsoft.VisualBasic.Logging;
using System.ComponentModel;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
namespace MyDtool
{
    public partial class Form1 : Form
    {

        private SerialPort _serialPort = new SerialPort();//_(언더바) 클래스 맨 위에있는 전역변수라는 뜻

        private UdpClient _udpTxCli;
        private UdpClient _udpRxCli;
        readonly IPAddress _udpLocalAddress = IPAddress.Any;
        private IPAddress _udpTargetAddress = IPAddress.Parse("0.0.0.0");
        private int _txport = 20000;
        private int _rxport = 20000;

        private IPAddress _tcpAddress = IPAddress.Parse("124.0.0.1");
        private int _tcpPort = 20000;

        private System.Windows.Forms.Timer _txLedTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer _rxLedTimer = new System.Windows.Forms.Timer();

        private System.Windows.Forms.Timer _autoSendTimer = new System.Windows.Forms.Timer();
        private readonly Encoding _commEncoding;


        public Form1()
        {
            InitializeComponent();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            _commEncoding = Encoding.GetEncoding(949);

            RefreshPortList();

            cbBaudRate.SelectedIndex = 0;
            ledSerialOn.BackColor = Color.Red;

            // 기본 시리얼 포트 설정
            _serialPort.DataBits = 8;
            _serialPort.Parity = Parity.None;
            _serialPort.StopBits = StopBits.One;

            _txLedTimer.Interval = 10;
            _txLedTimer.Tick += TxLedTimer_Tick;

            _rxLedTimer.Interval = 200;
            _rxLedTimer.Tick += RxLedTimer_Tick;

            _autoSendTimer.Interval = 1*1000;//sec
            _autoSendTimer.Tick += AutoSendTimer_Tick;
        }

        private void RefreshPortList()
        {
            // 목록 갱신 중 SelectedIndexChanged 재호출 방지
            cbPort.SelectedIndexChanged -= cbPort_SelectedIndexChanged;
            cbPort.Items.Clear();
            cbPort.Items.Add("Refresh");
            cbPort.Items.AddRange(SerialPort.GetPortNames());
            cbPort.SelectedIndex = cbPort.Items.Count > 1 ? 1 : 0;
            cbPort.SelectedIndexChanged += cbPort_SelectedIndexChanged;
        }

        private void CloseSerialPort()
        {
            _serialPort.DataReceived -= SerialPort_DataReceived;
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            ledSerialOn.BackColor = Color.Red;
            btnSerialOpen.Text = "Open";
            cbPort.Enabled = true;
            cbBaudRate.Enabled = true;
            btnSerialSetting.Enabled = true;
            SetTxRxLabelColor(false);
        }

        private void CloseUdp()
        {
            if (_udpTxCli != null)
            {
                _udpTxCli.Close();
                _udpTxCli = null;
            }
            if (_udpRxCli != null)
            {
                _udpRxCli.Close();
                _udpRxCli = null;
            }
            ledUdpOn.BackColor = btnUDPSet.Checked ? Color.Red : Color.Gray;
            btnUDPConnect.Text = "Connect";
            cbUdpIp.Enabled = true;
            tbUdpTxPort.Enabled = true;
            tbUdpRxPort.Enabled = true;
            SetTxRxLabelColor(false);
        }

        private void cbPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPort.SelectedItem != null && cbPort.SelectedItem.ToString() == "Refresh")
            {
                RefreshPortList();
            }
        }

        private void btnSerialSet_CheckedChanged(object sender, EventArgs e)
        {
            if (!btnSerialSet.Checked && _serialPort.IsOpen)
            {
                CloseSerialPort();
            }

            gbSerialSet.Enabled = btnSerialSet.Checked;
            ledSerialOn.BackColor = btnSerialSet.Checked ? Color.Red : Color.Gray;

        }

        private void btnUDPSet_CheckedChanged(object sender, EventArgs e)
        {
            if (!btnUDPSet.Checked && (_udpTxCli != null || _udpRxCli != null))
            {
                CloseUdp();
            }

            gbUDPSet.Enabled = btnUDPSet.Checked;
            ledUdpOn.BackColor = btnUDPSet.Checked ? Color.Red : Color.Gray;
        }

        private void btnTCPSet_CheckedChanged(object sender, EventArgs e)
        {
            gbTCPSet.Enabled = btnTCPSet.Checked;
            ledTcpOn.BackColor = btnTCPSet.Checked ? Color.Red : Color.Gray;

        }

        private void btnSerialOpen_Click(object sender, EventArgs e)
        {
            if (!_serialPort.IsOpen)
            {
                if (cbPort.SelectedItem == null || cbPort.SelectedItem.ToString() == "Refresh")
                {
                    MessageBox.Show("사용 가능한 COM 포트를 선택하세요.");
                    return;
                }

                if (cbBaudRate.SelectedItem != null)
                {
                    string portName = cbPort.SelectedItem.ToString();
                    string baudRateStr = cbBaudRate.SelectedItem.ToString();

                    if (portName != null && baudRateStr != null)
                    {
                        _serialPort.PortName = portName;
                        _serialPort.BaudRate = int.Parse(baudRateStr);
                    }
                }
                try
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.DataReceived += SerialPort_DataReceived;
                    _serialPort.Open();
                    ledSerialOn.BackColor = Color.Green;
                    btnSerialOpen.Text = "Close";
                    cbPort.Enabled = false;
                    cbBaudRate.Enabled = false;
                    btnSerialSetting.Enabled = false;
                    SetTxRxLabelColor(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening serial port: {ex.Message}");
                }
            }
            else
            {
                CloseSerialPort();
            }
        }

        private void btnSerialSetting_Click(object sender, EventArgs e)
        {
            SerialSettingForm serialSettingForm = new SerialSettingForm(_serialPort.DataBits, _serialPort.Parity, _serialPort.StopBits);

            if (serialSettingForm.ShowDialog() == DialogResult.OK)
            {
                //OK를 눌렀다면 서브폼의 설정값을 _serialPort에 반영
                _serialPort.DataBits = serialSettingForm.DataBits;
                _serialPort.Parity = serialSettingForm.Parity;
                _serialPort.StopBits = serialSettingForm.StopBits;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _txLedTimer.Stop();
            _txLedTimer.Dispose();
            _rxLedTimer.Stop();
            _rxLedTimer.Dispose();
            _autoSendTimer.Stop();
            _autoSendTimer.Dispose();

            CloseSerialPort();
            _serialPort.Dispose();
            CloseUdp();
        }

        private void btnUDPConnect_Click(object sender, EventArgs e)
        {
            if (_udpTxCli != null || _udpRxCli != null)
            {
                CloseUdp();
                return;
            }

            IPAddress targetAddress;
            if (!IPAddress.TryParse(cbUdpIp.Text, out targetAddress))
            {
                MessageBox.Show("유효한 대상 IP 주소를 입력하세요.");
                return;
            }

            int txPort = _txport;
            if (!targetAddress.Equals(IPAddress.Any))
            {
                if (!int.TryParse(tbUdpTxPort.Text, out txPort) || txPort < 1 || txPort > 65535)
                {
                    MessageBox.Show("유효한 TX 포트를 입력하세요. (1~65535)");
                    return;
                }
            }

            int rxPort;
            if (!int.TryParse(tbUdpRxPort.Text, out rxPort) || rxPort < 1 || rxPort > 65535)
            {
                MessageBox.Show("유효한 RX 포트를 입력하세요. (1~65535)");
                return;
            }

            try
            {
                _udpTargetAddress = targetAddress;
                _txport = txPort;
                _rxport = rxPort;

                if (!targetAddress.Equals(IPAddress.Any))
                {
                    _udpTxCli = new UdpClient();
                    _udpTxCli.Connect(_udpTargetAddress, _txport);
                }

                _udpRxCli = new UdpClient(new IPEndPoint(_udpLocalAddress, _rxport));
                StartUdpReceive();

                ledUdpOn.BackColor = Color.Green;
                btnUDPConnect.Text = "Close";
                cbUdpIp.Enabled = false;
                //tbUdpTxPort.Enabled = false;
                //tbUdpRxPort.Enabled = false;
                lblTx.ForeColor = _udpTxCli != null ? Color.Red : SystemColors.ControlText;
                lblRx.ForeColor = _udpRxCli != null ? Color.Blue : SystemColors.ControlText;
            }
            catch (Exception ex)
            {
                CloseUdp();
                MessageBox.Show("UDP 연결 오류: " + ex.Message);
            }
        }

        private void StartUdpReceive()
        {
            if (_udpRxCli == null) return;

            _udpRxCli.BeginReceive(OnUdpReceived, _udpRxCli);
        }

        private void OnUdpReceived(IAsyncResult ar)
        {
            UdpClient cli = ar.AsyncState as UdpClient;
            if (cli == null) return;

            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = cli.EndReceive(ar, ref remoteEP);
                if (_udpRxCli != cli) return;

                ProcessReceivedData(data, data.Length);

                cli.BeginReceive(OnUdpReceived, cli);
            }
            catch (ObjectDisposedException)
            {
                // CloseUdp()로 소켓을 닫았을 때 정상 종료
            }
            catch (SocketException)
            {
                // 소켓 종료/오류 시 수신 루프 종료
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!_serialPort.IsOpen) return;

            try
            {
                int count = _serialPort.BytesToRead;
                if (count <= 0) return;

                byte[] data = new byte[count];
                int read = _serialPort.Read(data, 0, count);
                if (read <= 0) return;

                ProcessReceivedData(data, read);
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
                // 포트 닫히는 시점과 겹칠 때 무시
            }
        }

        private void ProcessReceivedData(byte[] data, int length)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<byte[], int>(ProcessReceivedData), data, length);
                return;
            }

            TriggerRxLed();

            string log = BuildLogMessage("RX", data, length);
            if (!checkBox7.Checked) // Pause
            {
                AppendLog(log, Color.Blue);
            }

            // TODO: Save Log 체크 시 파일 저장
            // TODO: Auto Send (Received) 처리
        }

        private void ProcessSentData(byte[] data, int length)
        {
            TriggerTxLed();

            string log = BuildLogMessage("TX", data, length);
            if (!checkBox7.Checked) // Pause
            {
                AppendLog(log, Color.Red);
            }

            // TODO: Save Log 체크 시 파일 저장
        }

        private string BuildLogMessage(string tag, byte[] data, int length)
        {
            StringBuilder sb = new StringBuilder();

            if (checkBox9.Checked) // Time Tag
            {
                sb.Append('[').Append(DateTime.Now.ToString("HH:mm:ss.fff")).Append("] ");
            }

            if (checkBox10.Checked) // TX/RX Tag
            {
                sb.Append('[').Append(tag).Append("] ");
            }

            string body = checkBox8.Checked // Ascii
                ? _commEncoding.GetString(data, 0, length).Replace("\0", "")
                : BitConverter.ToString(data, 0, length).Replace("-", " ");

            sb.Append(body).AppendLine();
            return sb.ToString();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (_udpTxCli == null)// || 통신 연결확인)
            {
                _autoSendTimer.Stop();
                MessageBox.Show("통신 연결 확인");
                return;
            }
            try
            {
                string text = tbSend.Text;
                byte[] sendByte;
                //ascii선택 유뮤 확인
                if (cbAscii.Checked)
                {
                    if (chkAppendCrLf.Checked)
                    {
                        text += "\r\n";
                    }
                    text += "\0";
                    sendByte = _commEncoding.GetBytes(text);
                }
                else
                {
                    string hex = text.Replace(" ", "");
                    int byteCount = hex.Length / 2;

                    sendByte = new byte[byteCount];
                    for (int i = 0; i < byteCount; i++)
                    {
                        sendByte[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
                    }
                }
                //실제 send log부분 출력
                if (sendByte.Length > 0)
                {
                    _udpTxCli.Send(sendByte, sendByte.Length);
                    ProcessSentData(sendByte, sendByte.Length);
                }

                if (cbAutoSend.Checked && rbAutoEvery.Checked && !_autoSendTimer.Enabled && nEvery.Value > 0)
                {
                    _autoSendTimer.Interval = (int)nEvery.Value * 1000;
                    _autoSendTimer.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("UDP 송신 오류: " + ex.Message);
            }
        }

        private void TriggerTxLed()
        {
            ledTx.BackColor = Color.Green;
            _txLedTimer.Stop();
            _txLedTimer.Start();
        }

        private void TriggerRxLed()
        {
            ledRx.BackColor = Color.Green;
            _rxLedTimer.Stop();
            _rxLedTimer.Start();
        }

        private void TxLedTimer_Tick(object sender, EventArgs e)
        {
            _txLedTimer.Stop();
            ledTx.BackColor = Color.Gray;
        }

        private void RxLedTimer_Tick(object sender, EventArgs e)
        {
            _rxLedTimer.Stop();
            ledRx.BackColor = Color.Gray;
        }

        private void AutoSendTimer_Tick(object sender, EventArgs e)
        {
            btnSend_Click(sender, e);
        }

        private void SetTxRxLabelColor(bool active)
        {
            lblTx.ForeColor = active ? Color.Red : SystemColors.ControlText;
            lblRx.ForeColor = active ? Color.Blue : SystemColors.ControlText;
        }

        private void AppendLog(string log, Color color)
        {
            richTextBox1.SelectionStart = richTextBox1.TextLength;
            richTextBox1.SelectionLength = 0;
            richTextBox1.SelectionColor = color;
            richTextBox1.AppendText(log);
            richTextBox1.SelectionColor = richTextBox1.ForeColor;
            richTextBox1.ScrollToCaret();
        }
        private void cbAscii_CheckedChanged(object sender, EventArgs e)
        {
            chkAppendCrLf.Enabled = cbAscii.Checked;
        }
        private void AutoSend_CheckedChanged(object sender, EventArgs e)
        {
            bool autoSend = cbAutoSend.Checked;
            rbAutoReceived.Enabled = autoSend;
            rbAutoEvery.Enabled = autoSend;
            nEvery.Enabled = autoSend && rbAutoEvery.Checked;

            if (!(autoSend && rbAutoEvery.Checked))
            {
                _autoSendTimer.Stop();
            }
        }
    }
}
