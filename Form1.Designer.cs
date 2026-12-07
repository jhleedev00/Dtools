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
            gbUDPSet = new GroupBox();
            customIpBox1 = new CustomIpBox();
            ledUdpOn = new FlowLayoutPanel();
            btnUDPConnect = new Button();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnUDPSet = new RadioButton();
            gbTCPSet = new GroupBox();
            customIpBox2 = new CustomIpBox();
            button8 = new Button();
            ledTcpOn = new FlowLayoutPanel();
            button4 = new Button();
            textBox4 = new TextBox();
            label3 = new Label();
            btnTCPSet = new RadioButton();
            groupBox4 = new GroupBox();
            checkBox3 = new CheckBox();
            label4 = new Label();
            button6 = new Button();
            button5 = new Button();
            textBox6 = new TextBox();
            numericUpDown1 = new NumericUpDown();
            radioButton5 = new RadioButton();
            radioButton4 = new RadioButton();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            groupBox5 = new GroupBox();
            richTextBox1 = new RichTextBox();
            panel3 = new Panel();
            button7 = new Button();
            checkBox11 = new CheckBox();
            checkBox10 = new CheckBox();
            checkBox9 = new CheckBox();
            checkBox8 = new CheckBox();
            checkBox7 = new CheckBox();
            panel2 = new Panel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            label7 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label6 = new Label();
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
            gbUDPSet.SuspendLayout();
            gbTCPSet.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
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
            // gbUDPSet
            // 
            gbUDPSet.Controls.Add(customIpBox1);
            gbUDPSet.Controls.Add(ledUdpOn);
            gbUDPSet.Controls.Add(btnUDPConnect);
            gbUDPSet.Controls.Add(textBox3);
            gbUDPSet.Controls.Add(textBox2);
            gbUDPSet.Controls.Add(label2);
            gbUDPSet.Controls.Add(label1);
            gbUDPSet.Enabled = false;
            gbUDPSet.Location = new Point(238, 16);
            gbUDPSet.Name = "gbUDPSet";
            gbUDPSet.Size = new Size(254, 94);
            gbUDPSet.TabIndex = 0;
            gbUDPSet.TabStop = false;
            // 
            // customIpBox1
            // 
            customIpBox1.BackColor = Color.White;
            customIpBox1.BorderColor = Color.Gray;
            customIpBox1.ForeColor = Color.Black;
            customIpBox1.Location = new Point(6, 31);
            customIpBox1.Name = "customIpBox1";
            customIpBox1.Padding = new Padding(4, 3, 4, 3);
            customIpBox1.Size = new Size(142, 23);
            customIpBox1.TabIndex = 9;
            customIpBox1.Text = "0.0.0.0";
            // 
            // ledUdpOn
            // 
            ledUdpOn.BorderStyle = BorderStyle.FixedSingle;
            ledUdpOn.Location = new Point(154, 34);
            ledUdpOn.Name = "ledUdpOn";
            ledUdpOn.Size = new Size(18, 17);
            ledUdpOn.TabIndex = 8;
            // 
            // btnUDPConnect
            // 
            btnUDPConnect.Location = new Point(178, 31);
            btnUDPConnect.Name = "btnUDPConnect";
            btnUDPConnect.Size = new Size(70, 23);
            btnUDPConnect.TabIndex = 3;
            btnUDPConnect.Text = "Connect";
            btnUDPConnect.UseVisualStyleBackColor = true;
            btnUDPConnect.Click += btnUDPConnect_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(113, 63);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(59, 23);
            textBox3.TabIndex = 6;
            textBox3.Text = "20000";
            textBox3.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(27, 62);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(59, 23);
            textBox2.TabIndex = 5;
            textBox2.Text = "20000";
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 66);
            label2.Name = "label2";
            label2.Size = new Size(20, 15);
            label2.TabIndex = 4;
            label2.Text = "TX";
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
            // btnUDPSet
            // 
            btnUDPSet.AutoSize = true;
            btnUDPSet.Location = new Point(244, 2);
            btnUDPSet.Name = "btnUDPSet";
            btnUDPSet.Size = new Size(49, 19);
            btnUDPSet.TabIndex = 3;
            btnUDPSet.Text = "UDP";
            btnUDPSet.UseVisualStyleBackColor = true;
            btnUDPSet.CheckedChanged += btnUDPSet_CheckedChanged;
            // 
            // gbTCPSet
            // 
            gbTCPSet.Controls.Add(customIpBox2);
            gbTCPSet.Controls.Add(button8);
            gbTCPSet.Controls.Add(ledTcpOn);
            gbTCPSet.Controls.Add(button4);
            gbTCPSet.Controls.Add(textBox4);
            gbTCPSet.Controls.Add(label3);
            gbTCPSet.Enabled = false;
            gbTCPSet.Location = new Point(498, 16);
            gbTCPSet.Name = "gbTCPSet";
            gbTCPSet.Size = new Size(251, 94);
            gbTCPSet.TabIndex = 1;
            gbTCPSet.TabStop = false;
            // 
            // customIpBox2
            // 
            customIpBox2.BackColor = Color.White;
            customIpBox2.BorderColor = Color.Gray;
            customIpBox2.ForeColor = Color.Black;
            customIpBox2.Location = new Point(6, 32);
            customIpBox2.Name = "customIpBox2";
            customIpBox2.Padding = new Padding(4, 3, 4, 3);
            customIpBox2.Size = new Size(127, 23);
            customIpBox2.TabIndex = 10;
            customIpBox2.Text = "0.0.0.0";
            // 
            // button8
            // 
            button8.Location = new Point(163, 60);
            button8.Name = "button8";
            button8.Size = new Size(85, 23);
            button8.TabIndex = 10;
            button8.Text = "Listen";
            button8.UseVisualStyleBackColor = true;
            // 
            // ledTcpOn
            // 
            ledTcpOn.BorderStyle = BorderStyle.FixedSingle;
            ledTcpOn.Location = new Point(139, 34);
            ledTcpOn.Name = "ledTcpOn";
            ledTcpOn.Size = new Size(18, 17);
            ledTcpOn.TabIndex = 9;
            // 
            // button4
            // 
            button4.Location = new Point(163, 31);
            button4.Name = "button4";
            button4.Size = new Size(85, 23);
            button4.TabIndex = 7;
            button4.Text = "Connect";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(41, 61);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(59, 23);
            textBox4.TabIndex = 9;
            textBox4.Text = "20000";
            textBox4.TextAlign = HorizontalAlignment.Center;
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
            // btnTCPSet
            // 
            btnTCPSet.AutoSize = true;
            btnTCPSet.Location = new Point(506, 2);
            btnTCPSet.Name = "btnTCPSet";
            btnTCPSet.Size = new Size(46, 19);
            btnTCPSet.TabIndex = 10;
            btnTCPSet.Text = "TCP";
            btnTCPSet.UseVisualStyleBackColor = true;
            btnTCPSet.CheckedChanged += btnTCPSet_CheckedChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(checkBox3);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(button6);
            groupBox4.Controls.Add(button5);
            groupBox4.Controls.Add(textBox6);
            groupBox4.Controls.Add(numericUpDown1);
            groupBox4.Controls.Add(radioButton5);
            groupBox4.Controls.Add(radioButton4);
            groupBox4.Controls.Add(checkBox2);
            groupBox4.Controls.Add(checkBox1);
            groupBox4.Location = new Point(17, 112);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(732, 149);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Send";
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(88, 123);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(110, 19);
            checkBox3.TabIndex = 8;
            checkBox3.Text = "CR/LF(0x0D0A)";
            checkBox3.UseVisualStyleBackColor = true;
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
            // button6
            // 
            button6.Location = new Point(665, 120);
            button6.Name = "button6";
            button6.Size = new Size(61, 23);
            button6.TabIndex = 7;
            button6.Text = "Send";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(665, 19);
            button5.Name = "button5";
            button5.Size = new Size(61, 23);
            button5.TabIndex = 6;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = true;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(6, 48);
            textBox6.Multiline = true;
            textBox6.Name = "textBox6";
            textBox6.ScrollBars = ScrollBars.Vertical;
            textBox6.Size = new Size(720, 67);
            textBox6.TabIndex = 5;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(391, 23);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(62, 23);
            numericUpDown1.TabIndex = 4;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(290, 23);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(78, 19);
            radioButton5.TabIndex = 3;
            radioButton5.TabStop = true;
            radioButton5.Text = "Every(sec)";
            radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(188, 23);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(72, 19);
            radioButton4.TabIndex = 2;
            radioButton4.TabStop = true;
            radioButton4.Text = "Received";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(99, 23);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(83, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Auto Send";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(9, 23);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(51, 19);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Ascii";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(richTextBox1);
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
            // richTextBox1
            // 
            richTextBox1.Location = new Point(6, 96);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(720, 236);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(button7);
            panel3.Controls.Add(checkBox11);
            panel3.Controls.Add(checkBox10);
            panel3.Controls.Add(checkBox9);
            panel3.Controls.Add(checkBox8);
            panel3.Controls.Add(checkBox7);
            panel3.Location = new Point(110, 68);
            panel3.Name = "panel3";
            panel3.Size = new Size(616, 25);
            panel3.TabIndex = 0;
            // 
            // button7
            // 
            button7.Location = new Point(554, 0);
            button7.Name = "button7";
            button7.Size = new Size(61, 23);
            button7.TabIndex = 20;
            button7.Text = "Clear";
            button7.UseVisualStyleBackColor = true;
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
            // checkBox10
            // 
            checkBox10.AutoSize = true;
            checkBox10.Location = new Point(289, 3);
            checkBox10.Name = "checkBox10";
            checkBox10.Size = new Size(81, 19);
            checkBox10.TabIndex = 18;
            checkBox10.Text = "TX/RX Tag";
            checkBox10.UseVisualStyleBackColor = true;
            // 
            // checkBox9
            // 
            checkBox9.AutoSize = true;
            checkBox9.Location = new Point(179, 3);
            checkBox9.Name = "checkBox9";
            checkBox9.Size = new Size(75, 19);
            checkBox9.TabIndex = 17;
            checkBox9.Text = "Time Tag";
            checkBox9.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            checkBox8.AutoSize = true;
            checkBox8.Location = new Point(94, 3);
            checkBox8.Name = "checkBox8";
            checkBox8.Size = new Size(51, 19);
            checkBox8.TabIndex = 16;
            checkBox8.Text = "Ascii";
            checkBox8.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            checkBox7.AutoSize = true;
            checkBox7.Location = new Point(16, 3);
            checkBox7.Name = "checkBox7";
            checkBox7.Size = new Size(57, 19);
            checkBox7.TabIndex = 15;
            checkBox7.Text = "Pause";
            checkBox7.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(flowLayoutPanel2);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(flowLayoutPanel1);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(6, 68);
            panel2.Name = "panel2";
            panel2.Size = new Size(98, 25);
            panel2.TabIndex = 1;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel2.Location = new Point(74, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(18, 17);
            flowLayoutPanel2.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("맑은 고딕", 10F);
            label7.Location = new Point(50, 2);
            label7.Name = "label7";
            label7.Size = new Size(26, 19);
            label7.TabIndex = 5;
            label7.Text = "RX";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Location = new Point(26, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(18, 17);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("맑은 고딕", 10F);
            label6.Location = new Point(4, 2);
            label6.Name = "label6";
            label6.Size = new Size(24, 19);
            label6.TabIndex = 3;
            label6.Text = "TX";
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
            // 
            // numericUpDown4
            // 
            numericUpDown4.Location = new Point(518, 10);
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(48, 23);
            numericUpDown4.TabIndex = 14;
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
            Controls.Add(btnTCPSet);
            Controls.Add(btnUDPSet);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(btnSerialSet);
            Controls.Add(gbTCPSet);
            Controls.Add(gbUDPSet);
            Controls.Add(gbSerialSet);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Serial / Netowork Terminal";
            FormClosing += Form1_FormClosing;
            gbSerialSet.ResumeLayout(false);
            gbUDPSet.ResumeLayout(false);
            gbUDPSet.PerformLayout();
            gbTCPSet.ResumeLayout(false);
            gbTCPSet.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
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
        private GroupBox gbUDPSet;
        private GroupBox gbTCPSet;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Button btnSerialSetting;
        private Button btnSerialOpen;
        private ComboBox cbBaudRate;
        private ComboBox cbPort;
        private Button btnUDPConnect;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label2;
        private Label label1;
        private RadioButton btnSerialSet;
        private RadioButton btnUDPSet;
        private RadioButton btnTCPSet;
        private Button button4;
        private TextBox textBox4;
        private Label label3;
        private NumericUpDown numericUpDown1;
        private RadioButton radioButton5;
        private RadioButton radioButton4;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private CheckBox checkBox3;
        private Label label4;
        private Button button6;
        private Button button5;
        private TextBox textBox6;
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
        private Label label6;
        private Panel panel3;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label7;
        private FlowLayoutPanel flowLayoutPanel1;
        private OpenFileDialog openFileDialog1;
        private FlowLayoutPanel flowLayoutPanel4;
        private FlowLayoutPanel ledSerialOn;
        private FlowLayoutPanel ledUdpOn;
        private FlowLayoutPanel ledTcpOn;
        private CheckBox checkBox11;
        private CheckBox checkBox10;
        private CheckBox checkBox9;
        private CheckBox checkBox8;
        private CheckBox checkBox7;
        private RichTextBox richTextBox1;
        private Button button7;
        private Button button8;
        private CustomIpBox customIpBox1;
        private CustomIpBox customIpBox2;
    }
}
