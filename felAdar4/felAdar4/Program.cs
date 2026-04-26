using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Érettségi Eredmények Statisztika");
        Console.WriteLine("Adja meg a pontszámokat! (Kilépés: -1)");



        List<int> pontszamok = new List<int>();
        int beolvasottPont;

        do
        {
            Console.Write("Adja meg a pontszámot: ");


            beolvasottPont = int.Parse(Console.ReadLine());

            if (beolvasottPont == -1)
            {
                break;
            }
            int veglegesPont = beolvasottPont;
            if (beolvasottPont > 150)
            {
                veglegesPont = 150;
            }

            if (beolvasottPont > 0)
            {
                pontszamok.Add(veglegesPont);


            }





   

        } while (true);



        if (pontszamok.Count > 0)
        {

            Console.WriteLine($"2.eredmények száma: {pontszamok.Count} db");


            if (pontszamok.Contains(150))
            {
                Console.WriteLine("3. Van olyan tanuló, aki maximális pontszámot szerzett.");
            }
            else
            {
                Console.WriteLine("3. Nincs olyan tanuló, aki maximális pontszámot szerzett.");
            }


            double atlag = pontszamok.Average();
            int kerekitettAtlag = (int)Math.Round(atlag);
            Console.WriteLine($"4. Az átlagpontszám: {kerekitettAtlag}");


            int minimumPont = pontszamok.Min();
            Console.WriteLine($"5. A legrosszabb tanuló pontszáma: {minimumPont}");
        }
        else
        {
            Console.WriteLine("Nem történt semmi.");
        }


    }
}
