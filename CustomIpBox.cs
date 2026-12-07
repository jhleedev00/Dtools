using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D; // 추가

namespace MyDtool
{
    public class CustomIpBox : UserControl
    {
        private readonly TextBox[] _boxes = new TextBox[4];
        private Color _borderColor = Color.Gray;

        public CustomIpBox()
        {
            InitializeComponent();
            InitializeIpTextBoxes();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Name = "CustomIpBox";
            this.Size = new Size(160, 26);
            this.ResumeLayout(false);
        }

        private void InitializeIpTextBoxes()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;
            this.Cursor = Cursors.IBeam;

            for (int i = 0; i < 4; i++)
            {
                int index = i;

                var tb = new TextBox
                {
                    BorderStyle = BorderStyle.None,
                    TextAlign = HorizontalAlignment.Center,
                    MaxLength = 3,
                    BackColor = this.BackColor,
                    ForeColor = this.ForeColor,
                    Font = this.Font,
                    Text = "0"
                };

                tb.KeyPress += (s, e) => OnBoxKeyPress(index, e);
                tb.KeyDown += (s, e) => OnBoxKeyDown(index, e);
                tb.TextChanged += (s, e) => OnBoxTextChanged(index);
                tb.Enter += (s, e) => tb.SelectAll();

                _boxes[i] = tb;
                this.Controls.Add(tb);
            }

            this.Click += (s, e) => _boxes[0].Focus();
            LayoutBoxes();
        }
        private void LayoutBoxes()
        {
            if (_boxes[0] == null) return;

            int padX = 6;
            int dotGap = 10;
            int innerWidth = this.Width - (padX * 2);
            int boxWidth = (innerWidth - (dotGap * 3)) / 4;
            if (boxWidth < 10) boxWidth = 10;

            int totalContentWidth = (boxWidth * 4) + (dotGap * 3);
            int startX = (this.Width - totalContentWidth) / 2;
            int boxHeight = _boxes[0].PreferredHeight;
            int startY = (this.Height - boxHeight) / 2;

            for (int i = 0; i < 4; i++)
            {
                int x = startX + i * (boxWidth + dotGap);
                _boxes[i].SetBounds(x, startY, boxWidth, boxHeight);
            }

            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutBoxes();
        }
        // 1. 숫자만 허용 & '.' 입력 시 다음 칸 이동
        private void OnBoxKeyPress(int index, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.Handled = true;
                if (index < 3 && _boxes[index].Text.Length > 0)
                {
                    _boxes[index + 1].Focus();
                    _boxes[index + 1].SelectAll();
                }
                return;
            }

            // 제어키(백스페이스, Ctrl+C/V/A 등)와 숫자만 허용
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // 2. 방향키 이동, 백스페이스 역이동, Ctrl+V IP 통째로 붙여넣기
        private void OnBoxKeyDown(int index, KeyEventArgs e)
        {
            var current = _boxes[index];

            // Ctrl + V 붙여넣기 처리
            if (e.Control && e.KeyCode == Keys.V)
            {
                e.SuppressKeyPress = true;
                PasteIpFromClipboard();
                return;
            }

            // 빈 칸에서 백스페이스 누르면 이전 칸으로 이동
            if (e.KeyCode == Keys.Back && current.SelectionStart == 0 && current.SelectionLength == 0 && index > 0)
            {
                _boxes[index - 1].Focus();
                _boxes[index - 1].SelectionStart = _boxes[index - 1].Text.Length;
            }
            // 왼쪽 화살표: 커서가 맨 앞이면 이전 칸으로
            else if (e.KeyCode == Keys.Left && current.SelectionStart == 0 && index > 0)
            {
                _boxes[index - 1].Focus();
                _boxes[index - 1].SelectionStart = _boxes[index - 1].Text.Length;
            }
            // 오른쪽 화살표: 커서가 맨 뒤면 다음 칸으로
            else if (e.KeyCode == Keys.Right && current.SelectionStart == current.Text.Length && index < 3)
            {
                _boxes[index + 1].Focus();
                _boxes[index + 1].SelectionStart = 0;
            }
        }

