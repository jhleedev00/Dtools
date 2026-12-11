namespace MyDtool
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
            components = new System.ComponentModel.Container();
            gbSerialSet = new GroupBox();
            ledSerialOn = new FlowLayoutPanel();
            btnSerialSetting = new Button();
            btnSerialOpen = new Button();
            cbBaudRate = new ComboBox();
            cbPort = new ComboBox();
            btnSerialSet = new RadioButton();
            gbUdpSet = new GroupBox();
            cbUdpIp = new CustomIpBox();
            ledUdpOn = new FlowLayoutPanel();
            btnUdpConnect = new Button();
            tbUdpRxPort = new TextBox();
            tbUdpTxPort = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnUdpSet = new RadioButton();
            gbTcpSet = new GroupBox();
            cbTcpIp = new CustomIpBox();
            btnTcpListen = new Button();
            ledTcpOn = new FlowLayoutPanel();
            btnTcpConnect = new Button();
            tbTcpPort = new TextBox();
            label3 = new Label();
            btnTcpSet = new RadioButton();
            groupBox4 = new GroupBox();
            chkAppendCrLf = new CheckBox();
            label4 = new Label();
            btnSend = new Button();
            btnSendTextBoxClear = new Button();
            tbSend = new TextBox();
            nEvery = new NumericUpDown();
            rbAutoEvery = new RadioButton();
            rbAutoReceived = new RadioButton();
            chkAutoSend = new CheckBox();
            chkSendAscii = new CheckBox();
            groupBox5 = new GroupBox();
            rtbLog = new RichTextBox();
            panel3 = new Panel();
            btnLogClear = new Button();
            checkBox11 = new CheckBox();
            chkTxRxTag = new CheckBox();
            chkTimeTag = new CheckBox();
            chkLogAscii = new CheckBox();
            chkPause = new CheckBox();
            panel2 = new Panel();
            ledRx = new FlowLayoutPanel();
            lblRx = new Label();
            ledTx = new FlowLayoutPanel();
            lblTx = new Label();
            panel1 = new Panel();
            label5 = new Label();
            numericUpDown5 = new NumericUpDown();
            numericUpDown4 = new NumericUpDown();
            checkBox6 = new CheckBox();
            numericUpDown3 = new NumericUpDown();
            checkBox5 = new CheckBox();
            numericUpDown2 = new NumericUpDown();
            checkBox4 = new CheckBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            openFileDialog1 = new OpenFileDialog();
            gbSerialSet.SuspendLayout();
            gbUdpSet.SuspendLayout();
            gbTcpSet.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nEvery).BeginInit();
            groupBox5.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // gbSerialSet
            // 
            gbSerialSet.Controls.Add(ledSerialOn);
            gbSerialSet.Controls.Add(btnSerialSetting);
            gbSerialSet.Controls.Add(btnSerialOpen);
            gbSerialSet.Controls.Add(cbBaudRate);
            gbSerialSet.Controls.Add(cbPort);
            gbSerialSet.Location = new Point(17, 16);
            gbSerialSet.Name = "gbSerialSet";
            gbSerialSet.Size = new Size(215, 94);
            gbSerialSet.TabIndex = 0;
            gbSerialSet.TabStop = false;
            // 
            // ledSerialOn
            // 
            ledSerialOn.BackColor = Color.Gray;
            ledSerialOn.BorderStyle = BorderStyle.FixedSingle;
            ledSerialOn.Location = new Point(118, 34);
            ledSerialOn.Name = "ledSerialOn";
            ledSerialOn.Size = new Size(18, 17);
            ledSerialOn.TabIndex = 7;
            // 
            // btnSerialSetting
            // 
            btnSerialSetting.Location = new Point(147, 57);
            btnSerialSetting.Name = "btnSerialSetting";
            btnSerialSetting.Size = new Size(61, 23);
            btnSerialSetting.TabIndex = 2;
            btnSerialSetting.Text = "Settings";
            btnSerialSetting.UseVisualStyleBackColor = true;
            btnSerialSetting.Click += btnSerialSetting_Click;
            // 
            // btnSerialOpen
            // 
            btnSerialOpen.Location = new Point(147, 31);
            btnSerialOpen.Name = "btnSerialOpen";
            btnSerialOpen.Size = new Size(61, 23);
            btnSerialOpen.TabIndex = 0;
            btnSerialOpen.Text = "Open";
            btnSerialOpen.UseVisualStyleBackColor = true;
            btnSerialOpen.Click += btnSerialOpen_Click;
            // 
            // cbBaudRate
            // 
            cbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBaudRate.FormattingEnabled = true;
            cbBaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cbBaudRate.Location = new Point(6, 58);
            cbBaudRate.Name = "cbBaudRate";
            cbBaudRate.Size = new Size(98, 23);
            cbBaudRate.TabIndex = 1;
            // 
            // cbPort
            // 
            cbPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPort.FormattingEnabled = true;
            cbPort.Location = new Point(6, 31);
            cbPort.Name = "cbPort";
            cbPort.Size = new Size(98, 23);
            cbPort.TabIndex = 0;
            cbPort.SelectedIndexChanged += cbPort_SelectedIndexChanged;
            // 
            // btnSerialSet
            // 
            btnSerialSet.AutoSize = true;
            btnSerialSet.Checked = true;
            btnSerialSet.Location = new Point(23, 2);
            btnSerialSet.Name = "btnSerialSet";
            btnSerialSet.Size = new Size(54, 19);
            btnSerialSet.TabIndex = 0;
            btnSerialSet.TabStop = true;
            btnSerialSet.Text = "Serial";
            btnSerialSet.UseVisualStyleBackColor = true;
            btnSerialSet.CheckedChanged += btnSerialSet_CheckedChanged;
            // 
            // gbUdpSet
            // 
            gbUdpSet.Controls.Add(cbUdpIp);
            gbUdpSet.Controls.Add(ledUdpOn);
            gbUdpSet.Controls.Add(btnUdpConnect);
            gbUdpSet.Controls.Add(tbUdpRxPort);
            gbUdpSet.Controls.Add(tbUdpTxPort);
            gbUdpSet.Controls.Add(label2);
            gbUdpSet.Controls.Add(label1);
            gbUdpSet.Enabled = false;
            gbUdpSet.Location = new Point(238, 16);
            gbUdpSet.Name = "gbUdpSet";
            gbUdpSet.Size = new Size(254, 94);
            gbUdpSet.TabIndex = 0;
            gbUdpSet.TabStop = false;
            // 
            // cbUdpIp
            // 
            cbUdpIp.BackColor = Color.White;
            cbUdpIp.BorderColor = Color.Gray;
            cbUdpIp.ForeColor = Color.Black;
            cbUdpIp.Location = new Point(6, 31);
            cbUdpIp.Name = "cbUdpIp";
            cbUdpIp.Padding = new Padding(4, 3, 4, 3);
            cbUdpIp.Size = new Size(142, 23);
            cbUdpIp.TabIndex = 9;
            cbUdpIp.Text = "0.0.0.0";
            // 
            // ledUdpOn
            // 
            ledUdpOn.BackColor = Color.Gray;
            ledUdpOn.BorderStyle = BorderStyle.FixedSingle;
            ledUdpOn.Location = new Point(154, 34);
            ledUdpOn.Name = "ledUdpOn";
            ledUdpOn.Size = new Size(18, 17);
            ledUdpOn.TabIndex = 8;
            // 
            // btnUdpConnect
            // 
            btnUdpConnect.Location = new Point(178, 31);
            btnUdpConnect.Name = "btnUdpConnect";
            btnUdpConnect.Size = new Size(70, 23);
            btnUdpConnect.TabIndex = 3;
            btnUdpConnect.Text = "Connect";
            btnUdpConnect.UseVisualStyleBackColor = true;
            btnUdpConnect.Click += btnUdpConnect_Click;
            // 
            // tbUdpRxPort
            // 
            tbUdpRxPort.Location = new Point(113, 63);
            tbUdpRxPort.Name = "tbUdpRxPort";
            tbUdpRxPort.Size = new Size(59, 23);
            tbUdpRxPort.TabIndex = 6;
            tbUdpRxPort.Text = "20000";
            tbUdpRxPort.TextAlign = HorizontalAlignment.Center;
            // 
            // tbUdpTxPort
            // 
            tbUdpTxPort.Location = new Point(27, 62);
            tbUdpTxPort.Name = "tbUdpTxPort";
            tbUdpTxPort.Size = new Size(59, 23);
            tbUdpTxPort.TabIndex = 5;
            tbUdpTxPort.Text = "20000";
            tbUdpTxPort.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 66);
            label2.Name = "label2";
            label2.Size = new Size(21, 15);
            label2.TabIndex = 4;
            label2.Text = "RX";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 65);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 3;
            label1.Text = "TX";
            // 
            // btnUdpSet
            // 
            btnUdpSet.AutoSize = true;
            btnUdpSet.Location = new Point(244, 2);
            btnUdpSet.Name = "btnUdpSet";
            btnUdpSet.Size = new Size(49, 19);
            btnUdpSet.TabIndex = 3;
            btnUdpSet.Text = "UDP";
            btnUdpSet.UseVisualStyleBackColor = true;
            btnUdpSet.CheckedChanged += btnUdpSet_CheckedChanged;
            // 
            // gbTcpSet
            // 
            gbTcpSet.Controls.Add(cbTcpIp);
            gbTcpSet.Controls.Add(btnTcpListen);
            gbTcpSet.Controls.Add(ledTcpOn);
            gbTcpSet.Controls.Add(btnTcpConnect);
            gbTcpSet.Controls.Add(tbTcpPort);
            gbTcpSet.Controls.Add(label3);
            gbTcpSet.Enabled = false;
            gbTcpSet.Location = new Point(498, 16);
            gbTcpSet.Name = "gbTcpSet";
            gbTcpSet.Size = new Size(251, 94);
            gbTcpSet.TabIndex = 1;
            gbTcpSet.TabStop = false;
            // 
            // cbTcpIp
            // 
            cbTcpIp.BackColor = Color.White;
            cbTcpIp.BorderColor = Color.Gray;
            cbTcpIp.ForeColor = Color.Black;
            cbTcpIp.Location = new Point(6, 32);
            cbTcpIp.Name = "cbTcpIp";
            cbTcpIp.Padding = new Padding(4, 3, 4, 3);
            cbTcpIp.Size = new Size(127, 23);
            cbTcpIp.TabIndex = 10;
            cbTcpIp.Text = "0.0.0.0";
            // 
            // btnTcpListen
            // 
            btnTcpListen.Location = new Point(163, 60);
            btnTcpListen.Name = "btnTcpListen";
            btnTcpListen.Size = new Size(85, 23);
            btnTcpListen.TabIndex = 10;
            btnTcpListen.Text = "Listen";
            btnTcpListen.UseVisualStyleBackColor = true;
            btnTcpListen.Click += btnTcpListen_Click;
            // 
            // ledTcpOn
            // 
            ledTcpOn.BackColor = Color.Gray;
            ledTcpOn.BorderStyle = BorderStyle.FixedSingle;
            ledTcpOn.Location = new Point(139, 34);
            ledTcpOn.Name = "ledTcpOn";
            ledTcpOn.Size = new Size(18, 17);
            ledTcpOn.TabIndex = 9;
            // 
            // btnTcpConnect
            // 
            btnTcpConnect.Location = new Point(163, 31);
            btnTcpConnect.Name = "btnTcpConnect";
            btnTcpConnect.Size = new Size(85, 23);
            btnTcpConnect.TabIndex = 7;
            btnTcpConnect.Text = "Connect";
            btnTcpConnect.UseVisualStyleBackColor = true;
            btnTcpConnect.Click += btnTcpConnect_Click;
            // 
            // tbTcpPort
            // 
            tbTcpPort.Location = new Point(41, 61);
            tbTcpPort.Name = "tbTcpPort";
            tbTcpPort.Size = new Size(59, 23);
            tbTcpPort.TabIndex = 9;
            tbTcpPort.Text = "20000";
            tbTcpPort.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 65);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 8;
            label3.Text = "Port";
            // 
            // btnTcpSet
            // 
            btnTcpSet.AutoSize = true;
            btnTcpSet.Location = new Point(506, 2);
            btnTcpSet.Name = "btnTcpSet";
            btnTcpSet.Size = new Size(46, 19);
            btnTcpSet.TabIndex = 10;
            btnTcpSet.Text = "TCP";
            btnTcpSet.UseVisualStyleBackColor = true;
            btnTcpSet.CheckedChanged += btnTcpSet_CheckedChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(chkAppendCrLf);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(btnSend);
            groupBox4.Controls.Add(btnSendTextBoxClear);
            groupBox4.Controls.Add(tbSend);
            groupBox4.Controls.Add(nEvery);
            groupBox4.Controls.Add(rbAutoEvery);
            groupBox4.Controls.Add(rbAutoReceived);
            groupBox4.Controls.Add(chkAutoSend);
            groupBox4.Controls.Add(chkSendAscii);
            groupBox4.Location = new Point(17, 112);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(732, 149);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Send";
            // 
            // chkAppendCrLf
            // 
            chkAppendCrLf.AutoSize = true;
            chkAppendCrLf.Enabled = false;
            chkAppendCrLf.Location = new Point(88, 123);
            chkAppendCrLf.Name = "chkAppendCrLf";
            chkAppendCrLf.Size = new Size(110, 19);
            chkAppendCrLf.TabIndex = 8;
            chkAppendCrLf.Text = "CR/LF(0x0D0A)";
            chkAppendCrLf.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 124);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 0;
            label4.Text = "Add to Data";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(665, 120);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(61, 23);
            btnSend.TabIndex = 7;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnSendTextBoxClear
            // 
            btnSendTextBoxClear.Location = new Point(665, 19);
            btnSendTextBoxClear.Name = "btnSendTextBoxClear";
            btnSendTextBoxClear.Size = new Size(61, 23);
            btnSendTextBoxClear.TabIndex = 6;
            btnSendTextBoxClear.Text = "Clear";
            btnSendTextBoxClear.UseVisualStyleBackColor = true;
            btnSendTextBoxClear.Click += btnSendTextBoxClear_Click;
            // 
            // tbSend
            // 
            tbSend.Location = new Point(6, 48);
            tbSend.Multiline = true;
            tbSend.Name = "tbSend";
            tbSend.ScrollBars = ScrollBars.Vertical;
            tbSend.Size = new Size(720, 67);
            tbSend.TabIndex = 5;
            // 
            // nEvery
            // 
            nEvery.Enabled = false;
            nEvery.Location = new Point(391, 23);
            nEvery.Name = "nEvery";
            nEvery.Size = new Size(62, 23);
            nEvery.TabIndex = 4;
            nEvery.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // rbAutoEvery
            // 
            rbAutoEvery.AutoSize = true;
            rbAutoEvery.Enabled = false;
            rbAutoEvery.Location = new Point(290, 23);
            rbAutoEvery.Name = "rbAutoEvery";
            rbAutoEvery.Size = new Size(78, 19);
            rbAutoEvery.TabIndex = 3;
            rbAutoEvery.TabStop = true;
            rbAutoEvery.Text = "Every(sec)";
            rbAutoEvery.UseVisualStyleBackColor = true;
            rbAutoEvery.CheckedChanged += chkAutoSend_CheckedChanged;
            // 
            // rbAutoReceived
            // 
            rbAutoReceived.AutoSize = true;
            rbAutoReceived.Enabled = false;
            rbAutoReceived.Location = new Point(188, 23);
            rbAutoReceived.Name = "rbAutoReceived";
            rbAutoReceived.Size = new Size(72, 19);
            rbAutoReceived.TabIndex = 2;
            rbAutoReceived.TabStop = true;
            rbAutoReceived.Text = "Received";
            rbAutoReceived.UseVisualStyleBackColor = true;
            // 
            // chkAutoSend
            // 
            chkAutoSend.AutoSize = true;
            chkAutoSend.Location = new Point(99, 23);
            chkAutoSend.Name = "chkAutoSend";
            chkAutoSend.Size = new Size(83, 19);
            chkAutoSend.TabIndex = 1;
            chkAutoSend.Text = "Auto Send";
            chkAutoSend.UseVisualStyleBackColor = true;
            chkAutoSend.CheckedChanged += chkAutoSend_CheckedChanged;
            // 
            // chkSendAscii
            // 
            chkSendAscii.AutoSize = true;
            chkSendAscii.Location = new Point(9, 23);
            chkSendAscii.Name = "chkSendAscii";
            chkSendAscii.Size = new Size(51, 19);
            chkSendAscii.TabIndex = 0;
            chkSendAscii.Text = "Ascii";
            chkSendAscii.UseVisualStyleBackColor = true;
            chkSendAscii.CheckedChanged += chkSendAscii_CheckedChanged;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(rtbLog);
            groupBox5.Controls.Add(panel3);
            groupBox5.Controls.Add(panel2);
            groupBox5.Controls.Add(panel1);
            groupBox5.Location = new Point(17, 260);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(732, 338);
            groupBox5.TabIndex = 3;
            groupBox5.TabStop = false;
            groupBox5.Text = "Data Communication";
            // 
            // rtbLog
            // 
            rtbLog.Location = new Point(6, 96);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(720, 236);
            rtbLog.TabIndex = 2;
            rtbLog.Text = "";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnLogClear);
            panel3.Controls.Add(checkBox11);
            panel3.Controls.Add(chkTxRxTag);
            panel3.Controls.Add(chkTimeTag);
            panel3.Controls.Add(chkLogAscii);
            panel3.Controls.Add(chkPause);
            panel3.Location = new Point(110, 68);
            panel3.Name = "panel3";
            panel3.Size = new Size(616, 25);
            panel3.TabIndex = 0;
            // 
            // btnLogClear
            // 
            btnLogClear.Location = new Point(554, 0);
            btnLogClear.Name = "btnLogClear";
            btnLogClear.Size = new Size(61, 23);
            btnLogClear.TabIndex = 20;
            btnLogClear.Text = "Clear";
            btnLogClear.UseVisualStyleBackColor = true;
            btnLogClear.Click += btnLogClear_Click;
            // 
            // checkBox11
            // 
            checkBox11.AutoSize = true;
            checkBox11.Location = new Point(378, 3);
            checkBox11.Name = "checkBox11";
            checkBox11.Size = new Size(75, 19);
            checkBox11.TabIndex = 19;
            checkBox11.Text = "Save Log";
            checkBox11.UseVisualStyleBackColor = true;
            // 
            // chkTxRxTag
            // 
            chkTxRxTag.AutoSize = true;
            chkTxRxTag.Checked = true;
            chkTxRxTag.CheckState = CheckState.Checked;
            chkTxRxTag.Location = new Point(289, 3);
            chkTxRxTag.Name = "chkTxRxTag";
            chkTxRxTag.Size = new Size(81, 19);
            chkTxRxTag.TabIndex = 18;
            chkTxRxTag.Text = "TX/RX Tag";
            chkTxRxTag.UseVisualStyleBackColor = true;
            // 
            // chkTimeTag
            // 
            chkTimeTag.AutoSize = true;
            chkTimeTag.Location = new Point(179, 3);
            chkTimeTag.Name = "chkTimeTag";
            chkTimeTag.Size = new Size(75, 19);
            chkTimeTag.TabIndex = 17;
            chkTimeTag.Text = "Time Tag";
            chkTimeTag.UseVisualStyleBackColor = true;
            // 
            // chkLogAscii
            // 
            chkLogAscii.AutoSize = true;
            chkLogAscii.Location = new Point(94, 3);
            chkLogAscii.Name = "chkLogAscii";
            chkLogAscii.Size = new Size(51, 19);
            chkLogAscii.TabIndex = 16;
            chkLogAscii.Text = "Ascii";
            chkLogAscii.UseVisualStyleBackColor = true;
            // 
            // chkPause
            // 
            chkPause.AutoSize = true;
            chkPause.Location = new Point(16, 3);
            chkPause.Name = "chkPause";
            chkPause.Size = new Size(57, 19);
            chkPause.TabIndex = 15;
            chkPause.Text = "Pause";
            chkPause.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(ledRx);
            panel2.Controls.Add(lblRx);
            panel2.Controls.Add(ledTx);
            panel2.Controls.Add(lblTx);
            panel2.Location = new Point(6, 68);
            panel2.Name = "panel2";
            panel2.Size = new Size(98, 25);
            panel2.TabIndex = 1;
            // 
            // ledRx
            // 
            ledRx.BackColor = Color.Gray;
            ledRx.BorderStyle = BorderStyle.FixedSingle;
            ledRx.Location = new Point(74, 4);
            ledRx.Name = "ledRx";
            ledRx.Size = new Size(18, 17);
            ledRx.TabIndex = 6;
            // 
            // lblRx
            // 
            lblRx.AutoSize = true;
            lblRx.Font = new Font("맑은 고딕", 10F);
            lblRx.Location = new Point(50, 2);
            lblRx.Name = "lblRx";
            lblRx.Size = new Size(26, 19);
            lblRx.TabIndex = 5;
            lblRx.Text = "RX";
            // 
            // ledTx
            // 
            ledTx.BackColor = Color.Gray;
            ledTx.BorderStyle = BorderStyle.FixedSingle;
            ledTx.Location = new Point(26, 4);
            ledTx.Name = "ledTx";
            ledTx.Size = new Size(18, 17);
            ledTx.TabIndex = 4;
            // 
            // lblTx
            // 
            lblTx.AutoSize = true;
            lblTx.Font = new Font("맑은 고딕", 10F);
            lblTx.Location = new Point(4, 2);
            lblTx.Name = "lblTx";
            lblTx.Size = new Size(24, 19);
            lblTx.TabIndex = 3;
            lblTx.Text = "TX";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(numericUpDown5);
            panel1.Controls.Add(numericUpDown4);
            panel1.Controls.Add(checkBox6);
            panel1.Controls.Add(numericUpDown3);
            panel1.Controls.Add(checkBox5);
            panel1.Controls.Add(numericUpDown2);
            panel1.Controls.Add(checkBox4);
            panel1.Location = new Point(6, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(720, 40);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 10F);
            label5.Location = new Point(574, 10);
            label5.Name = "label5";
            label5.Size = new Size(17, 19);
            label5.TabIndex = 2;
            label5.Text = "X";
            // 
            // numericUpDown5
            // 
            numericUpDown5.Location = new Point(598, 10);
            numericUpDown5.Name = "numericUpDown5";
            numericUpDown5.Size = new Size(48, 23);
            numericUpDown5.TabIndex = 14;
            numericUpDown5.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // numericUpDown4
            // 
            numericUpDown4.Location = new Point(518, 10);
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(48, 23);
            numericUpDown4.TabIndex = 14;
            numericUpDown4.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(402, 10);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(110, 19);
            checkBox6.TabIndex = 13;
            checkBox6.Text = "Max line length";
            checkBox6.UseVisualStyleBackColor = true;
            // 
            // numericUpDown3
            // 
            numericUpDown3.Location = new Point(311, 9);
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(48, 23);
            numericUpDown3.TabIndex = 12;
            numericUpDown3.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(198, 10);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(107, 19);
            checkBox5.TabIndex = 11;
            checkBox5.Text = "Division length";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(111, 9);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(48, 23);
            numericUpDown2.TabIndex = 10;
            numericUpDown2.Value = new decimal(new int[] { 11, 0, 0, 0 });
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(3, 10);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(102, 19);
            checkBox4.TabIndex = 9;
            checkBox4.Text = "Header length";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 611);
            Controls.Add(btnTcpSet);
            Controls.Add(btnUdpSet);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(btnSerialSet);
            Controls.Add(gbTcpSet);
            Controls.Add(gbUdpSet);
            Controls.Add(gbSerialSet);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Serial / Netowork Terminal";
            FormClosing += Form1_FormClosing;
            gbSerialSet.ResumeLayout(false);
            gbUdpSet.ResumeLayout(false);
            gbUdpSet.PerformLayout();
            gbTcpSet.ResumeLayout(false);
            gbTcpSet.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nEvery).EndInit();
            groupBox5.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbSerialSet;
        private GroupBox gbUdpSet;
        private GroupBox gbTcpSet;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Button btnSerialSetting;
        private Button btnSerialOpen;
        private ComboBox cbBaudRate;
        private ComboBox cbPort;
        private Button btnUdpConnect;
        private TextBox tbUdpRxPort;
        private TextBox tbUdpTxPort;
        private Label label2;
        private Label label1;
        private RadioButton btnSerialSet;
        private RadioButton btnUdpSet;
        private RadioButton btnTcpSet;
        private Button btnTcpConnect;
        private TextBox tbTcpPort;
        private Label label3;
        private NumericUpDown nEvery;
        private RadioButton rbAutoEvery;
        private RadioButton rbAutoReceived;
        private CheckBox chkAutoSend;
        private CheckBox chkSendAscii;
        private CheckBox chkAppendCrLf;
        private Label label4;
        private Button btnSend;
        private Button btnSendTextBoxClear;
        private TextBox tbSend;
        private ContextMenuStrip contextMenuStrip1;
        private Panel panel2;
        private Panel panel1;
        private NumericUpDown numericUpDown3;
        private CheckBox checkBox5;
        private NumericUpDown numericUpDown2;
        private CheckBox checkBox4;
        private Label label5;
        private NumericUpDown numericUpDown5;
        private NumericUpDown numericUpDown4;
        private CheckBox checkBox6;
        private Label lblTx;
        private Panel panel3;
        private FlowLayoutPanel ledRx;
        private Label lblRx;
        private FlowLayoutPanel ledTx;
        private OpenFileDialog openFileDialog1;
        private FlowLayoutPanel flowLayoutPanel4;
        private FlowLayoutPanel ledSerialOn;
        private FlowLayoutPanel ledUdpOn;
        private FlowLayoutPanel ledTcpOn;
        private CheckBox checkBox11;
        private CheckBox chkTxRxTag;
        private CheckBox chkTimeTag;
        private CheckBox chkLogAscii;
        private CheckBox chkPause;
        private RichTextBox rtbLog;
        private Button btnLogClear;
        private Button btnTcpListen;
        private CustomIpBox cbUdpIp;
        private CustomIpBox cbTcpIp;
    }
}
