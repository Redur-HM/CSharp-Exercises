using System.Security.Cryptography.X509Certificates;

namespace Prozeduren_Aufgabe03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Aufgabe 3
            Schreibe eine Funktion, die eine integer zahl entgegennimmt 
            und sie als binärzahl als String zurückgibt.
            */
            Console.Write("Geb eine Zahl ein: ");
            int zahl = Convert.ToInt32(Console.ReadLine());

            string wort = ConTobinaer(zahl);
            Console.WriteLine(wort);
            Console.ReadKey();
        }
        static String ConTobinaer(int zahl)
        {

            string bin = "";
            while (zahl > 0)
            {
                int rest = 0;
                rest = zahl % 2;
                zahl = zahl / 2;
                bin = rest + bin;
            }
            return bin;
        }
    }
}
