namespace Fahrrad_Klasse
{
    //enum Typ
    //{
    //    kinderfahrrad, rennrad, Fahrrad
    //}

    class Fahrrad
    {
        private string _farbe;
        private int _größe;
        private float _geschwindigkeit;
        private float _maxGeschwindigkeit;
        private byte _gang;
        private bool _reifenHeile;
        public Fahrrad(string farbe, int größe, float maxGeschwindigkeit)
        {
            _geschwindigkeit = 0;
            _farbe = farbe;
            _größe = größe;
            _maxGeschwindigkeit = maxGeschwindigkeit;
            _gang = 1;
            _reifenHeile = true;
        }
        public void TrittSchneller()
        {
            if (_reifenHeile && Random.Shared.Next(10) == 0)
            {
                _reifenHeile = false;
                Console.WriteLine("Pffff... Platten!");
                Anhalten();
            }

            if (_reifenHeile)
            {
                _geschwindigkeit += 5 * _gang;
                //_geschwindigkeit += 5;
                if (_geschwindigkeit > _maxGeschwindigkeit)
                    _geschwindigkeit = _maxGeschwindigkeit;
            }
            Console.WriteLine("Bin Jetzt schneller: " + _geschwindigkeit);
        }
        public void Bremse()
        {
            _geschwindigkeit -= 5;
            if (_geschwindigkeit < 0)
            {
                _geschwindigkeit = 0;
            }
            Console.WriteLine("Bin Jetzt langsamer: " + _geschwindigkeit);
        }
        public void Anhalten()
        {
            _geschwindigkeit = 0;
        }
        public void Info()
        {
            if (_geschwindigkeit > 0)
                Console.WriteLine($"Das {_farbe} Fahrrad ({_größe} Zoll) fährt mit {_geschwindigkeit:F1} km/h.");
            else
                Console.WriteLine($"Das {_farbe} Fahrrad ({_größe} Zoll) steht.");

            if (!_reifenHeile)
                Console.WriteLine("Der Reifen ist Platt.");
        }
        public void HochSchalten()
        {
            if (_gang < 7)
                _gang++;
        }
        public void RunterSchalten()
        {
            if (_gang > 1)
                _gang--;
        }
        public void Repariere()
        {
            _reifenHeile = true;

        }
        public bool Kaputt()
        {
            return !_reifenHeile;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Fahrrad eins = new Fahrrad("grüne", 28, 25);
            Fahrrad zwei = new Fahrrad("gelbe", 99, 60);
            eins.TrittSchneller();
            zwei.TrittSchneller();
            eins.Bremse();
            eins.Bremse();
            eins.Bremse();
            eins.Info();
            zwei.TrittSchneller();
            zwei.TrittSchneller();
            zwei.TrittSchneller();
            zwei.Info();
            zwei.Anhalten();
            zwei.Info();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.TrittSchneller();
            eins.Info();
            zwei.HochSchalten();
            zwei.HochSchalten();
            zwei.TrittSchneller();
            zwei.Info();
            zwei.TrittSchneller();
            zwei.Info();
            zwei.HochSchalten();
            zwei.TrittSchneller();
            zwei.Info();

            for (int i = 0; i < 100; i++)
            {
                eins.TrittSchneller();
                if (eins.Kaputt())
                {
                    Console.WriteLine($"Nach {i} Tritten hatte das Fahrrad einen Platten.");
                    eins.Repariere();
                    i = 0;
                }
            }
        }
    }
}
