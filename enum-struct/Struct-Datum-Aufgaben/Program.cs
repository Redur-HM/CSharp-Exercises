using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Struct_Datum_Aufgaben
{
    internal class Program
    {
        enum Monat
        {
            Jan = 1, Feb, Mar, Apr, Mai, Jun, Jul, Aug, Sep, Okt, Nov, Dez
        }
        enum WochenTag
        {
            Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag, sonntaag
        }
        struct Datum
        {

            public int Tag;
            public Monat Monat;
            public int Jahr;
            /*das public kommt aus der Objekorientierung(Kapselung) 
             * und ist nötig, damit wir von Außen auf den Typen zugreifen könne.*/
        }
        enum Anrede
        {
            Herr, Frau, Meister, MeinGebieter, DunklerLord
        }

        struct Peson
        {
            public Anrede Anrede;
            public string Vorname;
            public string Nachname;
            public Datum Geburtsdatum;
            public DateOnly Einstellungsdatum;
        }
        static void Main(string[] args)
        {
            Datum date = new Datum();
            date.Monat = Monat.Jan;
            date.Tag = 3;
            date.Monat = Monat.Jun;
            date.Jahr = 2019;
            Console.WriteLine($"{date.Jahr} {date.Monat} {date.Tag}");

            Peson eins = new Peson();
            eins.Anrede = Anrede.Herr;
            eins.Vorname = "Max";
            eins.Nachname = "Maier";
            eins.Einstellungsdatum = new DateOnly(2015, 3, 21);
            eins.Geburtsdatum.Tag = 8;
            eins.Geburtsdatum.Monat = Monat.Jan;
            eins.Geburtsdatum.Tag = 1999;

            Console.WriteLine($"{eins.Anrede} {eins.Vorname} {eins.Nachname}");
            Console.WriteLine($"Geboren am: {eins.Geburtsdatum.Tag} {eins.Geburtsdatum.Monat} {eins.Geburtsdatum.Jahr}");
            Console.WriteLine($"active seit : {eins.Einstellungsdatum}");

            Console.WriteLine(eins);

            //haben wir hier "Wochentag" nicht genutzt 
            WochenTag heute = WochenTag.Dienstag;
            Console.WriteLine(heute);

        }
    }
}
