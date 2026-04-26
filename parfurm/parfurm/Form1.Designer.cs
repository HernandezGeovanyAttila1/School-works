namespace parfurm
{
    partial class Form1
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
            this.allat = new System.Windows.Forms.RadioButton();
            this.fellet = new System.Windows.Forms.RadioButton();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Kilep = new System.Windows.Forms.Button();
            this.Unixes = new System.Windows.Forms.CheckBox();
            this.parfum = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // allat
            // 
            this.allat.AutoSize = true;
            this.allat.Location = new System.Drawing.Point(22, 13);
            this.allat.Name = "allat";
            this.allat.Size = new System.Drawing.Size(108, 20);
            this.allat.TabIndex = 0;
            this.allat.Text = "100 Euro allat";
            this.allat.UseVisualStyleBackColor = true;
            this.allat.CheckedChanged += new System.EventHandler(this.allat_CheckedChanged);
            // 
            // fellet
            // 
            this.fellet.AutoSize = true;
            this.fellet.Location = new System.Drawing.Point(157, 13);
            this.fellet.Name = "fellet";
            this.fellet.Size = new System.Drawing.Size(111, 20);
            this.fellet.TabIndex = 1;
            this.fellet.Text = "100 Euro fellet";
            this.fellet.UseVisualStyleBackColor = true;
            this.fellet.CheckedChanged += new System.EventHandler(this.fellet_CheckedChanged);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(12, 69);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(254, 276);
            this.listBox1.TabIndex = 2;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // Kilep
            // 
            this.Kilep.Location = new System.Drawing.Point(22, 383);
            this.Kilep.Name = "Kilep";
            this.Kilep.Size = new System.Drawing.Size(129, 23);
            this.Kilep.TabIndex = 3;
            this.Kilep.Text = "Kilépés";
            this.Kilep.UseVisualStyleBackColor = true;
            this.Kilep.Click += new System.EventHandler(this.Kilep_Click);
            // 
            // Unixes
            // 
            this.Unixes.AutoSize = true;
            this.Unixes.Location = new System.Drawing.Point(366, 386);
            this.Unixes.Name = "Unixes";
            this.Unixes.Size = new System.Drawing.Size(99, 20);
            this.Unixes.TabIndex = 4;
            this.Unixes.Text = "Uniszex illat";
            this.Unixes.UseVisualStyleBackColor = true;
            this.Unixes.CheckedChanged += new System.EventHandler(this.Unixes_CheckedChanged);
            // 
            // parfum
            // 
            this.parfum.Location = new System.Drawing.Point(510, 386);
            this.parfum.Name = "parfum";
            this.parfum.Size = new System.Drawing.Size(137, 23);
            this.parfum.TabIndex = 5;
            this.parfum.Text = "Illat a parmfümről";
            this.parfum.UseVisualStyleBackColor = true;
            this.parfum.Click += new System.EventHandler(this.parfum_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.ImageLocation = "";
            this.pictureBox1.Location = new System.Drawing.Point(342, 52);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(253, 276);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(682, 448);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.parfum);
            this.Controls.Add(this.Unixes);
            this.Controls.Add(this.Kilep);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.fellet);
            this.Controls.Add(this.allat);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton allat;
        private System.Windows.Forms.RadioButton fellet;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button Kilep;
        private System.Windows.Forms.CheckBox Unixes;
        private System.Windows.Forms.Button parfum;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

