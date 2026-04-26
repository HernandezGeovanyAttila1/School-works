using System;

class Program
{
    static void Main()
    {
        ////1.
        //int szam;
        //do
        //{
        //    Console.Write("Adj meg egy negatív egész számot: ");
        //    szam = int.Parse(Console.ReadLine());
        //}
        //while (szam >= 0);

        //Console.WriteLine("Köszönöm!");

        //// 2.
        //double szam2;
        //do
        //{
        //    Console.Write("Adj meg egy pozitív lebegőpontos számot: ");
        //    szam2 = double.Parse(Console.ReadLine());
        //}
        //while (szam2 <= 0);
        //Console.WriteLine($"Elfogadva: {szam2}\n");

        //// 3.
        //string szoveg3;
        //do
        //{
        //    Console.Write("Adj meg egy nem üres sztringet: ");
        //    szoveg3 = Console.ReadLine();
        //}
        //while (string.IsNullOrEmpty(szoveg3));
        //Console.WriteLine($"Elfogadva: {szoveg3}\n");

        //// 4. 
        //int szam4;
        //do
        //{
        //    Console.Write("Adj meg egy páros számot: ");
        //    szam4 = int.Parse(Console.ReadLine());
        //}
        //while (szam4 % 2 != 0);
        //Console.WriteLine($"Elfogadva: {szam4}\n");

        //// 5.
        //int szam5;
        //do
        //{
        //    Console.Write("Adj meg egy pozitív páratlan számot: ");
        //    szam5 = int.Parse(Console.ReadLine());
        //}
        //while (szam5 <= 0 || szam5 % 2 == 0);
        //Console.WriteLine($"Elfogadva: {szam5}\n");

        //// 6. 
        //int szam6;
        //do
        //{
        //    Console.Write("Adj meg egy 3-mal osztható, 100-nál kisebb számot: ");
        //    szam6 = int.Parse(Console.ReadLine());
        //}
        //while (szam6 % 3 != 0 || szam6 >= 100);
        //Console.WriteLine($"Elfogadva: {szam6}\n");

        //// 7.
        //int szam7;
        //do
        //{
        //    Console.Write("Adj meg egy 200 és 300 közötti számot, ami nem osztható 5-tel: ");
        //    szam7 = int.Parse(Console.ReadLine());
        //}
        //while (szam7 < 200 || szam7 > 300 || szam7 % 5 == 0);
        //Console.WriteLine($"Elfogadva: {szam7}\n");

        //// 8.
        //string szoveg8;
        //do
        //{
        //    Console.Write("Adj meg egy legalább 5 hosszú sztringet: ");
        //    szoveg8 = Console.ReadLine();
        //}
        //while (szoveg8.Length < 5);
        //Console.WriteLine($"Elfogadva: {szoveg8}\n");

        ////9.
        //string szoveg9;

        //do
        //{
        //    Console.Write("Adj meg egy sztringet, amelynek hossza páros és legalább 4: ");
        //    szoveg9 = Console.ReadLine();
        //}
        //while (szoveg9.Length < 4 || szoveg9.Length % 2 != 0);

        //Console.WriteLine($"Elfogadva: {szoveg9}");

        //10.

        //string szoveg10;
        //int x;

        //do
        //{
        //    Console.Write("Adj meg egy pozitív egész számot (x): ");
        //    x = int.Parse(Console.ReadLine());
        //} while (x <= 0);
        //do
        //{
        //    Console.Write("Adj meg egy mondatot: ");
        //    szoveg10 = (Console.ReadLine());
        //}
        //while (szoveg10.Length < x);
        //Console.WriteLine($"Elfogadva! A megadott sztring: \"{szoveg10}\" (hossza: {szoveg10.Length})");
        //12
        //int x, szam;


        //do
        //{
        //    Console.Write("Adj meg egy pozitív egész számot (x): ");
        //    x = int.Parse(Console.ReadLine());
        //}
        //while (x <= 0);


        //do
        //{
        //    Console.Write($"Adj meg egy számot, ami osztható {x}-szel: ");
        //    szam = int.Parse(Console.ReadLine());
        //}
        //while (szam % x != 0);

        //Console.WriteLine($"Elfogadva! {szam} osztható {x}-szel.");
        //12
        //    int x, y, szam;

        //    
        //    do
        //    {
        //        Console.Write("Adj meg egy negatív egész számot (x): ");
        //        x = int.Parse(Console.ReadLine());
        //    }
        //    while (x >= 0);


        //    do
        //    {
        //        Console.Write("Adj meg egy pozitív egész számot (y): ");
        //        y = int.Parse(Console.ReadLine());
        //    }
        //    while (y <= 0);


        //    do
        //    {
        //        Console.Write($"Adj meg egy számot, ami az [{x}, {y}] intervallumba esik: ");
        //        szam = int.Parse(Console.ReadLine());
        //    }
        //    while (szam < x || szam > y);

        //    Console.WriteLine($"Elfogadva! {szam} valóban az [{x}, {y}] intervallumban van.");
        //13.
        //string s1;
        //string s2;
        //do
        //{
        //    Console.Write($"Adj egy szöveget:");
        //    s1 = (Console.ReadLine()); 
        //}
        //while (string.IsNullOrEmpty(s1));
        //do
        //{
        //    Console.Write($"Adj egy szöveget:");
        //    s2 = (Console.ReadLine());
        //}
        //while (s2.Length <= s1.Length);

        //Console.WriteLine($"Elfogadva! A megadott második sztring hosszabb ({s2.Length}) mint az első ({s1.Length}).");

        //14.
        //double szam1 , szam2;


        //Console.Write("Adj meg egy lebegőpontos számot (x): ");
        //szam1 = double.Parse(Console.ReadLine());


        //do
        //{
        //    Console.Write($"Adj meg egy másik lebegőpontos számot (y), hogy |{szam1} - y|: ");
        //    szam2 = double.Parse(Console.ReadLine());
        //}
        //while (Math.Abs(szam1 - szam2) < 1);

        //Console.WriteLine($"Elfogadva! |{szam1} - {szam2}| = {Math.Abs(szam1 - szam2)}");

        //15

        int x, y;
        string szoveg;

        
        do
        {
            Console.Write("Adj meg egy nemnegatív egész számot (x): ");
            x = int.Parse(Console.ReadLine());
        }
        while (x < 0);

       
        do
        {
            Console.Write($"Adj meg egy egész számot (y), ami nagyobb, mint {x}: ");
            y = int.Parse(Console.ReadLine());
        }
        while (y <= x);

      
        do
        {
            Console.Write($"Adj meg egy sztringet, melynek hossza az [{x}, {y}] intervallumba esik: ");
            szoveg = Console.ReadLine();
        }
        while (szoveg.Length < x || szoveg.Length > y);

        Console.WriteLine($"Elfogadva! A megadott sztring hossza {szoveg.Length}, ami az [{x}, {y}] intervallumban van.");

    }
}
    
