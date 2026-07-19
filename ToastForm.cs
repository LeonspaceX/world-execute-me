using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace world_execute_me
{

    public partial class ToastForm : Form
    {
        public ToastForm()
        {
            InitializeComponent();
        }

        private void ToastForm_Load(object sender, EventArgs e)
        {

        }

        private Timer closeTimer;

        public ToastForm(string message, int durationMs = 2000)
        {
            // 基本窗体设置
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Black;
            ForeColor = Color.White;
            ShowInTaskbar = false;
            TopMost = true;
            Opacity = 0.92;
            // 根据文字计算所需大小
            Size textSize = TextRenderer.MeasureText(message, new Font("Consolas", 11), new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);

            // 给点边距
            Width = textSize.Width + 40;
            Height = textSize.Height + 40;

            // 限制不要超过屏幕
            Width = Math.Min(Width, Screen.PrimaryScreen.WorkingArea.Width - 50);
            Height = Math.Min(Height, Screen.PrimaryScreen.WorkingArea.Height - 50);
            // 用 RichTextBox 显示代码
            RichTextBox codeBox = new RichTextBox()
            {
                Text = message,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.Black,
                ForeColor = Color.LimeGreen,
                Font = new Font("Consolas", 11, FontStyle.Regular),
                WordWrap = false, // 不自动换行，保留缩进
                ScrollBars = RichTextBoxScrollBars.None
            };

            Controls.Add(codeBox);

            // 居中位置
            int x = (Screen.PrimaryScreen.WorkingArea.Width - Width) / 2;
            int y = (Screen.PrimaryScreen.WorkingArea.Height - Height) / 2;
            Location = new Point(x, y);

            // 自动关闭计时器
            closeTimer = new Timer();
            closeTimer.Interval = durationMs;
            closeTimer.Tick += (s, e) =>
            {
                closeTimer.Stop();
                Close();
            };
            closeTimer.Start();
        }

        public static void ShowToast(string message, int durationMs = 2000)
        {
            ToastForm toast = new ToastForm(message, durationMs);
            toast.Show();
        }

    }
}
