namespace MyDtool
{
    partial class SerialSettingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            cbStopBit = new ComboBox();
            cbParity = new ComboBox();
            cbDataBit = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbStopBit);
            groupBox1.Controls.Add(cbParity);
            groupBox1.Controls.Add(cbDataBit);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(180, 119);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Setting";
            // 
            // cbStopBit
            // 
            cbStopBit.FormattingEnabled = true;
            cbStopBit.Items.AddRange(new object[] { "1", "2" });
            cbStopBit.Location = new Point(67, 85);
            cbStopBit.Name = "cbStopBit";
            cbStopBit.Size = new Size(96, 23);
            cbStopBit.TabIndex = 5;
            // 
            // cbParity
            // 
            cbParity.FormattingEnabled = true;
            cbParity.Items.AddRange(new object[] { "none", "odd", "even" });
            cbParity.Location = new Point(67, 55);
            cbParity.Name = "cbParity";
            cbParity.Size = new Size(96, 23);
            cbParity.TabIndex = 4;
            // 
            // cbDataBit
            // 
            cbDataBit.FormattingEnabled = true;
            cbDataBit.Items.AddRange(new object[] { "5", "6", "7", "8" });
            cbDataBit.Location = new Point(67, 25);
            cbDataBit.Name = "cbDataBit";
            cbDataBit.Size = new Size(96, 23);
            cbDataBit.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 88);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "Stop bits";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 58);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 1;
            label2.Text = "Parity";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 28);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "Data bits";
            // 
            // btnOk
            // 
            btnOk.Location = new Point(22, 146);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 6;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.Location = new Point(107, 146);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // SerialSettingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(204, 181);
            Controls.Add(btnCancel);
            Controls.Add(groupBox1);
            Controls.Add(btnOk);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "SerialSettingForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Serial Settings";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cbParity;
        private ComboBox cbDataBit;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cbStopBit;
        private Button btnOk;
        private Button btnCancel;
    }
}