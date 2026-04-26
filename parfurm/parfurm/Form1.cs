using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace parfurm
{
    public partial class Form1 : Form
    {
        private List<Parfum> parfumok = new List<Parfum>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Kilep_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("parfumok.txt");
            string fejlec = sr.ReadLine();
          
            while (!sr.EndOfStream)
            {

                parfumok.Add(new Parfum(sr.ReadLine()));
                
               
            }
            foreach (var item in parfumok)
            {
                listBox1.Items.Add(item.Név);
            }





        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {            
          Unixes.Checked = false;

          string kivalasztott = listBox1.SelectedItem.ToString();
            foreach (var item in parfumok)
            {
                if (item.Név == kivalasztott)
                {
                    pictureBox1.ImageLocation = item.Képlink;
                    if (item.Uniszex)
                    {
                        Unixes.Checked = true;
                    }
                }
              
                //if (item.Uniszex)
                //{
                //    Unixes.Checked = true;
                //}
            }
           

        }

        private void allat_CheckedChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in parfumok)
            {
                if (item.Ár < 100)
                {
                    listBox1.Items.Add(item.Név);
                    

                }
            }
            
        }

        private void fellet_CheckedChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in parfumok)
            {
                if (item.Ár > 100)
                {
                    listBox1.Items.Add(item.Név);


                }
            }
        }

        private void Unixes_CheckedChanged(object sender, EventArgs e)
        {
            
          
        }

        private void parfum_Click(object sender, EventArgs e)
        {
            int szam = 0;
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Nincs kiválasztva parfüm");
                return;
            }
            string kivalasztott = listBox1.SelectedItem.ToString();
            
            foreach (var item in parfumok)
            {
                if (item.Név == kivalasztott)
                {
                    szam = (int)(item.Ár * 387);

                    MessageBox.Show($"Azonnosito: {item.ID} \n" +
                        $"Ár forintba{szam.ToString()}Ft \n" +
                        $" Tartalom: {item.Ürtartalom}Ml \n" +
                        $" Kiknek ajánlott: {item.Nem}" +
                        $" \n Tipus: {item.Tipus}");
                }
                


            }
        }
    } 
}
