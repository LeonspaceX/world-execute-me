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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            for (int i = 5; i <= 100; i += 5)
            {
                progressBar1.Value = i;
                await Task.Delay(20);
            }
            label1.Text = "Complete!";
            await Task.Delay(300);
            Close();
        }
    }
}
