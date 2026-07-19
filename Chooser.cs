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
    public partial class Chooser : Form
    {
        private readonly List<(string emoji, string option, string action, double start, double end)> lyricsData = new List<(string, string, string, double, double)>
        {
            ("🍆", "eggplant", "NUTRIENTS", 74.04, 77.57),
            ("🍅", "tomato", "ANTIOXIDANTS", 77.57, 81.53),
            ("🐱", "tabby cat", "ENJOYMENT", 81.35, 85.07),
            ("👑", "only god", "EXISTENCE", 85.07, 88.58)
        };

        public Chooser()
        {
            InitializeComponent();
            // 添加选项到 ComboBox
            foreach (var item in lyricsData)
            {
                if (!comboBoxOptions.Items.Contains(item.option))
                    comboBoxOptions.Items.Add(item.option);
            }

            Controls.Add(labelEmoji);
            Controls.Add(comboBoxOptions);
            Controls.Add(buttonAction);
        }

        private async void Chooser_Load(object sender, EventArgs e)
        {
            UpdateUI(0);
            await Task.Delay(3530);

            UpdateUI(1);
            await Task.Delay(3780);

            UpdateUI(2);
            await Task.Delay(3720);

            UpdateUI(3);
            await Task.Delay(2850);
            Close();
        }

        private void UpdateUI(int index)
        {
            var item = lyricsData[index];
            labelEmoji.Text = item.emoji;

            // 设置ComboBox选中项
            if (comboBoxOptions.Items.Contains(item.option))
                comboBoxOptions.SelectedItem = item.option;
            else if (comboBoxOptions.Items.Count > 0)
                comboBoxOptions.SelectedIndex = 0;

            buttonAction.Text = item.action;
        }

        private void labelEmoji_Click(object sender, EventArgs e)
        {

        }
    }
}
