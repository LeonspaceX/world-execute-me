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
    public partial class Timetravel : Form
    {
        public Timetravel()
        {
            InitializeComponent();
        }

        private void Timetravel_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            DateTime originalDate = monthCalendar1.SelectionStart;
            int ticks = 0;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 200;
            t.Tick += (s, ee) =>
            {
                ticks++;
                monthCalendar1.SetDate(DateTime.Today.AddDays(rnd.Next(-1000, 1000)));
                if (ticks >= (1500 / 200))
                {
                    t.Stop();
                    monthCalendar1.SetDate(originalDate); // 恢复原日期
                    Close();
                }
            };
            t.Start();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }
    }
}
