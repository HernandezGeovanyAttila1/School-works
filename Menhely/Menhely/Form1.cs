using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Menhely
{
    public partial class Form1 : Form
    {
        List<Adatok> lista = new List<Adatok>();

        public Form1()
        {
            InitializeComponent();
            List<Adatok> lista = new List<Adatok>();

            StreamReader sr = new StreamReader("menhely.txt", Encoding.UTF8);
            string fejlec = sr.ReadLine();

            while (!sr.EndOfStream)
            {

                string sor = sr.ReadLine();
                string[] darabok = sor.Split(';');
                Adatok user = new Adatok()
                {
                    azonosito = int.Parse(darabok[0]),
                    nev = darabok[1],
                    fajta = darabok[2],
                    eletkor = int.Parse(darabok[3]),
                    utolso_orvosi_ellenorzes = DateTime.Parse(darabok[4]),
                    befogadas_datuma = DateTime.Parse(darabok[5]),
                    kep_url = darabok[6]

                };
                lista.Add(user);
                


            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void read_Click(object sender, EventArgs e)
        {
            

            StreamReader sr = new StreamReader("menhely.txt", Encoding.UTF8);
            string fejlec = sr.ReadLine();

            while (!sr.EndOfStream)
            {

                string sor = sr.ReadLine();
                string[] darabok = sor.Split(';');
                Adatok user = new Adatok()
                {
                    azonosito = int.Parse(darabok[0]),
                    nev = darabok[1],
                    fajta = darabok[2],
                    eletkor = int.Parse(darabok[3]),
                    utolso_orvosi_ellenorzes = DateTime.Parse(darabok[4]),
                    befogadas_datuma = DateTime.Parse(darabok[5]),
                    kep_url = darabok[6]

                };
                lista.Add(user);
                listBox1.Items.Add(user.nev);
                faj.Items.Add(user.fajta);
                dateTimePicker1.Value = user.befogadas_datuma;
                dateTimePicker2.Value = user.utolso_orvosi_ellenorzes;



            }
        }

        private void informations_Click(object sender, EventArgs e)
        {
            string selectedName = listBox1.SelectedItem.ToString();
            var elso = lista[0];
            foreach (var item in lista)
            {
                if (item.nev == selectedName)
                {
                    pictureBox1.ImageLocation = item.kep_url;
                    elso = item;
                }
            }
            MessageBox.Show($"Név: {elso.nev}\nFajta: {elso.fajta}\nÉletkor: {elso.eletkor}.év\nUtolso orvosi ellenőrzés: {elso.utolso_orvosi_ellenorzes:yyyy.MM.dd}\n");

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          
            
        
        }

        private void faj_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            
        }

        private void befogadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void eddig_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void search_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in lista)
            {
                if (item.befogadas_datuma.ToString("yyyy.MM.dd").Contains(dateTimePicker1.Text))
                {
                    listBox1.Items.Add(item.nev);
                }




                else if (item.utolso_orvosi_ellenorzes.ToString("yyyy.MM.dd").Contains(dateTimePicker2.Text))
                {
                    listBox1.Items.Add(item.nev);
                }

                else 
                
                {
                MessageBox.Show("Nincs ilyen adat!");   
                }
            }
            foreach (var item in lista)
            {
                if (item.fajta.ToLower().Contains(faj.Text.ToLower()))
                {
                    listBox1.Items.Add(item.nev);
                }


                else if (item.nev.ToLower().Contains(textBox1.Text.ToLower()))
                {
                    listBox1.Items.Add(item.nev);
                }


                




                else if (item.fajta.ToLower().Contains(faj.Text.ToLower()))
                {
                    listBox1.Items.Add(item.nev);
                }

                

            }
        }
    }
}