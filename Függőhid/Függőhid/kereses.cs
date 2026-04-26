using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Függőhid
{
    public partial class Kereses : Form
    {
        private List<Függőhid> hidak;
        private Form1 foForm;

        public Kereses(Form1 form1)
        {
            InitializeComponent();
            foForm = form1;
        }

  
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Form_Loader(object sender, EventArgs e) 
        {
            
        }

        private void kereses_Load(object sender, EventArgs e)
        {
            hidak = foForm.GetHidak();
            foreach (var item in hidak)
            {
                listBox1.Items.Add(item.Nev);
            }
            var orszagok = hidak.Select(h = hidak.Orszag).;

        }

        private void orszag_box_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
