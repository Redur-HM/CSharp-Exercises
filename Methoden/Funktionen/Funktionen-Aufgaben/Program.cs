using System.Security.Cryptography;

namespace Funktionen_Aufgaben
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welche Aufgabe möchten Sie ausführen? schreib 1, 2, 3, 4, 5, 6, 7, 8 , 9 ,10 ");
            int aufgabe = Convert.ToInt32(Console.ReadLine());
            if (aufgabe == 1)
            {
                /*
                    1.) Schreiben sie eine Funktion, die Pfund in Kilo umrechnet.
                    1lbs = 0,453592kg ODER 1 kg = 2,20462lbs */
                Console.Write("Geben Sie ein gewicht in pfund ein: ");
                double gewicht = Convert.ToDouble(Console.ReadLine());
                Console.Write($"Das Gewicht in Kilogramm entspricht: {Aufgabe01(gewicht):F4} Kg.");
            }
            else if (aufgabe == 2)
            {
                /*    
                    2.) Schreiben sie eine Funktion, die Pfund Sterling in Euro umrechnet.
                    1 GBP = 1,19 EUR  */
                decimal GBP = 1;
                Console.Write($"Der Betrag in Euro: {Aufgabe02(GBP):F2} Euro");
            }
            else if (aufgabe == 3)
            {
                /*     
                    3.) Schreiben sie eine Funktion, die Fahrenheit in Celsius umrechnet. 
                    (Fahrenheit - 32) * 5 / 9 = Celius
                    Beispiel: 100°F = 37,778°C  */
                double fahrenheit = 100;
                Console.Write($"Die Temperatur in Celsius beträgt: {Aufgabe03(fahrenheit):F3}° C.");
                
            }
            else if (aufgabe == 4)
            {
                /*    
                    4.) Schreiben sie eine Funktion die Celsius in Fahrenheit umrechnet. 
                    Celsius * 9 / 5 + 32 = Fahrenheit
                    Beispiel: 100°C = 212°F  */
                double cels = 100;
                Console.WriteLine("\n");
                Console.Write($"Die Temperatur in Celsius beträgt: {Aufgabe04(cels):F2}° C.");
            }
            else if (aufgabe == 5)
            {
                /*
                    5.) Schreiben sie eine Prozedur, die einen Wert, Wechselkurs 
                und Name der Zielwährung entgegennimmt und diese auf der Konsole ausgibt
                    */
                //Console.WriteLine(string.Concat(Enumerable.Repeat("\n", 2)));
                Console.Write("Geben Sie den Wert ein: ");
                decimal wert = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Geben Sie den Wechselkurs ein: ");
                decimal Wechselkurs = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Geben Sie den Name der Zielwährung ein: ");
                string Zielwährung = Console.ReadLine();

                Aufgabe05(wert, Wechselkurs, Zielwährung);
            }
            else if (aufgabe == 6)
            {
                /*
                6.) Schreiben sie eine Funktion, die über die Größe und das Gewicht den BMI berechnet.
                BMI = Gewicht (in kg) / Größe (in m) ²
                */
                Console.WriteLine("Um BMI zu berechnen, geben Sie das Gewicht in Kg ein:");
                double gew = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Und geben Sie auch die Größe in Metern ein:");
                double gross = Convert.ToDouble(Console.ReadLine());
                double bmi = Aufgabe06(gew, gross);
                Console.WriteLine($"Der BMI beträgt: {bmi} kg/m^2");
            }
            else if (aufgabe == 7)
            {
                /*
                 7.) Schreiben sie eine Prozedur, die anhand ihres BMIs eine Gewichtskategorie ausgibt 
                (z.B. „Untergewicht“ unter 18.5, „Normalgewicht“ 18.5-24.9, „Übergewicht“ 25.0-29.9, …)
                 */
                Console.WriteLine("Um BMI zu berechnen, geben Sie das Gewicht in Kg ein:");
                double gew = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Und geben Sie auch die Größe in Quadratmetern ein:");
                double gross = Convert.ToDouble(Console.ReadLine());
                double bmi = Aufgabe06(gew, gross);
                Aufgabe07(bmi);
            }
            else if (aufgabe == 8)
            {
                /*
                 8.)Schreiben sie eine Funktion, die einen Array von Strings entgegennimmt 
                  und einen zufälligen Wert aus dem Array ausgibt*/
                string[] worte = { "Hallo", "Wie gehts?", "Mir gehts gut", "Und dir?" };
                Console.WriteLine($"Zufälliger Wert: {Aufgabe08(worte)}");
            }
            else if (aufgabe == 9)
            {
                /* 
                9.) Schreiben sie einen Namensgenerator, einer Prozedur, die aus einer Liste von Vornamen 
                zufällig einen auswählt und aus einer Nachnamensliste einen zufälligen auswählt 
                und sie auf der Konsole ausgibt. */
                string[] vornamen = { "Noah", "Ameel", "Ozan", "Ahmad", "Red", "Oliver", "Iryna", "Sara", "Sabine" };
                string[] nachnamen = { "Mohamad", "Alkon", "Ayd", "HM", "Yerm", "Kag", "Haji", "Bendoud", "Müller" };

                Aufgabe09(vornamen, nachnamen);
                }
            else if (aufgabe == 10)
            {
                /*
                10.) Ergänzen sie den Namensgenerator, sodass jeder Zehnte einen Adelstitel bekommt.*/
                string[] vornamen = { "Noah", "Ameel", "Ozan", "Ahmad", "Red", "Oliver", "Iryna", "Sara", "Sabine" };
                string[] nachnamen = { "Mohamad", "Alkon", "Ayd", "HM", "Yerm", "Kag", "Haji", "Bendoud", "Müller" };
                string[] titel = { "Graf", "Herzog", "Voigt", "König", "Baron", "Kaiser", "Freiherr" };

                Aufgabe10(vornamen, nachnamen, titel);
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe. Bitte wählen Sie eine Zahl zwischen 1 und 10.");
            }
            Console.ReadKey();

        }
        static double Aufgabe01(double zahl)
        {

            double kilo = zahl / 2.20462;
            return kilo;
            //kurzer
            //return zahl / 2.20462;

        }
        static decimal Aufgabe02(decimal zahl)
        {
            return zahl * 1.19m;
        }
        static double Aufgabe03(double zahl)
        {
            //kurz
            //return (zahl - 32) * 5 / 9;
            double cels = (zahl - 32) * 5 / 9;
            return cels;
        }
        static double Aufgabe04(double zahl)
        {
            double Fahrenheit = (zahl * 9 / 5) + 32;
            return Fahrenheit;
        }
        static void Aufgabe05(decimal a, decimal b, string c)
        {
            Console.WriteLine($"Der Wert: {a * b} {c}.");
        }
        static double Aufgabe06(double a, double b)
        {
            Double BMI = a / (b*b);
            return BMI;
        }
        static void Aufgabe07(double a)
        {
            if (a < 18.5)
                Console.WriteLine("„Untergewicht“");
            else if (a >= 18.5 || a <= 24.9) //kann man auch (a<=24.9)
                Console.WriteLine("„Normalgewicht“");
            else if (a > 24.9 || a <= 29.9)
                Console.WriteLine("„Übergewicht“");
            else
                Console.WriteLine("Keine Ahnung Mann!!");
        }
        static string Aufgabe08(string[] array)
        {
            Random rand = new Random();
            int index = rand.Next(0, array.Length);
            return array[index];
            //return array[Random.Shared.Next(0, array.Length)] kürzer
        }
        static void Aufgabe09(string[] a, string[] b)
        {
            //int index1 = Random.Shared.Next(0, a.Length);
            //int index2 = Random.Shared.Next(0, b.Length);

            Console.WriteLine($"Generierter Name: {Aufgabe08(a)} {Aufgabe08(b)}");
            //da Aufgabe08 schon einen Zufälligen Wert sucht.
        }
        static void Aufgabe10(string[] a, string[] b, string[] c)
        {
            int chance = Random.Shared.Next(3);
            if (chance == 1)
            {
                Console.WriteLine($"Generierter Name:{Aufgabe08(c)} {Aufgabe08(a)} {Aufgabe08(b)}");
            }
            else
            {
                Console.WriteLine($"Generierter Name: {Aufgabe08(a)} {Aufgabe08(b)}");
            }
        }
    }
}
