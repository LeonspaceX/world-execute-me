namespace world_execute_me
{
    partial class MathGraphForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lyricLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lyricLabel.AutoSize = true;
            this.lyricLabel.Font = new System.Drawing.Font("Consolas", 11F);
            this.lyricLabel.ForeColor = System.Drawing.Color.HotPink;
            this.lyricLabel.Location = new System.Drawing.Point(24, 450);
            this.lyricLabel.Name = "lyricLabel";
            this.lyricLabel.Text = "I know the algebraic expression of";
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(640, 500);
            this.Controls.Add(this.lyricLabel);
            this.DoubleBuffered = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MathGraphForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "(x^(2)+y^(2)-1)^(3)-x^(2)y^(3)=0";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lyricLabel;
    }
}
