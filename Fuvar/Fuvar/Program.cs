using System.Buffers.Text;
using System.IO;
using System.Text;
using System.Linq;
// EZT ÍRJUK ODA!
namespace Fuvar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Fuvar> lista = new List<Fuvar>();
            StreamReader sr = new StreamReader("fuvar.csv");
            string fejlec = sr.ReadLine(); // az első sort beolvassuk mert az a fejléc
            while(!sr.EndOfStream)
            {
                string sor = sr.ReadLine(); // egy fájl sor beolvasása
                string[] darabok = sor.Split(";"); // elmentjük egy tömbbe a szét választott adatokat
                Fuvar fuvar = new Fuvar() { 
                    Azonosito = int.Parse(darabok[0]),
                    Indulas = DateTime.Parse(darabok[1]),
                    Idotartam = int.Parse(darabok[2]),
                    Tavolsag = double.Parse(darabok[3]),
                    VitelDij = double.Parse(darabok[4]),
                    Borravalo = double.Parse(darabok[5]),
                    FizetesMod = (FizetesMod)Enum.Parse(typeof(FizetesMod), darabok[6])
                }; 
                lista.Add(fuvar);
                //lista.Add();
            }
            Console.WriteLine($"3. feladat: {lista.Count} fuvar");

            // 4. feladat
            int hanyFuvar = 0;
            double osszeg = 0;
            foreach (var fuvar in lista) {
                if (fuvar.Azonosito == 6185)
                {
                    osszeg += fuvar.VitelDij;
                    hanyFuvar++;
                }
            }
            Console.WriteLine($"4. feladat: {hanyFuvar} fuvar alatt: {osszeg}$");

            int[] fizetesModok = new int[5];
            foreach (var fizetes in lista) 
            {
                int index = Convert.ToInt32(fizetes.FizetesMod);
                fizetesModok[index]++;
            }
            int i = 0;
            foreach (var fizetesMod in Enum.GetValues(typeof(FizetesMod)))
            {
                Console.WriteLine($"\t{fizetesMod}:{fizetesModok[i ]}");
            }
           
            double osssz = 0;
            foreach (var merfold in lista)
            {
                osssz =osssz + merfold.Tavolsag;
            }
            double km = osssz * 1.6;
            Console.WriteLine($"{km}");

            var elso = lista[0];
       
            Console.WriteLine(elso.Idotartam);
            for (int ind = 1; ind < lista.Count; ind++)
            {
                if (elso.Idotartam < lista[ind].Idotartam)
                {
                elso = lista[ind];    
                }
            }

            Console.WriteLine(elso.Idotartam);
            Console.WriteLine(elso.Azonosito);
            Console.WriteLine(elso.Tavolsag);
            Console.WriteLine(elso.VitelDij);



            StreamWriter sw = new StreamWriter("hibak.txt",true,encoding:UTF8Encoding.UTF8);
            foreach (var item in lista order)
            {
                if (item.Idotartam > 0 && item.VitelDij > 0 && item.Tavolsag.Equals(0))
                {
                    sw.WriteLine($"{item.Azonosito};{item.Indulas};{item.Tavolsag};{item.VitelDij};{item.Borravalo}");
                }
            }
            sw.Close();

            Console.ReadKey();
        }
    }
}