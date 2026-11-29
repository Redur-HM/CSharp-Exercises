using System.ComponentModel;

namespace Programmieraufgaben_Array_A4_A5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Array04
            Erstellen Sie ein Programm „Hang-Man“: Ein Wort wird in einem Array gespeichert, 
            welches der Computer zufällig generiert. Hier können sie ein Array aus Beispielwörtern 
            erstellen, woraus der Computer eine zufällige Wahl trifft. Der Nutzer gibt nun einen 
            Buchstaben ein. Nach jeder Eingabe wird der Rateerfolg angezeigt. 
            Beispiel: 
            Eingabe: a -a-- 
            Eingabe: u -au- 
            Eingabe: s -aus 
            Eingabe: m maus 
            */

            //DozentAufgabe04();
            Meine_Aufgabe04();
        }

        static void Meine_Aufgabe04()
        {
            string[] worte = { "maus", "computer", "auto", "hand", "haus" };
            
            Random random = new Random();
            int zufall = random.Next(0, worte.Length);
            string wort = worte[zufall];
            // Wort in ein Char-Array umwandeln
            char[] chars = wort.ToCharArray();
            // Array für die geratenen Buchstaben
            char[] rat = new char[chars.Length];

            // Alle Positionen mit '-' füllen
            for (int i = 0; i < rat.Length; i++)
            {
                rat[i] = '-';
            }
            int versuche = wort.Length * 2;
            bool gewonnen = false;
            Console.WriteLine($"Das Wort hat {wort.Length} Buchstaben.");
            // Spiel wiederholen, solange man nicht gewonnen hat
            // und noch Versuche übrig sind
            do
            {
                Console.Write("Gib einen Buchstaben ein: ");
                char buchstabe = char.ToLower(Console.ReadLine()[0]);
                bool gefunden = false;

                // Buchstaben im Wort suchen
                for (int i = 0; i < chars.Length; i++)
                {
                    if (buchstabe == chars[i])
                    {
                        rat[i] = buchstabe;
                        gefunden = true;
                    }
                }

                // Prüfen, ob der Buchstabe gefunden wurde
                if (gefunden)
                {
                    Console.WriteLine("Richtig geraten!");
                }
                else
                {
                    versuche--;
                    Console.WriteLine("Falsch geraten!");
                }

                // Aktuellen Spielstand anzeigen
                foreach (char zeichen in rat)
                {
                    Console.Write(zeichen + " ");
                }

                Console.WriteLine();
                Console.WriteLine($"Noch {versuche} Versuche.");

                // Prüfen, ob noch ein '-' vorhanden ist
                gewonnen = true;

                for (int i = 0; i < rat.Length; i++)
                {
                    if (rat[i] == '-')
                    {
                        gewonnen = false;
                    }
                }

            }
            while (!gewonnen && versuche > 0);

            // Spielergebnis anzeigen
            if (gewonnen)
            {
                Console.WriteLine("Glückwunsch! Du hast das Wort erraten!");
            }
            else
            {
                Console.WriteLine($"Leider verloren! Das Wort war: {wort}");
            }
        }//Ende meine 
        static void DozentAufgabe04()
        {
            string[] alphabet = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
            "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x",
            "y", "z", "ä", "ö", "ü" };
            string gesucht = "Bahnhof";
            char[] gefunden = new char[gesucht.Length];
            for (int i = 0; i < gefunden.Length; i++)
            {
                gefunden[i] = '_';
            }
            bool isEnde = false;
            int versuche = 11;
            while (!isEnde)
            {
                versuche--;
                Console.Clear();
                Console.WriteLine(gefunden);
                Console.WriteLine($"Verbleibende Versuche: {versuche}");
                Console.WriteLine($"Gib einen Buchstaben ein: ");
                char buchstabe = Console.ReadLine()[0];
                for (int i = 0; i < alphabet.Length; i++)
                {
                    if (alphabet[i] == buchstabe.ToString().ToLower())
                    {
                        alphabet[i] = "";
                    }
                }
                for (int i = 0; i < gesucht.Length; i++)
                {
                    if (gesucht[i] == buchstabe)
                    {
                        gefunden[i] = gesucht[i];
                        versuche++;
                    }
                }

                if (isEqual(new string(gefunden), gesucht))
                {
                    isEnde = true;
                }
                else if (versuche < 1)
                {
                    isEnde = true;
                }
            }//Game
            Console.WriteLine("Ende: " + gesucht);

        }
        static bool SollWeiter()
        {
            Console.WriteLine("Kommt da noch was?(j/n)");
            string key = Console.ReadLine();
            if (key.ToLower() == "n")
            {
                return false;
            }//Ende if
            return true;
        }
        static bool isEqual(string a, string b)
        {
            if (a.Length == b.Length)
                for (int i = 0; i < a.Length; i++)
                    if (a[i] != b[i])
                        return false;

            return true;
        }
    }
}
