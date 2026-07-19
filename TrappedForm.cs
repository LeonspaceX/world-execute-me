using System;
using System.Diagnostics;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace world_execute_me
{
    public class TrappedForm : Form
    {
        private const string TrappedPipeName = "world-execute-me-trapped";
        private readonly ManualResetEvent titleUpdated = new ManualResetEvent(false);

        public TrappedForm()
        {
            ClientSize = new System.Drawing.Size(520, 320);
            Text = "Though you are free";
            StartPosition = FormStartPosition.CenterScreen;
            Load += TrappedForm_Load;
        }

        private async void TrappedForm_Load(object sender, EventArgs e)
        {
            await Task.Run(() => WaitForFreezeSignal());
        }

        private bool WaitForFreezeSignal()
        {
            try
            {
                using (NamedPipeServerStream server = new NamedPipeServerStream(TrappedPipeName, PipeDirection.InOut, 1))
                {
                    server.WaitForConnection();
                    if (server.ReadByte() != 1)
                    {
                        return false;
                    }

                    BeginInvoke(new Action(FreezeWindow));
                    titleUpdated.WaitOne();
                    server.WriteByte(1);
                    server.Flush();
                    return true;
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to receive trapped signal: " + exception.Message);
                return false;
            }
        }

        private void FreezeWindow()
        {
            Text = "I am trapped in LO-O-OVE";
            Refresh();
            titleUpdated.Set();
            Thread.Sleep(Timeout.Infinite);
        }
    }
}
