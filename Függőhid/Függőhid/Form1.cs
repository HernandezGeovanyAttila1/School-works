using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Függőhid
{
    public partial class Form1 : Form
    {
        private List<Függőhid> hidak;

        public Form1()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void klipepesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       

        private void Függöhid_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("fuggohidak.csv");
            string fejlec = sr.ReadLine();
           
            
            int index = 0;

            while (!sr.EndOfStream)
            {

                hidak.Add(new Függőhid(sr.ReadLine()));
                lista.Items.Add(hidak[index].Nev);
                index++;
            }
            
        }

        private void lista_SelectedIndexChanged(object sender, EventArgs e)
        {
            string kivalasztot = lista.SelectedItem.ToString();
            foreach (var item in hidak)
            {
                if (item.Nev.Contains(kivalasztot))
                {
                    hely_text.Text = item.Hely;
                    orszag_text.Text = item.Orsszag;
                    hossz_text.Text = item.Hossz.ToString();
                    ev_text.Text =item.AtadasEv.ToString();
                }
            }
            // MessageBox.Show(kivalasztot);
        }

        private void elöt_CheckedChanged(object sender, EventArgs e)
        {
            int osszeg = 0;
            lista.Items.Clear();
            foreach (var item in hidak)
            {
                if (item.AtadasEv < 2000)
                {
                    lista.Items.Add(item.Nev);
                    osszeg++;

                }
            }
            Hidak_szama.Text = osszeg.ToString();
        }

        private void ban_CheckedChanged(object sender, EventArgs e)
        {
            lista.Items.Clear();
            int osszeg = 0;
            foreach (var item in hidak)
            {
                if (item.AtadasEv >= 2000)
                {
                    lista.Items.Add(item.Nev);
                    osszeg++;
                }
            }
            Hidak_szama.Text = osszeg.ToString();
        }

        private void keresesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form kereses = new Kereses(this);
            kereses.FormClosed += Kereses_FormClosed;
            kereses.ShowDialog();

        }

        private void Kereses_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }
        public List<Függőhid> GetHidak() 
        {
            return hidak;
        }
    }
}
