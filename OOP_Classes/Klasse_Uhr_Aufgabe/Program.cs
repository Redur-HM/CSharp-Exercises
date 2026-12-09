using System.Buffers.Binary;

namespace Klasse_Uhr_Aufgabe
{
    class Uhr
    {
        private int stunde;
        private int minute;
        private int weckStunden;
        private int weckMinuten;
        private bool weckerAktiv;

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
            Console.WriteLine($"Es ist {stunde:D2}:{minute:D2} Uhr.");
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
                Console.WriteLine("Schlummern?");
                if (Console.ReadKey().KeyChar == 'y') //köönte besser sein, aber hab keinen Bock.
                {
                    Console.WriteLine();
                    Schlummern();
                }
                else
                {
                    Console.WriteLine();
                    WeckerAus();
                }
            }
        }
        public void Vorstellen(int x)
        {
            if (x < 0)
            {
                Console.WriteLine("Ungültige Minutenanzahl");
                return;
            }
            minute = minute + x;
            while (minute >= 60)
            {
                minute = minute - 60;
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
        public bool IstWeckerAktiv()
        {
            return weckerAktiv;
        }
        public void Schlummern()
        {
            //if (!weckerAktiv) nicht notwendig hier.
            //{
            //    Console.WriteLine("Der Wecker ist nicht aktiv.");
            //    return;
            //}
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
            Uhr eins = new Uhr();
            eins.SetzeZeit(23, 40);
            eins.SetzeZeit(99, 5990);
            eins.StelleWecker(23, 57);
            eins.StelleWecker(999, 999);

            //eins.Vorstellen(250);
            while (true)
            {
                eins.Tick();
                eins.ZeigeZeit();
                Thread.Sleep(200);
            }

        }
    }
}
