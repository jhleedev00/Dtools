using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;

namespace MyDtool
{
    public partial class SerialSettingForm : Form
    {
        public int DataBits { get; private set; } = 8;
        public Parity Parity { get; private set; } = Parity.None;
        public StopBits StopBits { get; private set; } = StopBits.One;
        public SerialSettingForm(int dataBits, Parity parity, StopBits stopBits)
        {
            InitializeComponent();
            cbDataBit.SelectedIndex = dataBits - 5; // Assuming cbDataBit has items for 5, 6, 7, 8
            cbParity.SelectedIndex = (int)parity;
            cbStopBit.SelectedIndex = (int)stopBits - 1;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DataBits = int.Parse(cbDataBit.SelectedItem.ToString());
            Parity = (Parity)Enum.Parse(typeof(Parity), cbParity.SelectedItem.ToString(), true);
            StopBits = (StopBits)Enum.Parse(typeof(StopBits), cbStopBit.SelectedItem.ToString(), true);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
