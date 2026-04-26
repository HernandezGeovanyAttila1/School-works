using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menhely
{
    internal class Adatok
    {
       public int azonosito { get; set; }
            public string nev { get; set; }
            public string fajta { get; set; }
            public int eletkor { get; set; }
            public DateTime utolso_orvosi_ellenorzes { get; set; }
            public DateTime befogadas_datuma { get; set; } 
            public string kep_url { get; set; }
    }
}
