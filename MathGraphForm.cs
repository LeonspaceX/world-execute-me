using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace world_execute_me
{
    public partial class MathGraphForm : Form
    {
        private static MathGraphForm activeForm;

        public MathGraphForm()
        {
            InitializeComponent();
            activeForm = this;
        }

        public static void CloseActive()
        {
            if (activeForm != null && !activeForm.IsDisposed)
            {
                activeForm.Close();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle graphBounds = new Rectangle(20, 20, ClientSize.Width - 40, ClientSize.Height - 90);
            if (graphBounds.Width <= 0 || graphBounds.Height <= 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(Brushes.Black, graphBounds);

            float centerX = graphBounds.Left + graphBounds.Width / 2f;
            float centerY = graphBounds.Top + graphBounds.Height / 2f;
            float scale = Math.Min(graphBounds.Width, graphBounds.Height) / 3.2f;
            using (Pen gridPen = new Pen(Color.FromArgb(60, Color.White)))
            using (Pen axisPen = new Pen(Color.FromArgb(180, Color.White)))
            using (Pen curvePen = new Pen(Color.HotPink, 2f))
            using (Font coordinateFont = new Font("Consolas", 8F))
            {
                for (float coordinate = -1.5f; coordinate <= 1.5f; coordinate += 0.5f)
                {
                    float x = centerX + coordinate * scale;
                    float y = centerY - coordinate * scale;
                    e.Graphics.DrawLine(gridPen, x, graphBounds.Top, x, graphBounds.Bottom);
                    e.Graphics.DrawLine(gridPen, graphBounds.Left, y, graphBounds.Right, y);

                    if (Math.Abs(coordinate) > 0.01f)
                    {
                        string text = coordinate.ToString("0.0");
                        e.Graphics.DrawString(text, coordinateFont, Brushes.White, x - 12, centerY + 4);
                        e.Graphics.DrawString(text, coordinateFont, Brushes.White, centerX + 4, y - 8);
                    }
                }

                e.Graphics.DrawLine(axisPen, graphBounds.Left, centerY, graphBounds.Right, centerY);
                e.Graphics.DrawLine(axisPen, centerX, graphBounds.Top, centerX, graphBounds.Bottom);

                for (int y = graphBounds.Top; y < graphBounds.Bottom - 1; y += 2)
                {
                    for (int x = graphBounds.Left; x < graphBounds.Right - 1; x += 2)
                    {
                        double value = Evaluate((x - centerX) / scale, (centerY - y) / scale);
                        double rightValue = Evaluate((x + 2 - centerX) / scale, (centerY - y) / scale);
                        double belowValue = Evaluate((x - centerX) / scale, (centerY - (y + 2)) / scale);
                        if (HasCrossed(value, rightValue) || HasCrossed(value, belowValue))
                        {
                            e.Graphics.DrawRectangle(curvePen, x, y, 1, 1);
                        }
                    }
                }
            }
        }

        private static double Evaluate(double x, double y)
        {
            double radius = x * x + y * y - 1;
            return radius * radius * radius - x * x * y * y * y;
        }

        private static bool HasCrossed(double firstValue, double secondValue)
        {
            return firstValue == 0 || secondValue == 0 || (firstValue < 0) != (secondValue < 0);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (activeForm == this)
            {
                activeForm = null;
            }

            base.OnFormClosed(e);
        }
    }
}
