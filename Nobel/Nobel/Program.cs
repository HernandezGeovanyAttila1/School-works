using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
namespace Nobel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("nobel.csv");
            string fejlec = sr.ReadLine();
            List<Dijak> lista = new List<Dijak>();
            string tipus = String.Empty;
            string irodalommi = String.Empty;
            string béke = String.Empty;
            while (!sr.EndOfStream)
            {
                lista.Add(new Dijak(sr.ReadLine()));
            }
            foreach (var item in lista)
            {
                if (item.Keresztnev == "Arthur B." && item.Keresztnev == "McDonald") 
                {
                    tipus = item.Tipus;
                }
                Console.WriteLine($"3"+ tipus);

                if (item.Tipus == "irodalmi" && item.EvSzam == 2017)
                {
                  irodalommi = item.Keresztnev + " ";
                }
                Console.WriteLine($"4" + irodalommi);
                if (item.Tipus == "béke" && item.EvSzam <= 1990)
                {
                    irodalommi = item.Keresztnev + " ";
                }

            }
            foreach (var item in lista)
            {
                if (item.Tipus == "béke" && item.EvSzam >= 1990 && item.Vezeteknev.Equals(String.Empty))
                {
                    Console.WriteLine($"{item.EvSzam}: {item.Keresztnev}");
                }
            }
            foreach (var item in lista)
            {
                if (item.Vezeteknev.Contains("Curie"))
                {
                    Console.WriteLine(item.Keresztnev,item.Keresztnev,item.Vezeteknev,item.Tipus);
                }
            }
            Dictionary<string,int>statisztika = new Dictionary<string,int>();
            foreach (var item in lista)
            {
                if (statisztika.ContainsKey(item.Tipus))
                {
                    statisztika[item.Tipus]++;
                }
                else
                {
                    statisztika[item.Tipus] = 1;
                }
            }
            foreach (var stat in statisztika)
            {
                Console.WriteLine($"\t {stat.Key}-{stat.Value}");
            }
            //int[] statistika = new int[0];

            //foreach (var item in lista)
            //{
            //    switch (item.Tipus) 
            //    {
            //        case "fizikai": statistika[0]++;break;
            //        case "kémiai": statistika[1]++; break;
            //        case "orvosi": statistika[2]++; break;
            //        case "irodalmi": statistika[3]++; break;
            //        case "béke": statistika[4]++; break;
            //        case "közgazdaságtani": statistika[5]++; break;
            //    }
            //}
            StreamWriter sw = new StreamWriter("orvosi.txt",false,encoding: Encoding.UTF8);
            foreach (var item in lista.OrderBy(orvosi =>orvosi.EvSzam))
            {
                if (item.Tipus == "orvosi") 
                {
                    sw.WriteLine($"{item.EvSzam},{item.Keresztnev},{item.Vezeteknev}");
                }
            }
            sw.Close();
        }
    }
}
