using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace world_execute_me
{
    public partial class Current : Form
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);
        public Current()
        {
            InitializeComponent();
        }

        private async void Current_Load(object sender, EventArgs e)
        {
            SetBatteryIcon();
            radioButton1.Checked = true;
            await Task.Delay(1000);
            radioButton1.Checked = false;
            radioButton2.Checked = true;
            await Task.Delay(500);
            Close();
        }

        private void SetBatteryIcon()
        {
            IntPtr hIcon = ExtractIcon(IntPtr.Zero, @"C:\Windows\System32\shell32.dll", 214);
            if (hIcon != IntPtr.Zero)
            {
                this.Icon = Icon.FromHandle(hIcon);
                // 转换 Icon → Bitmap 给 PictureBox
                Bitmap bmp = Icon.FromHandle(hIcon).ToBitmap();
                pictureBox1.Image = bmp;

                // 让 PictureBox 自动缩放图标
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}
