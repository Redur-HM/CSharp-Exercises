namespace Prozeduren_Aufgabe01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Aufgabe 1
            Schreiben sie eine Prozedur, die einen Integer Array in einer Zeile ausgibt, 
            jeder zahl eine breite von 4 Ziffern gibt, sie mit Bindestrichen voneinander trennt 
            und am Ende einen Zeilenumbruch macht.
            */

            int[] array = { 1, 2, 3, 4, 5, 9, 19, 33, 5678, 9, 04, 12112, 44, 6 };
            Arrayausgabe(array);
            //Arrayausgabe(new int[] { 1, 2, 3, 4, 5 }); geht auch.
        }
        static void Arrayausgabe(int[] array)
        {
            //beste und schnellste Ausgabe der Arrays 
            //Console.WriteLine(string.Join(" - ", array));
            //Console.WriteLine(string.Join(", ", zahlen.Select(x => $"{x,4}"))); mit mind 4 Ziffern.


            //Die Standardlösung für Anfänger
            //for (int i = 0; i < array.Length; i++)
            //{
            //    if (i == array.Length - 1)
            //    {
            //        Console.Write($"{array[i],4}");
            //    }
            //    else
            //    {
            //        Console.Write($"{array[i],4}" + "-");
            //    }
            //}
            // ohne IF
            for (int i = 0; i < array.Length-1; i++)
            {
                    Console.Write($"{array[i],4}-" );
            }
            Console.Write($"{array[array.Length-1],4}" );
        }
    }
}
