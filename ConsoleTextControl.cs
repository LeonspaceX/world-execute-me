using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace world_execute_me
{
    internal sealed class ConsoleTextControl : Control
    {
        private readonly RichTextBox nativeTextBox;
        private bool useSelfDrawing;

        public ConsoleTextControl()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer, true);

            nativeTextBox = new RichTextBox
            {
                DetectUrls = false,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.None,
                ShortcutsEnabled = false,
                TabStop = false,
                WordWrap = false
            };
            Controls.Add(nativeTextBox);
        }

        public bool UseSelfDrawing
        {
            get { return useSelfDrawing; }
            set
            {
                if (useSelfDrawing == value)
                {
                    return;
                }

                useSelfDrawing = value;
                nativeTextBox.Visible = !value;
                Invalidate();
            }
        }

        public void AppendText(string text)
        {
            Text += text;
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            nativeTextBox.Text = Text;
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnFontChanged(System.EventArgs e)
        {
            nativeTextBox.Font = Font;
            base.OnFontChanged(e);
            Invalidate();
        }

        protected override void OnForeColorChanged(System.EventArgs e)
        {
            nativeTextBox.ForeColor = ForeColor;
            base.OnForeColorChanged(e);
            Invalidate();
        }

        protected override void OnBackColorChanged(System.EventArgs e)
        {
            nativeTextBox.BackColor = BackColor;
            base.OnBackColorChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!useSelfDrawing)
            {
                return;
            }

            ControlPaint.DrawBorder3D(e.Graphics, ClientRectangle, Border3DStyle.Sunken);
            Rectangle textBounds = Rectangle.Inflate(ClientRectangle, -3, -3);
            e.Graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (Brush brush = new SolidBrush(ForeColor))
            using (StringFormat format = new StringFormat(StringFormat.GenericTypographic))
            {
                format.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
                e.Graphics.DrawString(Text, Font, brush, textBounds, format);
            }
        }
    }
}
