using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Prozeduren_Aufgabe02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Aufgabe 2
            Schreibe eine Prozedur, die eine integer zahl übergeben bekommt 
            und sie als binärzahl ausgibt.*/
            Console.Write("Geben Sie eine Zahl ein: ");
            int zahl = Convert.ToInt32(Console.ReadLine());
            if (zahl < 256)
                ConvertTobinaer(zahl);
            else
                ConvertTobinaerBig( zahl);
        }
        static void ConvertTobinaer(int zahl)
        {
            int[] bin = new int [8];
            while(zahl > 0)
            {
                for (int i = 0; i < bin.Length; i++)
                {
                    bin[i] = zahl % 2;
                    zahl = zahl / 2;
                }
            }
            Arrayausgabe(bin);

        }
        static void ConvertTobinaerBig(int zahl)
        {
            int[] bin = new int[16];
            while (zahl > 0)
            {
                for (int i = 0; i < bin.Length; i++)
                {
                    bin[i] = zahl % 2;
                    zahl = zahl / 2;
                }
            }
            Arrayausgabe(bin);

        }
        static void Arrayausgabe(int[] array)
        {
            //kann man leichter mit reverse umgekehrt ausgaben.
            //Array.Reverse(array);
            for (int i = array.Length - 1; i >=0; i--)
            {
                Console.Write($"{array[i]}");
            }
        }
    }
}
