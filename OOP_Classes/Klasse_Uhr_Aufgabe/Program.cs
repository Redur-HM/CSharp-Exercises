using System.Buffers.Binary;

namespace Klasse_Uhr_Aufgabe
{
    class Uhr
    {
        public int stunde;
        public int minute;
        public int weckStunden;
        public int weckMinuten;
        public bool weckerAktiv;

        public void SetzeZeit(int stu, int min)
        {
            if (stu < 0 || stu >= 24 || min < 0 || min >= 60)
            {
                Console.WriteLine("Ungültige Uhrzeit!");
            }
            else
            {
                stunde = stu;
                minute = min;
            }
        }
        public void ZeigeZeit()
        {
            Console.WriteLine($"Es ist {stunde:D2}:{minute:D2} Uhr");
        }
        public void Tick()
        {
            minute++;

            if (minute == 60)
            {
                minute = 0;
                stunde++;

                if (stunde == 24)
                {
                    stunde = 0;
                }
            }

            ZeigeZeit();

            if (weckerAktiv && stunde == weckStunden && minute == weckMinuten)
            {
                Console.WriteLine("RIIIIING!");
            }
        }
        public bool IstWeckerAktiv()
        {
            return weckerAktiv;
        }
        public void Vorstellen(int x)
        {
            if (x < 0)
            {
                Console.WriteLine("Ungültige Minutenanzahl");
                return;
            }
            minute = minute + x;
            while(minute >= 60)
            {
                minute = minute-60;
                stunde++;
                if (stunde >= 24)
                {
                    stunde = stunde - 24;
                }
            }
            ZeigeZeit();
        }
        public void StelleWecker(int stunden, int minuten)
        {
            if (stunden < 0 || stunden >= 24 || minuten < 0 || minuten >= 60)
            {
                Console.WriteLine("Ungültige Weckzeit!");
                return;
            }

            weckStunden = stunden;
            weckMinuten = minuten;
            weckerAktiv = true;

            Console.WriteLine($"Wecker wurde auf {weckStunden:D2}:{weckMinuten:D2} gestellt.");
        }
        public void WeckerAus()
        {
            weckerAktiv = false;
            Console.WriteLine("Wecker wurde ausgeschaltet.");
        }
        public void Schlummern()
        {
            if (!weckerAktiv)
            {
                Console.WriteLine("Der Wecker ist nicht aktiv.");
                return;
            }

            weckMinuten += 5;

            if (weckMinuten >= 60)
            {
                weckMinuten -= 60;
                weckStunden++;

                if (weckStunden >= 24)
                {
                    weckStunden = 0;
                }
            }

            Console.WriteLine($"Wecker schlummert bis {weckStunden:D2}:{weckMinuten:D2}.");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Uhr test = new Uhr();

            test.SetzeZeit(10, 58);
            test.Tick();
            test.Tick();

            Console.WriteLine("meinUhr");
            Uhr meinUhr = new Uhr();
            meinUhr.SetzeZeit(108,30);
            meinUhr.ZeigeZeit();
            meinUhr.Tick();

            Console.WriteLine();
            meinUhr.Tick();
            Console.WriteLine("\nLondon");
            Uhr london = new Uhr();
            london.SetzeZeit(23, 59);
            london.ZeigeZeit();
            london.Tick();
            Console.WriteLine("\nErbil");
            Uhr erbil = new Uhr();
            erbil.SetzeZeit(00,00);
            erbil.ZeigeZeit();
            erbil.Tick();
            Console.WriteLine("\nTokyo");
            Uhr tokyo = new Uhr();
            tokyo.SetzeZeit(23,50);
            tokyo.ZeigeZeit();
            tokyo.Tick();
            Console.WriteLine("Wie viel Minuten wollen Sie die Zeit vorstellen");
            int anzahl = Convert.ToInt32(Console.ReadLine());
            tokyo.Vorstellen(anzahl);

            Uhr meinWecker = new Uhr();

            meinWecker.SetzeZeit(6, 55);
            meinWecker.StelleWecker(7, 0);

            bool geschlummert = false;

            for (int i = 0; i < 20; i++)
            {
                meinWecker.Tick();

                if (!geschlummert && meinWecker.IstWeckerAktiv())
                {
                    // Hier kommt später die Schlummern-Logik
                }
            }

        }
    }
}
