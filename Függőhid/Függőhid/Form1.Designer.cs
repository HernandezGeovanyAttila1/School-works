namespace Függőhid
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
            this.lista = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.keresesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.klipepesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupbox = new System.Windows.Forms.GroupBox();
            this.szam = new System.Windows.Forms.Label();
            this.Hidak_szama = new System.Windows.Forms.TextBox();
            this.ban = new System.Windows.Forms.RadioButton();
            this.elöt = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.hely_text = new System.Windows.Forms.TextBox();
            this.orszag_text = new System.Windows.Forms.TextBox();
            this.hossz_text = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.ev_text = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.groupbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // lista
            // 
            this.lista.FormattingEnabled = true;
            this.lista.ItemHeight = 16;
            this.lista.Location = new System.Drawing.Point(65, 60);
            this.lista.Name = "lista";
            this.lista.Size = new System.Drawing.Size(239, 356);
            this.lista.TabIndex = 0;
            this.lista.SelectedIndexChanged += new System.EventHandler(this.lista_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.keresesToolStripMenuItem,
            this.klipepesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(903, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // keresesToolStripMenuItem
            // 
            this.keresesToolStripMenuItem.Name = "keresesToolStripMenuItem";
            this.keresesToolStripMenuItem.Size = new System.Drawing.Size(71, 24);
            this.keresesToolStripMenuItem.Text = "kereses";
            this.keresesToolStripMenuItem.Click += new System.EventHandler(this.keresesToolStripMenuItem_Click);
            // 
            // klipepesToolStripMenuItem
            // 
            this.klipepesToolStripMenuItem.Name = "klipepesToolStripMenuItem";
            this.klipepesToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.klipepesToolStripMenuItem.Text = "Klipepes";
            this.klipepesToolStripMenuItem.Click += new System.EventHandler(this.klipepesToolStripMenuItem_Click);
            // 
            // groupbox
            // 
            this.groupbox.Controls.Add(this.szam);
            this.groupbox.Controls.Add(this.Hidak_szama);
            this.groupbox.Controls.Add(this.ban);
            this.groupbox.Controls.Add(this.elöt);
            this.groupbox.Location = new System.Drawing.Point(65, 432);
            this.groupbox.Name = "groupbox";
            this.groupbox.Size = new System.Drawing.Size(200, 131);
            this.groupbox.TabIndex = 2;
            this.groupbox.TabStop = false;
            this.groupbox.Text = "Hidak száma";
            // 
            // szam
            // 
            this.szam.AutoSize = true;
            this.szam.Location = new System.Drawing.Point(124, 91);
            this.szam.Name = "szam";
            this.szam.Size = new System.Drawing.Size(44, 16);
            this.szam.TabIndex = 3;
            this.szam.Text = "label1";
            // 
            // Hidak_szama
            // 
            this.Hidak_szama.Location = new System.Drawing.Point(7, 88);
            this.Hidak_szama.Name = "Hidak_szama";
            this.Hidak_szama.ReadOnly = true;
            this.Hidak_szama.Size = new System.Drawing.Size(100, 22);
            this.Hidak_szama.TabIndex = 2;
            // 
            // ban
            // 
            this.ban.AutoSize = true;
            this.ban.Location = new System.Drawing.Point(7, 49);
            this.ban.Name = "ban";
            this.ban.Size = new System.Drawing.Size(140, 20);
            this.ban.TabIndex = 1;
            this.ban.TabStop = true;
            this.ban.Text = "2000ben vagy ütán";
            this.ban.UseVisualStyleBackColor = true;
            this.ban.CheckedChanged += new System.EventHandler(this.ban_CheckedChanged);
            // 
            // elöt
            // 
            this.elöt.AutoSize = true;
            this.elöt.Location = new System.Drawing.Point(7, 22);
            this.elöt.Name = "elöt";
            this.elöt.Size = new System.Drawing.Size(116, 20);
            this.elöt.TabIndex = 0;
            this.elöt.TabStop = true;
            this.elöt.Text = "2000 elött épült";
            this.elöt.UseVisualStyleBackColor = true;
            this.elöt.CheckedChanged += new System.EventHandler(this.elöt_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(349, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Hely";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(352, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ország";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(352, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Hoszz";
            // 
            // hely_text
            // 
            this.hely_text.Location = new System.Drawing.Point(445, 60);
            this.hely_text.Name = "hely_text";
            this.hely_text.Size = new System.Drawing.Size(100, 22);
            this.hely_text.TabIndex = 6;
            // 
            // orszag_text
            // 
            this.orszag_text.Location = new System.Drawing.Point(445, 103);
            this.orszag_text.Name = "orszag_text";
            this.orszag_text.Size = new System.Drawing.Size(100, 22);
            this.orszag_text.TabIndex = 7;
            // 
            // hossz_text
            // 
            this.hossz_text.Location = new System.Drawing.Point(445, 160);
            this.hossz_text.Name = "hossz_text";
            this.hossz_text.Size = new System.Drawing.Size(100, 22);
            this.hossz_text.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(352, 303);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(152, 52);
            this.button1.TabIndex = 9;
            this.button1.Text = "Kilepes";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(352, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Év";
            // 
            // ev_text
            // 
            this.ev_text.Location = new System.Drawing.Point(445, 208);
            this.ev_text.Name = "ev_text";
            this.ev_text.Size = new System.Drawing.Size(100, 22);
            this.ev_text.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(903, 575);
            this.Controls.Add(this.ev_text);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.hossz_text);
            this.Controls.Add(this.orszag_text);
            this.Controls.Add(this.hely_text);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupbox);
            this.Controls.Add(this.lista);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Függöhid_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupbox.ResumeLayout(false);
            this.groupbox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lista;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem keresesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem klipepesToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupbox;
        private System.Windows.Forms.RadioButton ban;
        private System.Windows.Forms.RadioButton elöt;
        private System.Windows.Forms.Label szam;
        private System.Windows.Forms.TextBox Hidak_szama;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox hely_text;
        private System.Windows.Forms.TextBox orszag_text;
        private System.Windows.Forms.TextBox hossz_text;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox ev_text;
    }
}

