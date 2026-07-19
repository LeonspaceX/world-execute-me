using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace world_execute_me
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Any(argument => string.Equals(argument, "--trapped", StringComparison.OrdinalIgnoreCase)))
            {
                Application.Run(new TrappedForm());
                return;
            }

            bool firstConfirmation = MessageBox.Show(
                "请注意，此程序会修改设备MBR，请务必在完全隔离、安全的虚拟机中运行哦\n如果你确定自己在做什么，请点击“是”继续，否则请点击“否”以便跳过破坏性操作~\n",
                "world.execute(me);",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
            bool AgreeDistructive = firstConfirmation && MessageBox.Show(
                "你确定嘛？",
                "world.execute(me);",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
            Application.Run(new Form1(AgreeDistructive));
        }
    }
}
