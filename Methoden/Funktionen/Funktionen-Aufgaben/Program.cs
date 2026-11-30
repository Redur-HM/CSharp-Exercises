using System.Security.Cryptography;

namespace Funktionen_Aufgaben
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             1.) Schreiben sie eine Funktion, die Pfund in Kilo umrechnet.
                1lbs = 0,453592kg ODER 1 kg = 2,20462lbs */
            Console.Write("Geben Sie ein gewicht in pfund ein: ");
            double gewicht = Convert.ToDouble(Console.ReadLine());
            Console.Write($"Das Gewicht in Kilogramm entspricht: {Aufgabe01(gewicht):F4} Kg.");


            /*    
             2.) Schreiben sie eine Funktion, die Pfund Sterling in Euro umrechnet.
               1 GBP = 1,19 EUR  */
            decimal GBP = 1;
            Console.WriteLine("\n");
            Console.Write($"Der Betrag in Euro: {Aufgabe02(GBP):F2} Euro");


            /*     
             3.) Schreiben sie eine Funktion, die Fahrenheit in Celsius umrechnet. 
                (Fahrenheit - 32) * 5 / 9 = Celius
                Beispiel: 100°F = 37,778°C  */
            double fahrenheit = 100;
            Console.WriteLine("\n");
            Console.Write($"Die Temperatur in Celsius beträgt: {Aufgabe03(fahrenheit):F3}° C.");


            /*    
             4.) Schreiben sie eine Funktion die Celsius in Fahrenheit umrechnet. 
                Celsius * 9 / 5 + 32 = Fahrenheit
	            Beispiel: 100°C = 212°F  */
            double cels = 100;
            Console.WriteLine("\n");
            Console.Write($"Die Temperatur in Celsius beträgt: {Aufgabe04(cels):F2}° C.");


            /*
             5.) Schreiben sie eine Prozedur, die einen Wert, Wechselkurs 
            und Name der Zielwährung entgegennimmt und diese auf der Konsole ausgibt
             */
            Console.WriteLine(string.Concat(Enumerable.Repeat("\n", 2)));
            Console.Write("Geben Sie den Wert ein: ");
            double wert = Convert.ToDouble(Console.ReadLine());

            Console.Write("Geben Sie den Wechselkurs ein: ");
            double Wechselkurs = Convert.ToDouble(Console.ReadLine());

            Console.Write("Geben Sie den Name der Zielwährung ein: ");
            string Zielwährung = Console.ReadLine();

            Aufgabe05(wert, Wechselkurs, Zielwährung);

            /*
            6.) Schreiben sie eine Funktion, die über die Größe und das Gewicht den BMI berechnet.
            BMI = Gewicht (in kg) / Größe (in m) ²
            */
            Console.WriteLine("Um BMI zu berechnen, geben Sie das Gewicht in Kg ein:");
            double gew = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Und geben Sie auch die Größe in Quadratmetern ein:");
            double gross = Convert.ToDouble(Console.ReadLine());
            double bmi = Aufgabe06(gew, gross);

            Console.WriteLine($"Der BMI beträgt: {bmi} kg/m^2");


            /*
             7.) Schreiben sie eine Prozedur, die anhand ihres BMIs eine Gewichtskategorie ausgibt 
            (z.B. „Untergewicht“ unter 18.5, „Normalgewicht“ 18.5-24.9, „Übergewicht“ 25.0-29.9, …)
             */
            Aufgabe07(bmi);

        }
        static double Aufgabe01(double zahl)
        {

            double kilo = zahl / 2.20462;
            return kilo;
            //kurzer
            //return zahl / 2.20462;

        }
        static decimal Aufgabe02( decimal zahl)
        {
            return zahl * 1.19m;
        }
        static double Aufgabe03(double zahl)
        {
            //kurz
            //return (zahl - 32) * 5 / 9;
            double cels = (zahl-32) * 5 / 9;
            return cels;
        }
        static double Aufgabe04(double zahl)
        {
            double Fahrenheit = (zahl * 9 / 5) + 32;
            return Fahrenheit;
        }
        static void Aufgabe05(double a, double b, string c)
        {
            Console.WriteLine($"Der Wert:{a}\nDer Wechselkurs: {b}\nDer Name der Zielwährung: {c}");
        }
        static double Aufgabe06(double a, double b)
        {
            Double BMI = a /b;
            return BMI;
        }
        static void Aufgabe07(double a)
        {
            if(a < 18.5)
                Console.WriteLine("„Untergewicht“");
            else if (a>=18.5 || a <= 24.9)
                Console.WriteLine("„Normalgewicht“");
            else if (a > 24.9 || a <= 29.9)
                Console.WriteLine("„Übergewicht“");
            else
                Console.WriteLine("Keine Ahnung Mann!!");
        }
        
    }
}
