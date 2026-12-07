using System.ComponentModel;
using System.IO.Ports;
using System.Net.Sockets;
namespace MyDtool
{
    public partial class Form1 : Form
    {

        private SerialPort _serialPort = new SerialPort();//_(언더바) 클래스 맨 위에있는 전역변수라는 뜻

        public Form1()
        {
            InitializeComponent();

            RefreshPortList();

            cbBaudRate.SelectedIndex = 0;
            ledSerialOn.BackColor = Color.Red;

            // 기본 시리얼 포트 설정
            _serialPort.DataBits = 8;
            _serialPort.Parity = Parity.None;
            _serialPort.StopBits = StopBits.One;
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
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            ledSerialOn.BackColor = Color.Red;
            btnSerialOpen.Text = "Open";
            cbPort.Enabled = true;
            cbBaudRate.Enabled = true;
            btnSerialSetting.Enabled = true;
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
                    _serialPort.Open();
                    ledSerialOn.BackColor = Color.Green;
                    btnSerialOpen.Text = "Close";
                    cbPort.Enabled = false;
                    cbBaudRate.Enabled = false;
                    btnSerialSetting.Enabled = false;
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
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            _serialPort.Dispose();
        }

        private void btnUDPConnect_Click(object sender, EventArgs e)
        {

        }
    }
}
