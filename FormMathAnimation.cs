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
    public partial class FormMathAnimation : Form
    {
        private int animationType; // 0=points,1=circle,2=sine wave,3=infinity
        private int progress = 0;
        private Timer timer;

        private string[] captions =
        {
        "If I'm a set of points",
        "If I'm a circle",
        "If I'm a sine wave",
        "If I approach infinity"
    };

        public FormMathAnimation(int type)
        {
            InitializeComponent();
            animationType = type;
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 800;
            this.Height = 600;
        }

        private void FormMathAnimation_Load(object sender, EventArgs e)
        {
            timer = new Timer();
            timer.Interval = 30;
            timer.Tick += (s, ev) =>
            {
                progress++;
                if (progress > 100) progress = 100;
                Invalidate();
            };
            timer.Start();

            _ = AutoCloseAsync();
        }

        private async Task AutoCloseAsync()
        {
            await Task.Delay(2000); // 动画时间
            await Task.Delay(1000); // 停留
            this.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 绘制动画
            switch (animationType)
            {
                case 0: DrawPoints(g); break;
                case 1: DrawCircle(g); break;
                case 2: DrawSineWave(g); break;
                case 3: DrawInfinity(g); break;
                default: DrawPoints(g); break;
            }

            // 绘制字幕
            DrawCaption(g);
        }

        private void DrawCaption(Graphics g)
        {
            if (animationType < captions.Length)
            {
                using (Font font = new Font("Segoe UI", 20, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    string text = captions[animationType];
                    SizeF textSize = g.MeasureString(text, font);
                    float x = (Width - textSize.Width) / 2;
                    float y = Height - textSize.Height - 30; // 离底部30px
                    g.DrawString(text, font, brush, x, y);
                }
            }
        }

        private void DrawPoints(Graphics g)
        {
            Random rand = new Random(0);
            int alpha = Math.Min(255, progress * 3);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, Color.White)))
            {
                for (int i = 0; i < 50; i++)
                {
                    g.FillEllipse(b, rand.Next(Width), rand.Next(Height - 100), 4, 4); // 留底部空间给字幕
                }
            }
        }

        private void DrawCircle(Graphics g)
        {
            using (Pen p = new Pen(Color.White, 2))
            {
                int alpha = Math.Min(255, progress * 3);
                p.Color = Color.FromArgb(alpha, p.Color);
                g.DrawEllipse(p, Width / 2 - 100, Height / 2 - 100, 200, 200);
            }
        }

        private void DrawSineWave(Graphics g)
        {
            using (Pen p = new Pen(Color.Cyan, 2))
            {
                for (int x = 0; x < Width; x++)
                {
                    double y = Math.Sin((x + progress * 5) * 0.05) * 50 + Height / 2;
                    g.DrawRectangle(p, x, (float)y, 1, 1);
                }
            }
        }

        private void DrawInfinity(Graphics g)
        {
            using (Font f = new Font("Arial", 100))
            using (Brush b = new SolidBrush(Color.Magenta))
            {
                g.DrawString("∞", f, b, Width / 2 - 60, Height / 2 - 60);
            }
        }
    }
}