        // 3. 255 초과 보정 & 3자리 입력 시 자동 다음 칸 이동
        private void OnBoxTextChanged(int index)
        {
            var current = _boxes[index];
            if (string.IsNullOrEmpty(current.Text)) return;

            if (int.TryParse(current.Text, out int val))
            {
                if (val > 255)
                {
                    current.Text = "255";
                    current.SelectionStart = 3;
                }
            }

            // 3자리가 다 찼고 커서가 끝에 있으면 다음 칸으로 자동 이동
            if (current.Text.Length == 3 && current.SelectionStart == 3 && index < 3)
            {
                _boxes[index + 1].Focus();
                _boxes[index + 1].SelectAll();
            }
        }

        // 클립보드에서 "192.168.0.1" 형태를 읽어 4칸에 분배
        private void PasteIpFromClipboard()
        {
            if (!Clipboard.ContainsText()) return;

            string text = Clipboard.GetText().Trim();
            string[] parts = text.Split('.');

            if (parts.Length == 4 && parts.All(p => byte.TryParse(p.Trim(), out _)))
            {
                for (int i = 0; i < 4; i++)
                {
                    _boxes[i].Text = byte.Parse(parts[i].Trim()).ToString();
                }
                _boxes[3].Focus();
                _boxes[3].SelectionStart = _boxes[3].Text.Length;
            }
        }

        [Category("Appearance")]
        [Description("컨트롤의 외곽선 색상을 설정합니다.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => $"{GetOctet(0)}.{GetOctet(1)}.{GetOctet(2)}.{GetOctet(3)}";
            set
            {
                if (!string.IsNullOrEmpty(value) && IPAddress.TryParse(value, out IPAddress? ip))
                {
                    byte[] bytes = ip.GetAddressBytes();
                    for (int i = 0; i < 4; i++)
                    {
                        if (_boxes[i] != null) _boxes[i].Text = bytes[i].ToString();
                    }
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IPAddress IPAddress
        {
            get => IPAddress.Parse(this.Text);
            set => this.Text = value?.ToString() ?? "0.0.0.0";
        }

        private string GetOctet(int index)
        {
            if (_boxes[index] == null) return "0";
            return byte.TryParse(_boxes[index].Text, out byte b) ? b.ToString() : "0";
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            foreach (var tb in _boxes) if (tb != null) tb.BackColor = this.BackColor;
        }
        // 변경 후:
        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            foreach (var tb in _boxes) if (tb != null) tb.ForeColor = this.ForeColor;
            Invalidate();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            SyncFont();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            SyncFont();
        }

        private void SyncFont()
        {
            if (_boxes == null) return;
            foreach (var tb in _boxes)
            {
                if (tb != null) tb.Font = this.Font;
            }
            LayoutBoxes();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 1. 외곽선 그리기
            using (var pen = new Pen(_borderColor, 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }

            // 2. 각 TextBox 사이 정중앙에 점(.) 직접 그리기
            if (_boxes[0] == null) return;

            for (int i = 0; i < 3; i++)
            {
                if (_boxes[i] == null || _boxes[i + 1] == null) continue;

                // 앞 칸의 오른쪽 끝과 뒤 칸의 왼쪽 끝 사이의 영역 계산
                int leftX = _boxes[i].Right;
                int rightX = _boxes[i + 1].Left;
                int topY = _boxes[i].Top;
                int height = _boxes[i].Height;

                Rectangle dotRect = new Rectangle(leftX - 4, topY, (rightX - leftX) + 8, height);

                // TextBox와 동일한 폰트 렌더링 방식(TextRenderer)을 사용해 높이를 100% 일치시킴
                TextRenderer.DrawText(
                    e.Graphics,
                    ".",
                    this.Font,
                    dotRect,
                    this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );
            }
        }
    }
}
