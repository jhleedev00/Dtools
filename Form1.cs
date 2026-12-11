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

        private SerialPort _serialPort = new SerialPort();// _(언더바)는 클래스 내부에서 사용하는 private 인스턴스 필드를 의미

        private UdpClient _udpTxClient;
        private UdpClient _udpRxClient;
        private readonly IPAddress _udpLocalAddress = IPAddress.Any;
        private IPAddress _udpTargetAddress = IPAddress.Parse("0.0.0.0");
        private int _txPort = 20000;
        private int _rxPort = 20000;

        private IPAddress _tcpAddress = IPAddress.Parse("124.0.0.1");
        private int _tcpPort = 20000;
        private TcpListener _tcpServer;
        private readonly object _tcpLock = new object();
        private readonly List<TcpClient> _tcpServerClients = new List<TcpClient>();
        private TcpClient _tcpClient;
        private volatile bool _isTcpListening;
        private volatile bool _isTcpConnected;
        private CancellationTokenSource _tcpConnectCts;

        private System.Windows.Forms.Timer _txLedTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer _rxLedTimer = new System.Windows.Forms.Timer();

        private System.Windows.Forms.Timer _autoSendTimer = new System.Windows.Forms.Timer();
        private readonly Encoding _commEncoding;


        public Form1()
        {
            InitializeComponent();

#if !NETFRAMEWORK
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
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

            _autoSendTimer.Interval = 1 * 1000;//sec
            _autoSendTimer.Tick += AutoSendTimer_Tick;
        }

        private void RefreshPortList()
        {
            // 목록 갱신 중 SelectedIndexChanged 재호출 방지
            cbPort.SelectedIndexChanged -= cbPort_SelectedIndexChanged;
            cbPort.Items.Clear();
            cbPort.Items.Add("Refresh");
            //windows에서 사용 가능한 시리얼 포트 이름을 가져와 콤보박스에 추가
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
            if (_udpTxClient != null)
            {
                _udpTxClient.Close();
                _udpTxClient = null;
            }
            if (_udpRxClient != null)
            {
                _udpRxClient.Close();
                _udpRxClient = null;
            }
            ledUdpOn.BackColor = btnUdpSet.Checked ? Color.Red : Color.Gray;
            btnUdpConnect.Text = "Connect";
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

        private void btnUdpSet_CheckedChanged(object sender, EventArgs e)
        {
            if (!btnUdpSet.Checked && (_udpTxClient != null || _udpRxClient != null))
            {
                CloseUdp();
            }

            gbUdpSet.Enabled = btnUdpSet.Checked;
            ledUdpOn.BackColor = btnUdpSet.Checked ? Color.Red : Color.Gray;
        }

        private void btnTcpSet_CheckedChanged(object sender, EventArgs e)
        {
            if (!btnTcpSet.Checked)
            {
                if (_isTcpListening)
                {
                    CloseTcpServer();
                }
                CloseCurrentTcpClient();

                if(_tcpConnectCts != null)
                {
                    _tcpConnectCts.Cancel();
                }
            }

            gbTcpSet.Enabled = btnTcpSet.Checked;
            ledTcpOn.BackColor = btnTcpSet.Checked ? Color.Red : Color.Gray;
        }

        private void CloseTcpServer()
        {
            _isTcpListening = false;
            if (_tcpServer != null)
            {
                _tcpServer.Stop();
                _tcpServer = null;
            }

            List<TcpClient> clientsToClose;
            lock (_tcpLock)
            {
                clientsToClose = new List<TcpClient>(_tcpServerClients);
                _tcpServerClients.Clear();
            }

            foreach (TcpClient client in clientsToClose)
            {
                try
                {
                    client.Close();
                }
                catch
                {
                }
            }

            ledTcpOn.BackColor = btnTcpSet.Checked ? Color.Red : Color.Gray;
            SetTxRxLabelColor(false);
            btnTcpListen.Text = "Listen";
            tbTcpPort.Enabled = true;
        }

        private void CloseCurrentTcpClient()
        {
            TcpClient clientToClose;
            lock (_tcpLock)
            {
                clientToClose = _tcpClient;
            }
            CloseTcpClient(clientToClose);
        }

        private void CloseTcpClient(TcpClient client)
        {
            if (client == null) return;

            bool removed;
            lock (_tcpLock)
            {
                if (client == _tcpClient)
                {
                    _isTcpConnected = false;
                    _tcpClient = null;
                    removed = true;
                }
                else
                {
                    removed = _tcpServerClients.Remove(client);
                }
            }

            if (!removed) return;

            try
            {
                client.Close();
            }
            catch
            {
            }

            UpdateTcpConnectionUi();
        }

        private void UpdateTcpConnectionUi()
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(UpdateTcpConnectionUi));
                return;
            }

            bool isTcpConnected;
            bool hasClient;
            lock (_tcpLock)
            {
                isTcpConnected = _isTcpConnected;
                hasClient = _tcpServerClients.Count > 0;
            }

            if (isTcpConnected)
            {
                ledTcpOn.BackColor = Color.Green;
                SetTxRxLabelColor(true);
                btnTcpConnect.Text = "Close";
                cbTcpIp.Enabled = false;
                tbTcpPort.Enabled = false;
                return;
            }

            btnTcpConnect.Text = "Connect";
            cbTcpIp.Enabled = true;

            if (!_isTcpListening)
            {
                ledTcpOn.BackColor = btnTcpSet.Checked ? Color.Red : Color.Gray;
                SetTxRxLabelColor(false);
                tbTcpPort.Enabled = true;
                return;
            }

            ledTcpOn.BackColor = hasClient ? Color.Green : Color.Yellow;
            SetTxRxLabelColor(hasClient);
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
            //초기 세팅값으로 객체 생성
            SerialSettingForm serialSettingForm = new SerialSettingForm(_serialPort.DataBits, _serialPort.Parity, _serialPort.StopBits);
            // 세팅 서브폼 호출 서브폼 세팅값 메인으로 전달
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
            if(_tcpConnectCts != null)
            {
                _tcpConnectCts.Cancel();
            }
            _txLedTimer.Stop();
            _txLedTimer.Dispose();
            _rxLedTimer.Stop();
            _rxLedTimer.Dispose();
            _autoSendTimer.Stop();
            _autoSendTimer.Dispose();

            CloseSerialPort();
            _serialPort.Dispose();
            CloseUdp();
            CloseTcpServer();
            CloseCurrentTcpClient();
        }

        private void btnUdpConnect_Click(object sender, EventArgs e)
        {
            if (_udpTxClient != null || _udpRxClient != null)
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

            int txPort = _txPort;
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
                _txPort = txPort;
                _rxPort = rxPort;

                if (!targetAddress.Equals(IPAddress.Any))
                {
                    _udpTxClient = new UdpClient();
                    _udpTxClient.Connect(_udpTargetAddress, _txPort);
                }

                _udpRxClient = new UdpClient(new IPEndPoint(_udpLocalAddress, _rxPort));
                StartUdpReceive();

                ledUdpOn.BackColor = Color.Green;
                btnUdpConnect.Text = "Close";
                cbUdpIp.Enabled = false;
                //tbUdpTxPort.Enabled = false;
                //tbUdpRxPort.Enabled = false;
                lblTx.ForeColor = _udpTxClient != null ? Color.Red : SystemColors.ControlText;
                lblRx.ForeColor = _udpRxClient != null ? Color.Blue : SystemColors.ControlText;
            }
            catch (Exception ex)
            {
                CloseUdp();
                MessageBox.Show("UDP 연결 오류: " + ex.Message);
            }
        }

        private void StartUdpReceive()
        {
            if (_udpRxClient == null) return;

            _udpRxClient.BeginReceive(OnUdpReceived, _udpRxClient);
        }

        private void OnUdpReceived(IAsyncResult ar)
        {
            UdpClient cli = ar.AsyncState as UdpClient;
            if (cli == null) return;

            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = cli.EndReceive(ar, ref remoteEP);
                if (_udpRxClient != cli) return;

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
            if (!chkPause.Checked) // Pause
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
            if (!chkPause.Checked) // Pause
            {
                AppendLog(log, Color.Red);
            }

            // TODO: Save Log 체크 시 파일 저장
        }

        private string BuildLogMessage(string tag, byte[] data, int length)
        {
            StringBuilder sb = new StringBuilder();

            if (chkTimeTag.Checked) // Time Tag
            {
                sb.Append('[').Append(DateTime.Now.ToString("HH:mm:ss.fff")).Append("] ");
            }

            if (chkTxRxTag.Checked) // TX/RX Tag
            {
                sb.Append('[').Append(tag).Append("] ");
            }

            string body = chkLogAscii.Checked // Ascii
                ? _commEncoding.GetString(data, 0, length).Replace("\0", "")
                : BitConverter.ToString(data, 0, length).Replace("-", " ");

            sb.Append(body).AppendLine();
            return sb.ToString();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendData();
        }

        private void SendData()
        {
            bool isSerialConnected = _serialPort != null && _serialPort.IsOpen;
            bool isUdpConnected = _udpTxClient != null;
            List<TcpClient> tcpClientsSnapshot;
            TcpClient tcpClientSnapshot = null;
            lock (_tcpLock)
            {
                tcpClientsSnapshot = new List<TcpClient>(_tcpServerClients);
                if (_isTcpConnected && _tcpClient != null && _tcpClient.Connected)
                {
                    tcpClientSnapshot = _tcpClient;
                }
            }
            bool isTcpConnected = tcpClientsSnapshot.Count > 0 || tcpClientSnapshot != null;

            if (!isSerialConnected && !isUdpConnected && !isTcpConnected)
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
                if (chkSendAscii.Checked)
                {
                    if (chkAppendCrLf.Checked)
                    {
                        text += "\r\n";
                    }
                    text += "\0";
                    sendByte = _commEncoding.GetBytes(text);
                }
                //hex 출력 선택시 공백 제거 후 2자리씩 잘라서 byte배열로 변환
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
                    if (_serialPort != null && _serialPort.IsOpen)
                    {
                        _serialPort.Write(sendByte, 0, sendByte.Length);
                    }
                    if (_udpTxClient != null)
                    {
                        _udpTxClient.Send(sendByte, sendByte.Length);
                    }
                    if (isTcpConnected)
                    {
                        foreach (TcpClient client in tcpClientsSnapshot)
                        {
                            try
                            {
                                if (client.Connected)
                                {
                                    client.GetStream().Write(sendByte, 0, sendByte.Length);
                                }
                            }
                            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException)
                            {
                                CloseTcpClient(client);
                            }
                        }

                        if (tcpClientSnapshot != null)
                        {
                            try
                            {
                                tcpClientSnapshot.GetStream().Write(sendByte, 0, sendByte.Length);
                            }
                            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException)
                            {
                                CloseTcpClient(tcpClientSnapshot);
                            }
                        }
                    }
                    ProcessSentData(sendByte, sendByte.Length);
                }

                if (chkAutoSend.Checked && rbAutoEvery.Checked && !_autoSendTimer.Enabled && nEvery.Value > 0)
                {
                    _autoSendTimer.Interval = (int)nEvery.Value * 1000;
                    _autoSendTimer.Start();
                }
            }
            catch (Exception ex)
            {
                _autoSendTimer.Stop();
                MessageBox.Show("송신 오류: " + ex.Message);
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
            SendData();
        }

        private void SetTxRxLabelColor(bool active)
        {
            lblTx.ForeColor = active ? Color.Red : SystemColors.ControlText;
            lblRx.ForeColor = active ? Color.Blue : SystemColors.ControlText;
        }

        private void AppendLog(string log, Color color)
        {
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(log);
            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }
        private void chkSendAscii_CheckedChanged(object sender, EventArgs e)
        {
            chkAppendCrLf.Enabled = chkSendAscii.Checked;
        }
        private void chkAutoSend_CheckedChanged(object sender, EventArgs e)
        {
            bool autoSend = chkAutoSend.Checked;
            rbAutoReceived.Enabled = autoSend;
            rbAutoEvery.Enabled = autoSend;
            nEvery.Enabled = autoSend && rbAutoEvery.Checked;

            if (!(autoSend && rbAutoEvery.Checked))
            {
                _autoSendTimer.Stop();
            }
        }

        private void btnTcpListen_Click(object sender, EventArgs e)
        {
            if (_isTcpListening)
            {
                CloseTcpServer();
                return;
            }

            CloseCurrentTcpClient();

            int port;
            if (!int.TryParse(tbTcpPort.Text, out port) || port < 1 || port > 65535)
            {
                MessageBox.Show("TCP 포트는 1~65535 사이의 숫자여야 합니다.");
                return;
            }

            try
            {
                IPAddress localAddr = IPAddress.Any; // 모든 클라이언트에서 수신
                TcpListener server = new TcpListener(localAddr, port);
                server.Start();

                _tcpServer = server;
                _isTcpListening = true;
                ledTcpOn.BackColor = Color.Yellow;
                btnTcpListen.Text = "Listen Stop";
                tbTcpPort.Enabled = false;

                StartTcpAccept(server);
            }
            catch (Exception ex)
            {
                CloseTcpServer();
                MessageBox.Show("TCP Listen 오류: " + ex.Message);
            }
        }

        private void StartTcpAccept(TcpListener server)
        {
            if (!_isTcpListening || _tcpServer != server) return;

            server.BeginAcceptTcpClient(OnTcpAccepted, server);
        }

        private void OnTcpAccepted(IAsyncResult ar)
        {
            TcpListener server = ar.AsyncState as TcpListener;
            if (server == null || !_isTcpListening || _tcpServer != server) return;

            try
            {
                TcpClient client = server.EndAcceptTcpClient(ar);
                if (!_isTcpListening || _tcpServer != server)
                {
                    client.Close();
                    return;
                }

                lock (_tcpLock)
                {
                    _tcpServerClients.Add(client);
                }

                UpdateTcpConnectionUi();
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[4096];
                StartTcpRead(server, client, stream, buffer);

                StartTcpAccept(server);
            }
            catch (ObjectDisposedException)
            {
                // CloseTcpServer()로 리스너를 중지했을 때 정상 종료
            }
            catch (SocketException)
            {
                // 소켓 종료/오류 시 수신 대기 종료
            }
            catch (InvalidOperationException)
            {
                // 리스너가 중지된 상태일 때 무시
            }
        }

        private void StartTcpRead(TcpListener server, TcpClient client, NetworkStream stream, byte[] buffer)
        {
            stream.BeginRead(buffer, 0, buffer.Length, ar =>
            {
                try
                {
                    int read = stream.EndRead(ar);
                    bool isActive;
                    if (server != null)
                    {
                        isActive = _isTcpListening && _tcpServer == server;
                    }
                    else
                    {
                        lock (_tcpLock)
                        {
                            isActive = _isTcpConnected && _tcpClient == client;
                        }
                    }

                    if (read <= 0 || !isActive)
                    {
                        CloseTcpClient(client);
                        return;
                    }

                    byte[] data = new byte[read];
                    Buffer.BlockCopy(buffer, 0, data, 0, read);
                    ProcessReceivedData(data, read);

                    StartTcpRead(server, client, stream, buffer);
                }
                catch (ObjectDisposedException)
                {
                    CloseTcpClient(client);
                }
                catch (IOException)
                {
                    CloseTcpClient(client);
                }
                catch (SocketException)
                {
                    CloseTcpClient(client);
                }
            }, null);
        }

        private async void btnTcpConnect_Click(object sender, EventArgs e)
        {
            if (_isTcpConnected)
            {
                CloseCurrentTcpClient();
                return;
            }

            if (_isTcpListening)
            {
                CloseTcpServer();
            }

            if (!IPAddress.TryParse(cbTcpIp.Text, out IPAddress serverAddress) || serverAddress.Equals(IPAddress.Any))
            {
                MessageBox.Show("유효한 서버 IP 주소를 입력하세요.");
                return;
            }

            if (!int.TryParse(tbTcpPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("TCP 포트는 1~65535 사이의 숫자여야 합니다.");
                return;
            }
            if (_tcpConnectCts != null)
            {
                _tcpConnectCts.Cancel();
                _tcpConnectCts.Dispose();
            }
            _tcpConnectCts = new CancellationTokenSource();

            TcpClient client = new TcpClient();
            try
            {
                btnTcpConnect.Enabled = false;
                await client.ConnectAsync(serverAddress, port, _tcpConnectCts.Token);

                lock (_tcpLock)
                {
                    _tcpClient = client;
                    _isTcpConnected = true;
                }
                UpdateTcpConnectionUi();

                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[4096];
                StartTcpRead(null, client, stream, buffer);
            }
            catch (Exception ex)
            {
                client.Close();
                lock (_tcpLock)
                {
                    if (_tcpClient == client)
                    {
                        _tcpClient = null;
                        _isTcpConnected = false;
                    }
                }
                UpdateTcpConnectionUi();
                MessageBox.Show("TCP Client 연결 오류: " + ex.Message);
            }
            finally
            {
                btnTcpConnect.Enabled = true;
            }
        }

        private void btnSendTextBoxClear_Click(object sender, EventArgs e)
        {
            tbSend.Clear();
        }

        private void btnLogClear_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
        }
    }
}
