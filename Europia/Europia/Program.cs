using System.Text;

namespace Europia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Europa> lista = new List<Europa>();

            StreamReader sr = new StreamReader("EUcsatlakozas.txt",Encoding.UTF8);
            
            
            while (!sr.EndOfStream)
            {

                string sor = sr.ReadLine();
                string[] darabok = sor.Split(";");
                Europa user = new Europa()
                {
                    Orszag = darabok[0],
                    date = DateTime.Parse(darabok[1]),


                };
                lista.Add(user);

            }
            DateTime dater = new DateTime(2018,01,01);
            int count = 0;

            foreach (var item in lista)
            {
                if (item.date <= dater)
                {
                    count++;
                }
            }
            Console.WriteLine($"feladat 3: {count}");

            DateTime keter = new DateTime(2007,01,01);
            int db = 0;

            foreach (var item in lista)
            {
                if (item.date == keter)
                {
                   db++;
                }
            }
            Console.WriteLine($"enyien voltak 2007ben {db}");

            
            
          DateTime? legk = null;
            foreach (var item in lista)
            {
                if (item.Orszag == "Magyarország")
                {
                    legk = item.date;

                }
                
            }
            Console.WriteLine($"Magyarorszag: {legk}");
            bool van = false;
            DateTime? volte = new DateTime (2007,05,01);
            foreach (var item in lista)
            {
                if (item.date <= volte)
                {
                    van = true;

                }

            }
            Console.WriteLine($"Majus: {van}");
            DateTime? legk2 = null; 
            foreach (var item in lista)
            {
                if (item.date >= )
                {
                    
                }
            }




        }
    }
}
