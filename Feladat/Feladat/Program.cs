using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    public class Eredmeny
    {
        public string tazon;
        public int ev;
        public bool emelt;
        public int irasbeli;
        public int szobeli;
    }

    static void Main(string[] args)
    {
        string fajlNev = "eredmenyek.csv";
       

        List<Eredmeny> eredmenyekLista = Beolvas(fajlNev);
       

        Kiir(eredmenyekLista, 2025);

     
    }

    static List<Eredmeny> Beolvas(string fajlNev)
    {
        var lista = new List<Eredmeny>();
        var sorok = File.ReadAllLines(fajlNev);

        for (int i = 1; i < sorok.Length; i++)
        {
            var adatok = sorok[i].Split(';');

            lista.Add(new Eredmeny
            {
                tazon = adatok[0],
                ev = int.Parse(adatok[1]),
                emelt = adatok[2] == "emelt",
                irasbeli = int.Parse(adatok[3]),
                szobeli = int.Parse(adatok[4])
            });
        }
        return lista;
    }

    static bool Atment(Eredmeny e) => (double)(e.irasbeli + e.szobeli) / 150 * 100 >= 25.0;

    static void Kiir(List<Eredmeny> eredmenyek, int keresettEv)
    {
        Console.WriteLine($"{keresettEv}-ös év vizsgaeredményei:)");

        foreach (var diak in eredmenyek)
        {
            if (diak.ev == keresettEv)
            {
                Console.WriteLine($"{diak.tazon}: {(Atment(diak) ? "MEGFELELT" : "NEM FELELT MEG")}");
            }
        }
    }
}
