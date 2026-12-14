namespace Simspons_OOP_Klasse
{
    internal class Program
    {
        class Simpson
        {
            protected string _vorname;
            protected string _nachname;
            protected string _hautfarbe;
            protected string _wohnort;
            protected int _zaehler;
            public Simpson(string vorname, string nachname, string farbe, string adresse)
            {
                _vorname = vorname;
                _nachname = nachname;
                _hautfarbe = farbe;
                _wohnort = adresse;
                _zaehler = 0;
            }
            public void Vorstellen()
            {
                Console.WriteLine($"mein Name,Vorname:{_nachname},{_vorname} . Ich wohne in {_wohnort} und hab {_hautfarbe}e Hautfarbe.");
            }
        }
        class Homer : Simpson
        {
            public Homer(string vorname, string nachname, string farbe, string adresse) : base(vorname, nachname, farbe, adresse)
            {
                //nix
            }
            public void DonutsEssen()
            {
                _zaehler += 1;
            }
        }
        class Marge : Simpson
        {
            public Marge(string vorname, string nachname, string farbe, string adresse) : base(vorname, nachname, farbe, adresse)
            {
                //nix
            }
            public void ZumFrisör()
            {
                _zaehler += 1;
            }
        }
        class Bart : Simpson
        {
            public Bart(string vorname, string nachname, string farbe, string adresse) : base(vorname, nachname, farbe, adresse)
            {
                //nix
            }
            public void SkateboradFahren()
            {
                _zaehler += 1;
            }
        }
        class Lisa : Simpson
        {
            public Lisa(string vorname, string nachname, string farbe, string adresse) : base(vorname, nachname, farbe, adresse)
            {
                //nix
            }
            public void SaxophonSpielen()
            {
                _zaehler += 1;
            }
        }
        class Maggie : Simpson
        {
            public Maggie(string vorname, string nachname, string farbe, string adresse) : base(vorname, nachname, farbe, adresse)
            {
                //nix
            }
            public void SchnullerNuckeln()
            {
                _zaehler += 1;
            }
        }
        static void Main(string[] args)
        {

        }
    }
}
