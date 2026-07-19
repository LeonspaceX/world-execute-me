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
    public partial class Switch : Form
    {
        private async void Print_Lyrics(string s, double start_time, double stop_time)
        {
            Text = "";
            int l = s.Length;
            int num = (int)((stop_time - start_time) * 1000 / l);
            for (int i = 0; i < l; i++)
            {
                this.Text += (s[i].ToString());
                await Task.Delay(num);
            }
        }
        private async void Print_Lyrics2(string s, double start_time, double stop_time)
        {
            radioButton1.Text = "";
            int l = s.Length;
            int num = (int)((stop_time - start_time) * 1000 / l);
            for (int i = 0; i < l; i++)
            {
                radioButton1.Text += (s[i].ToString());
                await Task.Delay(num);
            }
        }
        private async void Print_Lyrics3(string s, double start_time, double stop_time)
        {
            radioButton2.Text = "";
            int l = s.Length;
            int num = (int)((stop_time - start_time) * 1000 / l);
            for (int i = 0; i < l; i++)
            {
                radioButton2.Text += (s[i].ToString());
                await Task.Delay(num);
            }
        }
        public Switch()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private async void Switch_Load(object sender, EventArgs e)
        {
            await Task.Delay(100);
            radioButton1.Text = "F ♀";
            radioButton2.Text = "M ♂";
            Print_Lyrics("Switch my gender", 88.58, 90.19);
            await Task.Delay(1610);
            radioButton1.Checked = true;
            await Task.Delay(1000);
            radioButton1.Checked = false;
            radioButton2.Checked = true;
            await Task.Delay(600);
            radioButton2.Checked = false;
            radioButton1.Text = "AM 🕗";
            radioButton2.Text = "PM 🕣";
            Print_Lyrics("And then do whatever",92.01,93.95);
            await Task.Delay(1940);
            radioButton1.Checked = true;
            await Task.Delay(1000);
            radioButton1.Checked = false;
            radioButton2.Checked = true;
            await Task.Delay(600);
            radioButton2.Checked = false;
            radioButton1.Text = "S ⛓️";
            radioButton2.Text = "M 🐇";
            Print_Lyrics("Oh switch my role", 95.46, 97.73);
            await Task.Delay(2270);
            radioButton1.Checked = true;
            await Task.Delay(1000);
            radioButton1.Checked = false;
            radioButton2.Checked = true;
            await Task.Delay(600);
            radioButton2.Checked = false;
            this.Text = "[Undefined]";
            Print_Lyrics2("So we can enter", 99.34, 101.47);
            await Task.Delay(2130);
            Print_Lyrics3("The trance the trance", 101.47, 102.22);
            await Task.Delay(1000);
            Close();
        }
    }
}
