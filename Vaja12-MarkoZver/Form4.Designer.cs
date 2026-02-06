namespace Vaja12_MarkoZver
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.odpriDatDialog = new System.Windows.Forms.OpenFileDialog();
            this.lblDat1 = new System.Windows.Forms.Label();
            this.pathDat1 = new System.Windows.Forms.TextBox();
            this.lblDat2 = new System.Windows.Forms.Label();
            this.pathDat2 = new System.Windows.Forms.TextBox();
            this.odpriDat2 = new System.Windows.Forms.Button();
            this.odpriDat1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.rchTxtBoxDat1 = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.rchTxtBoxDat2 = new System.Windows.Forms.RichTextBox();
            this.btnPrimerjaj = new System.Windows.Forms.Button();
            this.pbtnPocisti = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // odpriDatDialog
            // 
            this.odpriDatDialog.FileName = "openFileDialog1";
            // 
            // lblDat1
            // 
            this.lblDat1.AutoSize = true;
            this.lblDat1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDat1.Location = new System.Drawing.Point(14, 16);
            this.lblDat1.Name = "lblDat1";
            this.lblDat1.Size = new System.Drawing.Size(75, 16);
            this.lblDat1.TabIndex = 0;
            this.lblDat1.Text = "Datoteka 1:";
            this.lblDat1.Click += new System.EventHandler(this.odpriDat1_Click);
            // 
            // pathDat1
            // 
            this.pathDat1.Enabled = false;
            this.pathDat1.Location = new System.Drawing.Point(93, 14);
            this.pathDat1.Name = "pathDat1";
            this.pathDat1.Size = new System.Drawing.Size(536, 20);
            this.pathDat1.TabIndex = 1;
            this.pathDat1.TextChanged += new System.EventHandler(this.preveriPot);
            // 
            // lblDat2
            // 
            this.lblDat2.AutoSize = true;
            this.lblDat2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDat2.Location = new System.Drawing.Point(12, 63);
            this.lblDat2.Name = "lblDat2";
            this.lblDat2.Size = new System.Drawing.Size(75, 16);
            this.lblDat2.TabIndex = 2;
            this.lblDat2.Text = "Datoteka 2:";
            this.lblDat2.Click += new System.EventHandler(this.odpriDat2_Click);
            // 
            // pathDat2
            // 
            this.pathDat2.Enabled = false;
            this.pathDat2.Location = new System.Drawing.Point(93, 60);
            this.pathDat2.Name = "pathDat2";
            this.pathDat2.Size = new System.Drawing.Size(536, 20);
            this.pathDat2.TabIndex = 3;
            this.pathDat2.TextChanged += new System.EventHandler(this.preveriPot);
            // 
            // odpriDat2
            // 
            this.odpriDat2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.odpriDat2.Image = ((System.Drawing.Image)(resources.GetObject("odpriDat2.Image")));
            this.odpriDat2.Location = new System.Drawing.Point(637, 59);
            this.odpriDat2.Name = "odpriDat2";
            this.odpriDat2.Size = new System.Drawing.Size(33, 20);
            this.odpriDat2.TabIndex = 5;
            this.odpriDat2.UseVisualStyleBackColor = true;
            this.odpriDat2.Click += new System.EventHandler(this.odpriDat2_Click);
            // 
            // odpriDat1
            // 
            this.odpriDat1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.odpriDat1.Image = ((System.Drawing.Image)(resources.GetObject("odpriDat1.Image")));
            this.odpriDat1.Location = new System.Drawing.Point(637, 14);
            this.odpriDat1.Name = "odpriDat1";
            this.odpriDat1.Size = new System.Drawing.Size(33, 21);
            this.odpriDat1.TabIndex = 6;
            this.odpriDat1.UseVisualStyleBackColor = true;
            this.odpriDat1.Click += new System.EventHandler(this.odpriDat1_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button3.Location = new System.Drawing.Point(12, 438);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(81, 23);
            this.button3.TabIndex = 7;
            this.button3.Text = "Prekliči";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // rchTxtBoxDat1
            // 
            this.rchTxtBoxDat1.Location = new System.Drawing.Point(12, 122);
            this.rchTxtBoxDat1.Name = "rchTxtBoxDat1";
            this.rchTxtBoxDat1.Size = new System.Drawing.Size(324, 310);
            this.rchTxtBoxDat1.TabIndex = 10;
            this.rchTxtBoxDat1.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(12, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Datoteka 1:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(343, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Datoteka 2:";
            // 
            // rchTxtBoxDat2
            // 
            this.rchTxtBoxDat2.Location = new System.Drawing.Point(346, 122);
            this.rchTxtBoxDat2.Name = "rchTxtBoxDat2";
            this.rchTxtBoxDat2.Size = new System.Drawing.Size(324, 310);
            this.rchTxtBoxDat2.TabIndex = 13;
            this.rchTxtBoxDat2.Text = "";
            // 
            // btnPrimerjaj
            // 
            this.btnPrimerjaj.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnPrimerjaj.Location = new System.Drawing.Point(589, 438);
            this.btnPrimerjaj.Name = "btnPrimerjaj";
            this.btnPrimerjaj.Size = new System.Drawing.Size(81, 23);
            this.btnPrimerjaj.TabIndex = 14;
            this.btnPrimerjaj.Text = "Primerjaj";
            this.btnPrimerjaj.UseVisualStyleBackColor = true;
            this.btnPrimerjaj.Click += new System.EventHandler(this.btnPrimerjaj_Click);
            // 
            // pbtnPocisti
            // 
            this.pbtnPocisti.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.pbtnPocisti.Location = new System.Drawing.Point(299, 438);
            this.pbtnPocisti.Name = "pbtnPocisti";
            this.pbtnPocisti.Size = new System.Drawing.Size(81, 23);
            this.pbtnPocisti.TabIndex = 15;
            this.pbtnPocisti.Text = "Počisti";
            this.pbtnPocisti.UseVisualStyleBackColor = true;
            this.pbtnPocisti.Click += new System.EventHandler(this.pbtnPocisti_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(682, 469);
            this.Controls.Add(this.pbtnPocisti);
            this.Controls.Add(this.btnPrimerjaj);
            this.Controls.Add(this.rchTxtBoxDat2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.rchTxtBoxDat1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.odpriDat1);
            this.Controls.Add(this.odpriDat2);
            this.Controls.Add(this.pathDat2);
            this.Controls.Add(this.lblDat2);
            this.Controls.Add(this.pathDat1);
            this.Controls.Add(this.lblDat1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Primerjava";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog odpriDatDialog;
        private System.Windows.Forms.Label lblDat1;
        private System.Windows.Forms.TextBox pathDat1;
        private System.Windows.Forms.Label lblDat2;
        private System.Windows.Forms.TextBox pathDat2;
        private System.Windows.Forms.Button odpriDat2;
        private System.Windows.Forms.Button odpriDat1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.RichTextBox rchTxtBoxDat1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RichTextBox rchTxtBoxDat2;
        private System.Windows.Forms.Button btnPrimerjaj;
        private System.Windows.Forms.Button pbtnPocisti;
    }
}