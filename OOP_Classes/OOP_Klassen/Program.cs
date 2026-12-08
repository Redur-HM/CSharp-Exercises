namespace OOP_Klassen
{
    class Papier
    {
        private double _laenge;
        private double _breite;
        public void Setlaenge(double l)
        {
            _laenge = l;
        }
        public void Setbreite(double b)
        {
            _breite = b;
        }

        public double BerechneFlaeche()
        {
            return (_laenge * _breite) / 10000;
        }

        public void Ausgabe()
        {
            double flaeche = BerechneFlaeche();

            Console.WriteLine(
                $"Das Papier mit der Länge {_laenge:F1} cm und Breite {_breite:F1} cm hat eine Fläche von {flaeche:F2} Quadratmeter.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Papier papier1 = new Papier();
            papier1.Setlaenge(150);
            papier1.Setbreite(30);
            papier1.Ausgabe();

            Papier papier2 = new Papier();
            papier2.Setlaenge(200);
            papier2.Setbreite(600);
            papier2.Ausgabe();

        }
    }
}

