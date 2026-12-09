namespace Mensch_Klasse
{
    internal class Program
    {
        struct Position
        {
            public int X;
            public int Y;
        }
        class Mensch
        {
            private string _name;
            private string _geschlecht;
            private double _groesse;
            private int _alter;
            private int _gewicht; //wenn private nicht angegeben, ist es standardmäßig private
            private Position _position;
            private int _energieVorrat;
            public void Getinfo()
            {
                Console.WriteLine($"Name: {_name}");
                Console.WriteLine($"Geschlecht: {_geschlecht}");
                Console.WriteLine($"Größe: {_groesse} m");
                Console.WriteLine($"Alter: {_alter} Jahre");
                Console.WriteLine($"Gewicht: {_gewicht} kg");
                Console.WriteLine($"Position: ({_position.X}, {_position.Y})");
                Console.WriteLine($"Energie: {_energieVorrat}");
            }
            public void SetPosition(int x, int y)
            {
                _position.X = x;
                _position.Y = y;
            }
            public Mensch(string name, string geschlecht, double groesse, int alter, int gewicht, int energieVorrat)
            {
                _name = name;
                _geschlecht = geschlecht;
                _groesse = groesse;
                _alter = alter;
                _gewicht = gewicht;
                _energieVorrat = energieVorrat;
            }
            public void BewegenZu(int X, int Y)
            {
                if (_energieVorrat >= (Math.Abs(_position.X - X) + Math.Abs(_position.Y - Y)))
                {
                    _energieVorrat -= (Math.Abs(_position.X - X) + Math.Abs(_position.Y - Y));
                    _position.X = X;
                    _position.Y = Y;
                }
            }
            public void Essen(int m)
            {
                if(m > 0)
                {
                    _energieVorrat += m;
                    if (_energieVorrat > 100)
                    {
                        _energieVorrat = 100 - (_energieVorrat - 100);
                        //_energieVorrat = _energieVorrat - (_energieVorrat - 100) *2;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            Mensch er = new Mensch("Max", "männlich", 1.78, 31, 81, 90);
            er.Essen(25);
            er.Getinfo();

            int x = 10;
            int y = 10;
            er.SetPosition(x, y);
            er.Getinfo();
            er.BewegenZu(-5, 3);
            er.Getinfo();
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine();
                er.Getinfo();
                er.BewegenZu(10, i);
                Thread.Sleep(1000);
                er.Essen(10);
            }
        }
    }
}
