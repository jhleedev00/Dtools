using System.ComponentModel;
using System.IO.Ports;
namespace MyDtool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cbPort.Items.Clear();
            cbPort.Items.Add("Refresh");
            cbPort.Items.AddRange(SerialPort.GetPortNames());//append됨

            cbPort.SelectedIndex = 0;
            cbBaudRate.SelectedIndex = 0;
            ledSerialOn.BackColor = Color.Red;
        }

        private void btnSerialSet_CheckedChanged(object sender, EventArgs e)
        {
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
    }
}
