using System.Security.Cryptography.X509Certificates;

namespace Prozeduren_Aufgabe04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Aufgabe 4
            Schreibe eine Funktion die eine integer Zahl entgegennimmt und einen Integer Array 
            mit der länge der übergebenen Zahl erstellt und ihn mir Zufallszahlen befüllt 
            um ihn dann zurück zu geben.
             */
            Console.Write("Geben Sie die Länge von Array ein: ");
            int lang = Convert.ToInt32(Console.ReadLine());
            //ZufallArrayohnezuruck(lang);

            int[] lotto = ZufallArray(lang);
            Console.WriteLine(string.Join(", ", lotto));
            
        }
        static int[] ZufallArray(int zahl)
        {
            int[] array = new int[zahl];

            //Random red = new Random();
            //array[i] = red.Next(0, 10); „Shared“ ist jedoch moderner und kürzer.

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Random.Shared.Next(0, 50);
            }
            return array;

        }
        static void ZufallArrayohnezuruck(int zahl)
        {
            int[] array = new int[zahl];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Random.Shared.Next(0, 10);
                Console.Write(array[i] + " ");
            }

        }
    }
}
