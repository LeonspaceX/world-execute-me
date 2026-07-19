namespace world_execute_me
{
    partial class LoveQuiz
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
            this.questionNumberLabel = new System.Windows.Forms.Label();
            this.questionLabel = new System.Windows.Forms.Label();
            this.optionARadioButton = new System.Windows.Forms.RadioButton();
            this.optionBRadioButton = new System.Windows.Forms.RadioButton();
            this.feedbackLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.questionNumberLabel.AutoSize = true;
            this.questionNumberLabel.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.questionNumberLabel.Location = new System.Drawing.Point(28, 22);
            this.questionNumberLabel.Name = "questionNumberLabel";
            this.questionNumberLabel.Size = new System.Drawing.Size(0, 26);
            this.questionLabel.AutoSize = true;
            this.questionLabel.Font = new System.Drawing.Font("Consolas", 14F);
            this.questionLabel.Location = new System.Drawing.Point(28, 65);
            this.questionLabel.Name = "questionLabel";
            this.questionLabel.Size = new System.Drawing.Size(0, 32);
            this.optionARadioButton.AutoSize = true;
            this.optionARadioButton.Font = new System.Drawing.Font("Consolas", 12F);
            this.optionARadioButton.Location = new System.Drawing.Point(33, 120);
            this.optionARadioButton.Name = "optionARadioButton";
            this.optionARadioButton.Size = new System.Drawing.Size(14, 13);
            this.optionARadioButton.UseVisualStyleBackColor = true;
            this.optionBRadioButton.AutoSize = true;
            this.optionBRadioButton.Font = new System.Drawing.Font("Consolas", 12F);
            this.optionBRadioButton.Location = new System.Drawing.Point(33, 165);
            this.optionBRadioButton.Name = "optionBRadioButton";
            this.optionBRadioButton.Size = new System.Drawing.Size(14, 13);
            this.optionBRadioButton.UseVisualStyleBackColor = true;
            this.feedbackLabel.AutoSize = true;
            this.feedbackLabel.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.feedbackLabel.Location = new System.Drawing.Point(28, 220);
            this.feedbackLabel.Name = "feedbackLabel";
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 280);
            this.Controls.Add(this.feedbackLabel);
            this.Controls.Add(this.optionBRadioButton);
            this.Controls.Add(this.optionARadioButton);
            this.Controls.Add(this.questionLabel);
            this.Controls.Add(this.questionNumberLabel);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoveQuiz";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LOVEQUIZ";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label questionNumberLabel;
        private System.Windows.Forms.Label questionLabel;
        private System.Windows.Forms.RadioButton optionARadioButton;
        private System.Windows.Forms.RadioButton optionBRadioButton;
        private System.Windows.Forms.Label feedbackLabel;
    }
}
