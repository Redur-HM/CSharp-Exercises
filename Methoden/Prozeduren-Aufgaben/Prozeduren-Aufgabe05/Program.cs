namespace Prozeduren_Aufgabe05
{
    internal class Program
    {
        static int[] aufgabe05( int a, int b , int c)
        {
            int[] array = new int[a];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Random.Shared.Next(c, b+1);
                Console.Write(array[i] + " ");
            }
            return array;
        }
        static void Main(string[] args)
        {
            /*
             Aufgabe 5
            Erweitern sie die Funktion von Aufgabe 4 so, dass die Funktion auch einen max und 
            einen min wert entgegen nimmt und diese beiden zahlen den minimalen zufallswert 
            und den maximal vorkommenden zufallswert darstellen
             */
            Console.WriteLine("Geben Sie die Länge von Array ein: ");
            int lange = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Geben Sie den maximalen zufallswert von Array ein: ");
            int max = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Geben Sie den minimalen zufallswert von Array ein: ");
            int min= Convert.ToInt32(Console.ReadLine());
            int[] array =aufgabe05(lange, max, min);
            foreach ( var z in array)
            {
                Console.Write(z + " ");
            }
            ////andere ähnliche Übungen
            //Console.Write("Geben Sie die Länge von Array ein: ");
            //int lang = Convert.ToInt32(Console.ReadLine());
            //ZufallArrayohnezuruck(lang);
        }
        static void ZufallArrayohnezuruck(int zahl)
        {
            int[] array = new int[zahl];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Random.Shared.Next(0, 100);
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine($"Der größte Wert in der Array: " + maxwert(array));
            Console.WriteLine($"Der kleinste Wert in der Array: " + minwert(array));
        }
        static int maxwert(int[] array)
        {
            int max = array[0];
            for(int i = 0; i< array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }
            return max;
        }
        static int minwert(int[] array)
        {
            int min = array[0];
            for (int j = 0; j < array.Length; j++)
            {
                if ( array[j] < min)
                    { min = array[j]; }
            }
            return min;
        }
    }
}
