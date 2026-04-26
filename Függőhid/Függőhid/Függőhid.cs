using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Függőhid
{
    internal class Függőhid
    {
        public int Helyezes { get; set; }
        public string Nev { get; set; }
        public string Hely { get; set; }
        public string Orsszag { get; set; }
        public int Hossz { get; set; }
        public int AtadasEv { get; set; }

        public Függőhid(string fajsor) 
        {
            string[] adatok = fajsor.Split('\t');
            Helyezes = int.Parse(adatok[0]);
            Nev = adatok[1];
            Hely = adatok[2];
            Orsszag = adatok[3];
            Hossz = int.Parse(adatok[4]);
            AtadasEv = int.Parse(adatok[5]);
        }

    }
}
