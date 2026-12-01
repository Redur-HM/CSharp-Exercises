namespace Erste_enums_Aufgaben
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welche Aufgabe möchtest du ausführen? schreib 1, 2, 3, 4, 5: ");
            int aufgabe = Convert.ToInt32(Console.ReadLine());
            if (aufgabe == 1)
            {
                /*
                1. Wochentage-Enum
                Erstelle eine Enum, die die Wochentage von Montag bis Sonntag darstellt. Gib anschließend ein Beispiel, 
                wie man diese Enum verwendet, um z. B. den aktuellen Tag auszugeben.
                */
                WochentageA1 heute = WochentageA1.Dienstag;
                Console.WriteLine(heute);
            }
            else if (aufgabe == 2)
            {
                /* 
                2. Farben-Enum
                Erstelle eine Enum, die die Grundfarben Rot, Blau, Grün sowie deren Mischformen wie Gelb, Magenta und 
                Cyan enthält. Nutze diese Enum in einer Methode, die die Farbe auf der Konsole ausgibt.   
                */
                Aufgabe02(FarbenA2.Cyan);
                Aufgabe02(FarbenA2.Rot);
                Aufgabe02(FarbenA2.Magenta);

                //oder Ausgabung mit Positionnummer
                Aufgabe02((FarbenA2)Random.Shared.Next(6));

                Console.WriteLine((FarbenA2)4);
                Console.WriteLine($"Die Erste Farbe ist: {(FarbenA2)0}");

                //noch schöner
                Console.WriteLine($"Die zufällige Farbe ist: {(FarbenA2)Random.Shared.Next(6)}");
                
                //tiefer
                Console.WriteLine($"Die zufällige Farbe ist:" +
                $" {(FarbenA2)Random.Shared.Next(Enum.GetValues(typeof(FarbenA2)).Length)}");
                //(Enum.GetValues(typeof(FarbenA2)).Length) berechnet die Anzahl der Elemente in enum.

            }
            else if (aufgabe == 3)
            {
                /*
                3. Schwierigkeitsgrade in einem Spiel
                Erstelle eine Enum, die verschiedenen Schwierigkeitsgrade eines Spiels abbildet: Leicht, Mittel, 
                Schwer, Experte. Verwende diese Enum, um beispielsweise die ausgewählte Schwierigkeit anzuzeigen.
                */
                //SchwierigkeitsgradeA3 level01 = SchwierigkeitsgradeA3.Leicht;
                SchwierigkeitsgradeA3 level01 = (SchwierigkeitsgradeA3)0;

                SchwierigkeitsgradeA3 level02 = SchwierigkeitsgradeA3.Mittel;
                SchwierigkeitsgradeA3 level03 = SchwierigkeitsgradeA3.Schwer;
                SchwierigkeitsgradeA3 level04 = SchwierigkeitsgradeA3.Experte;
                Console.WriteLine(level01);
                //oder direkt so Console.WriteLine((SchwierigkeitsgradeA3)3);

                Console.WriteLine();
                Console.WriteLine((SchwierigkeitsgradeA3)Random.Shared.Next(4));
            }
            else if (aufgabe == 4)
            {
                /*
                4. Status eines Dokumentes
                Definiere eine Enum, die den Status eines Dokumentes beschreibt: 
                Erstellt, In Bearbeitung, Überprüft, Veröffentlicht, Archiviert. 
                Zeige, wie man den aktuellen Status eines Dokumentes speichern und 
                abfragen kann.
                */
                DokumentA4 zertifikat = new DokumentA4();
                zertifikat.Name = "B2";
                zertifikat.Dokumentstatus = DokumentstatusA4.In_Bearbeitung;

                Console.WriteLine("Das Dokument: '" + zertifikat.Name +
                    "' hat Status: '" + zertifikat.Dokumentstatus + "'");
            }
            else if (aufgabe == 5)
            {
                /*
                5. Richtungen in einem Spiel
                Erstelle eine Enum für Himmelsrichtungen: Nord, Ost, Süd, West.
                Verwende diese Enum, um die aktuelle Bewegungsrichtung eines 
                Charakters zu speichern und auszugeben.
                */
                CharakterA5 mensch = new CharakterA5();
                mensch.Bewegungsrichtung = (HimmelsrichtungenA5)(Random.Shared.Next(4));
                Console.WriteLine(mensch.Bewegungsrichtung);
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe. Bitte wahl eine Zahl nur zwischen 1 und 10.");
            }
            Console.ReadKey();
        }
        enum WochentageA1
        {
            Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag, Sonntag
        }
        enum FarbenA2
        {
            Rot, Blau, Grün, Gelb, Magenta, Cyan
        }
        static void Aufgabe02(FarbenA2 a)
        {
            Console.WriteLine($"Die ausgewälte Farbe: {a}");
        }
        enum SchwierigkeitsgradeA3
        {
            Leicht, Mittel, Schwer, Experte
        }
        enum DokumentstatusA4
        {
            Erstellt, In_Bearbeitung, Überprüft, Veröffentlicht, Archiviert
        }
        struct DokumentA4
        {
            public string Name;
            public DokumentstatusA4 Dokumentstatus;
        }
        enum HimmelsrichtungenA5
        {
            Nord,
            Ost,
            Süd,
            West
        }
        struct CharakterA5
        {
            public HimmelsrichtungenA5 Bewegungsrichtung;
        }
    }

}
