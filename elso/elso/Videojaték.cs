using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elso
{
    internal class Videojaték
    {
        public string nev {get;set;}
        public int    megjelenesEve {get;set;}
        public string muFaj {get;set;}
        public bool   felnottekAjánlott {get;set;}
        public string jatektipus {get;set;}
        public string kiado {get;set;}
        public double ar { get; set; }

        public Videojaték(
            string Nev,
            int    MegjelenesEve,
            string MuFaj,
            bool   FelnottekAjánlott,
            string Jatektipus,
            string Kiado,
            double Ar
            ) 
        {
            Nev = nev;
            MegjelenesEve =megjelenesEve ;
            MuFaj = muFaj ;
            FelnottekAjánlott =felnottekAjánlott ;
            Jatektipus = jatektipus;
            Kiado = kiado;
            Ar = ar;
        }
        public void Videogameadats() 
        {
            Console.WriteLine(this.nev);
            Console.WriteLine(this.megjelenesEve);
            Console.WriteLine(this.muFaj);
            Console.WriteLine(this.felnottekAjánlott);
            Console.WriteLine(this.jatektipus);
            Console.WriteLine(this.kiado);
            Console.WriteLine(this.ar);
        }
        



    }
}
