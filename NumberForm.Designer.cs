namespace world_execute_me
{
    partial class NumberForm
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
            this.einCheckBox = new System.Windows.Forms.CheckBox();
            this.dosCheckBox = new System.Windows.Forms.CheckBox();
            this.troisCheckBox = new System.Windows.Forms.CheckBox();
            this.neCheckBox = new System.Windows.Forms.CheckBox();
            this.femCheckBox = new System.Windows.Forms.CheckBox();
            this.liuCheckBox = new System.Windows.Forms.CheckBox();
            this.numberCheckBoxes = new System.Windows.Forms.CheckBox[] {
                this.einCheckBox,
                this.dosCheckBox,
                this.troisCheckBox,
                this.neCheckBox,
                this.femCheckBox,
                this.liuCheckBox
            };
            this.SuspendLayout();
            // 
            // einCheckBox
            // 
            this.einCheckBox.AutoSize = true;
            this.einCheckBox.Font = new System.Drawing.Font("Consolas", 14F);
            this.einCheckBox.Location = new System.Drawing.Point(38, 26);
            this.einCheckBox.Name = "einCheckBox";
            this.einCheckBox.Size = new System.Drawing.Size(83, 32);
            this.einCheckBox.TabIndex = 0;
            this.einCheckBox.Text = "EIN";
            this.einCheckBox.UseVisualStyleBackColor = true;
            // 
            // dosCheckBox
            // 
            this.dosCheckBox.AutoSize = true;
            this.dosCheckBox.Font = new System.Drawing.Font("Consolas", 14F);
            this.dosCheckBox.Location = new System.Drawing.Point(38, 68);
            this.dosCheckBox.Name = "dosCheckBox";
            this.dosCheckBox.Size = new System.Drawing.Size(83, 32);
            this.dosCheckBox.TabIndex = 1;
            this.dosCheckBox.Text = "DOS";
            this.dosCheckBox.UseVisualStyleBackColor = true;
            // 
            // troisCheckBox
            // 
            this.troisCheckBox.AutoSize = true;
            this.troisCheckBox.Font = new System.Drawing.Font("Consolas", 14F);
            this.troisCheckBox.Location = new System.Drawing.Point(38, 110);
            this.troisCheckBox.Name = "troisCheckBox";
            this.troisCheckBox.Size = new System.Drawing.Size(109, 32);
            this.troisCheckBox.TabIndex = 2;
            this.troisCheckBox.Text = "TROIS";
            this.troisCheckBox.UseVisualStyleBackColor = true;
            // 
            // neCheckBox
            // 
            this.neCheckBox.AutoSize = true;
            this.neCheckBox.Font = new System.Drawing.Font("Consolas", 14F);
            this.neCheckBox.Location = new System.Drawing.Point(38, 152);
            this.neCheckBox.Name = "neCheckBox";
            this.neCheckBox.Size = new System.Drawing.Size(70, 32);
            this.neCheckBox.TabIndex = 3;
            this.neCheckBox.Text = "NE";
            this.neCheckBox.UseVisualStyleBackColor = true;
            // 
            // femCheckBox
            // 
            this.femCheckBox.AutoSize = true;
            this.femCheckBox.Font = new System.Drawing.Font("Consolas", 14F);
            this.femCheckBox.Location = new System.Drawing.Point(38, 194);
            this.femCheckBox.Name = "femCheckBox";
            this.femCheckBox.Size = new System.Drawing.Size(83, 32);
            this.femCheckBox.TabIndex = 4;
            this.femCheckBox.Text = "FEM";
            this.femCheckBox.UseVisualStyleBackColor = true;
            // 
            // liuCheckBox
            // 
            this.liuCheckBox.AutoSize = true;
            this.liuCheckBox.Font = new System.Drawing.Font("Consolas", 14F);
            this.liuCheckBox.Location = new System.Drawing.Point(38, 236);
            this.liuCheckBox.Name = "liuCheckBox";
            this.liuCheckBox.Size = new System.Drawing.Size(83, 32);
            this.liuCheckBox.TabIndex = 5;
            this.liuCheckBox.Text = "LIU";
            this.liuCheckBox.UseVisualStyleBackColor = true;
            // 
            // NumberForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(240, 294);
            this.Controls.Add(this.liuCheckBox);
            this.Controls.Add(this.femCheckBox);
            this.Controls.Add(this.neCheckBox);
            this.Controls.Add(this.troisCheckBox);
            this.Controls.Add(this.dosCheckBox);
            this.Controls.Add(this.einCheckBox);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NumberForm";
            this.Text = "";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.CheckBox einCheckBox;
        private System.Windows.Forms.CheckBox dosCheckBox;
        private System.Windows.Forms.CheckBox troisCheckBox;
        private System.Windows.Forms.CheckBox neCheckBox;
        private System.Windows.Forms.CheckBox femCheckBox;
        private System.Windows.Forms.CheckBox liuCheckBox;
        private System.Windows.Forms.CheckBox[] numberCheckBoxes;
    }
}
