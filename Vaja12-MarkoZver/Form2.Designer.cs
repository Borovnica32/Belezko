namespace Vaja12_MarkoZver
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.txtIsci = new System.Windows.Forms.TextBox();
            this.lblIsci = new System.Windows.Forms.Label();
            this.btnIsci = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtIsci
            // 
            this.txtIsci.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.txtIsci.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtIsci.Location = new System.Drawing.Point(74, 12);
            this.txtIsci.Name = "txtIsci";
            this.txtIsci.Size = new System.Drawing.Size(268, 31);
            this.txtIsci.TabIndex = 0;
            // 
            // lblIsci
            // 
            this.lblIsci.AutoSize = true;
            this.lblIsci.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblIsci.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblIsci.Location = new System.Drawing.Point(12, 15);
            this.lblIsci.Name = "lblIsci";
            this.lblIsci.Size = new System.Drawing.Size(56, 25);
            this.lblIsci.TabIndex = 1;
            this.lblIsci.Text = "Išči: ";
            // 
            // btnIsci
            // 
            this.btnIsci.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnIsci.Location = new System.Drawing.Point(348, 11);
            this.btnIsci.Name = "btnIsci";
            this.btnIsci.Size = new System.Drawing.Size(100, 32);
            this.btnIsci.TabIndex = 2;
            this.btnIsci.Text = "Išči";
            this.btnIsci.UseVisualStyleBackColor = true;
            this.btnIsci.Click += new System.EventHandler(this.btnIsci_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(476, 61);
            this.Controls.Add(this.btnIsci);
            this.Controls.Add(this.lblIsci);
            this.Controls.Add(this.txtIsci);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Išči";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIsci;
        private System.Windows.Forms.Label lblIsci;
        private System.Windows.Forms.Button btnIsci;
    }
}