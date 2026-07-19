using System;
using System.Windows.Forms;

namespace world_execute_me
{
    public partial class NumberForm : Form
    {
        private static NumberForm activeForm;

        public NumberForm()
        {
            InitializeComponent();
            activeForm = this;
        }

        public static void CheckNumber(int index)
        {
            if (activeForm == null || activeForm.IsDisposed || index < 0 || index >= activeForm.numberCheckBoxes.Length)
            {
                return;
            }

            activeForm.numberCheckBoxes[index].Checked = true;
            activeForm.Text = new string('*', index + 1);
        }

        public static void CloseActive()
        {
            if (activeForm != null && !activeForm.IsDisposed)
            {
                activeForm.Close();
            }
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
