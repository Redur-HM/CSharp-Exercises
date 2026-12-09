namespace Punktekonto_Klasse
{
    //enum Verkehrssünden
    //{
    //    verstoß, delikt
    //}
    class Punktekonto
    {
        private int[] _suenden;
        //private Verkehrssünden _suendeArt;
        private int _totalpunkte;//könnte auch mit _suenden.Sum() gemacht werden.
        private bool _verbotmeldung;

        public Punktekonto()
        {
            _suenden = new int[10];
            _verbotmeldung = false;
        }
        public void LeichterVerstoß()
        {

            for (int i = 0; i < _suenden.Length; i++)
            {
                if (_suenden[i] == 0)
                {
                    _suenden[i] = 1;
                    _totalpunkte += _suenden[i];//könnte auch mit _suenden.Sum() gemacht werden.
                    if (_suenden[_suenden.Length - 1] != 0)
                    {
                        Console.WriteLine($"Ihr Punktekonto ist bereits vOll.");
                        Punkteprüf();
                        return;
                    }
                    break;
                }
            }
            Console.WriteLine($"\nDie akteulle Verkehrspunkte:{_totalpunkte}.");
            Punkteprüf();
        }
        public void SchweresDelikt()
        {
            for (int i = 0; i < _suenden.Length; i++)
            {
                if (_suenden[i] == 0)
                {
                    _suenden[i] = 2;
                    _totalpunkte += _suenden[i];//könnte auch mit _suenden.Sum() gemacht werden.
                    if (_suenden[_suenden.Length - 1] != 0)
                    {
                        Console.WriteLine($"Ihr Punktekonto ist bereits vOll.");
                        Punkteprüf();
                        return;
                    }
                    break;
                }
            }
            Console.WriteLine($"\nDie akteulle Verkehrspunkte:{_totalpunkte}.");
            Punkteprüf();
        }
        public void Punktestand()
        {
            foreach (var z in _suenden)
            {
                if (z != 0)
                    Console.Write(z + " ");
            }
            Console.WriteLine($"\nDie Gesamtzahl der Verkehrspunkte:{_totalpunkte}");
        }
        public void Punkteprüf()
        {
            if (_totalpunkte >= 12)
            {
                if (_totalpunkte == 12)
                    Console.WriteLine($"Sie erhalten ein einmonatiges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");//oder 1 Monat Führerschen abgeben
                else if (13 <= _totalpunkte && _totalpunkte <= 15)
                    Console.WriteLine($"Sie erhalten ein dreimonatiges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");
                else if (16 <= _totalpunkte && _totalpunkte <= 18)
                    Console.WriteLine($"Sie erhalten ein sehsmonatiges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");
                else
                    Console.WriteLine($"Sie erhalten ein einjähriges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");
                _verbotmeldung = true;
            }
        }
        public bool Getverbotmeldung()
        {
            return _verbotmeldung;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Punktekonto fahrer1 = new Punktekonto();
            //fahrer1.Punktestand();
            //fahrer1.SchweresDelikt();
            ////fahrer1.SchweresDelikt();
            //fahrer1.Punktestand();
            ////fahrer1.LeichterVerstoß();
            ////fahrer1.LeichterVerstoß();
            ////fahrer1.SchweresDelikt();
            ////fahrer1.Punktestand();
            ////fahrer1.LeichterVerstoß();
            ////fahrer1.LeichterVerstoß();
            ////fahrer1.SchweresDelikt();
            ////fahrer1.LeichterVerstoß();
            //fahrer1.LeichterVerstoß();
            //fahrer1.LeichterVerstoß();

            //c)
            Punktekonto[] konton = new Punktekonto[3];
            for (int i = 0; i < konton.Length; i++)
            {
                konton[i] = new Punktekonto();
            }
            bool brech = true;
            while (brech)
            {
                int kontoIndex = Random.Shared.Next(konton.Length);
                int suende = Random.Shared.Next(2);
                if (suende == 0)
                {
                    konton[kontoIndex].LeichterVerstoß();
                }
                else
                    konton[kontoIndex].SchweresDelikt();
                if (konton[0].Getverbotmeldung()&& konton[1].Getverbotmeldung() && konton[2].Getverbotmeldung())
                    brech = false;

            }
            foreach(var red in konton)
            {
                red.Punktestand();
                Console.WriteLine("--------------------------");
            }
            Console.WriteLine("Ende");
        }

    }
}
