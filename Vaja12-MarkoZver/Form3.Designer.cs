namespace Vaja12_MarkoZver
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIskanoBesedilo = new System.Windows.Forms.TextBox();
            this.txtZamenjajBesedilo = new System.Windows.Forms.TextBox();
            this.btnNajdiBesede = new System.Windows.Forms.Button();
            this.btnZamenjaj = new System.Windows.Forms.Button();
            this.btnZamenjajVse = new System.Windows.Forms.Button();
            this.btnPreklici = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Najdi:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(12, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Zamanjaj z:";
            // 
            // txtIskanoBesedilo
            // 
            this.txtIskanoBesedilo.Location = new System.Drawing.Point(106, 10);
            this.txtIskanoBesedilo.Name = "txtIskanoBesedilo";
            this.txtIskanoBesedilo.Size = new System.Drawing.Size(159, 20);
            this.txtIskanoBesedilo.TabIndex = 2;
            this.txtIskanoBesedilo.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtZamenjajBesedilo
            // 
            this.txtZamenjajBesedilo.Location = new System.Drawing.Point(106, 36);
            this.txtZamenjajBesedilo.Name = "txtZamenjajBesedilo";
            this.txtZamenjajBesedilo.Size = new System.Drawing.Size(159, 20);
            this.txtZamenjajBesedilo.TabIndex = 3;
            // 
            // btnNajdiBesede
            // 
            this.btnNajdiBesede.Location = new System.Drawing.Point(271, 7);
            this.btnNajdiBesede.Name = "btnNajdiBesede";
            this.btnNajdiBesede.Size = new System.Drawing.Size(96, 23);
            this.btnNajdiBesede.TabIndex = 4;
            this.btnNajdiBesede.Text = "Najdi besede";
            this.btnNajdiBesede.UseVisualStyleBackColor = true;
            this.btnNajdiBesede.Click += new System.EventHandler(this.btnNajdiBesede_Click);
            // 
            // btnZamenjaj
            // 
            this.btnZamenjaj.Location = new System.Drawing.Point(271, 36);
            this.btnZamenjaj.Name = "btnZamenjaj";
            this.btnZamenjaj.Size = new System.Drawing.Size(96, 23);
            this.btnZamenjaj.TabIndex = 5;
            this.btnZamenjaj.Text = "Zamanjaj";
            this.btnZamenjaj.UseVisualStyleBackColor = true;
            this.btnZamenjaj.Click += new System.EventHandler(this.btnZamenjaj_Click);
            // 
            // btnZamenjajVse
            // 
            this.btnZamenjajVse.Location = new System.Drawing.Point(271, 65);
            this.btnZamenjajVse.Name = "btnZamenjajVse";
            this.btnZamenjajVse.Size = new System.Drawing.Size(96, 23);
            this.btnZamenjajVse.TabIndex = 6;
            this.btnZamenjajVse.Text = "Zamanjaj vse";
            this.btnZamenjajVse.UseVisualStyleBackColor = true;
            this.btnZamenjajVse.Click += new System.EventHandler(this.btnZamenjajVse_Click);
            // 
            // btnPreklici
            // 
            this.btnPreklici.Location = new System.Drawing.Point(169, 65);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Size = new System.Drawing.Size(96, 23);
            this.btnPreklici.TabIndex = 7;
            this.btnPreklici.Text = "Prekliči";
            this.btnPreklici.UseVisualStyleBackColor = true;
            this.btnPreklici.Click += new System.EventHandler(this.btnPreklici_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(379, 98);
            this.Controls.Add(this.btnPreklici);
            this.Controls.Add(this.btnZamenjajVse);
            this.Controls.Add(this.btnZamenjaj);
            this.Controls.Add(this.btnNajdiBesede);
            this.Controls.Add(this.txtZamenjajBesedilo);
            this.Controls.Add(this.txtIskanoBesedilo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zamanjava";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIskanoBesedilo;
        private System.Windows.Forms.TextBox txtZamenjajBesedilo;
        private System.Windows.Forms.Button btnNajdiBesede;
        private System.Windows.Forms.Button btnZamenjaj;
        private System.Windows.Forms.Button btnZamenjajVse;
        private System.Windows.Forms.Button btnPreklici;
    }
}