internal class Programs
{
    private static void Main(string[] argd)
    {
        Console.WriteLine("Hello, World!");
        int szam = 1;
        float lebegopontosszam = 1.234F;
        double tizedes = 6.7;
        byte kissSzam = 255;
        string szoveg = $"szam = {szam}";
        int[] kedvencsszamok = new int[6] {13,67,25,117,256,420 };
        int sum = 0 ;
        double atlag = 0;

        foreach (int osz in kedvencsszamok) {
            sum += osz;
        }

    }

}
