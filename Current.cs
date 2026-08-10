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
        private static readonly Guid BatteryClassGuid =
            new Guid("72631E54-78A4-11D0-BCF7-00AA00B7B32A");

        [DllImport("setupapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiLoadClassIcon(
            ref Guid classGuid,
            out IntPtr largeIcon,
            out int miniIconIndex);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);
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
            Guid batteryClassGuid = BatteryClassGuid;
            IntPtr batteryIcon;
            int miniIconIndex;
            if (SetupDiLoadClassIcon(ref batteryClassGuid, out batteryIcon, out miniIconIndex)
                && batteryIcon != IntPtr.Zero)
            {
                using (Icon icon = Icon.FromHandle(batteryIcon))
                {
                    this.Icon = (Icon)icon.Clone();
                    pictureBox1.Image = icon.ToBitmap();
                }

                DestroyIcon(batteryIcon);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}
