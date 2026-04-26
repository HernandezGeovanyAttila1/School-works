using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nobel
{
    internal class Dijak
    {
        public int EvSzam;
        public string Tipus;
        public string Keresztnev;
        public string Vezeteknev;

        // konstruktor

        public Dijak(string fajlSor)
        {
            string[] darabok = fajlSor.Split(';');
            EvSzam = int.Parse(darabok[0]);
            Tipus = darabok[1];
            Keresztnev = darabok[2];
            Vezeteknev = darabok[3];

        }
    }
}
