namespace world_execute_me
{
    partial class Chooser
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelEmoji;
        private System.Windows.Forms.Label labelIfIm;
        private System.Windows.Forms.ComboBox comboBoxOptions;
        private System.Windows.Forms.Button buttonAction;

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
            this.labelEmoji = new System.Windows.Forms.Label();
            this.labelIfIm = new System.Windows.Forms.Label();
            this.comboBoxOptions = new System.Windows.Forms.ComboBox();
            this.buttonAction = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelEmoji
            // 
            this.labelEmoji.AutoSize = true;
            this.labelEmoji.Font = new System.Drawing.Font("Segoe UI Emoji", 48F);
            this.labelEmoji.Location = new System.Drawing.Point(20, 57);
            this.labelEmoji.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelEmoji.Name = "labelEmoji";
            this.labelEmoji.Size = new System.Drawing.Size(310, 213);
            this.labelEmoji.TabIndex = 0;
            this.labelEmoji.Text = "🍆";
            this.labelEmoji.Click += new System.EventHandler(this.labelEmoji_Click);
            // 
            // labelIfIm
            // 
            this.labelIfIm.AutoSize = true;
            this.labelIfIm.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.labelIfIm.Location = new System.Drawing.Point(233, 36);
            this.labelIfIm.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelIfIm.Name = "labelIfIm";
            this.labelIfIm.Size = new System.Drawing.Size(285, 81);
            this.labelIfIm.TabIndex = 1;
            this.labelIfIm.Text = "If I\'m a(n)";
            // 
            // comboBoxOptions
            // 
            this.comboBoxOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxOptions.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.comboBoxOptions.FormattingEnabled = true;
            this.comboBoxOptions.Items.AddRange(new object[] {
            "eggplant",
            "tomato",
            "tabby cat",
            "only god"});
            this.comboBoxOptions.Location = new System.Drawing.Point(528, 41);
            this.comboBoxOptions.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.comboBoxOptions.Name = "comboBoxOptions";
            this.comboBoxOptions.Size = new System.Drawing.Size(297, 79);
            this.comboBoxOptions.TabIndex = 2;
            // 
            // buttonAction
            // 
            this.buttonAction.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.buttonAction.Location = new System.Drawing.Point(292, 163);
            this.buttonAction.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.buttonAction.Name = "buttonAction";
            this.buttonAction.Size = new System.Drawing.Size(533, 107);
            this.buttonAction.TabIndex = 3;
            this.buttonAction.Text = "NUTRIENTS";
            this.buttonAction.UseVisualStyleBackColor = true;
            // 
            // Chooser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(930, 348);
            this.Controls.Add(this.buttonAction);
            this.Controls.Add(this.comboBoxOptions);
            this.Controls.Add(this.labelIfIm);
            this.Controls.Add(this.labelEmoji);
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Chooser";
            this.Text = "Lyrics Display";
            this.Load += new System.EventHandler(this.Chooser_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}