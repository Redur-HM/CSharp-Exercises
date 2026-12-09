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
        private int _totalpunkte;

        public Punktekonto()
        {
            _suenden = new int[10];
        }
        public void LeichterVerstoß()
        {

            for (int i = 0; i < _suenden.Length; i++)
            {
                if (_suenden[i] == 0)
                {
                    _suenden[i] = 1;
                    _totalpunkte += _suenden[i];
                    if(_suenden[_suenden.Length-1] != 0)
                    {
                        Console.WriteLine($"Ihr Punktekonto ist bereits vOll.");
                        Punkteprüf();
                        return;
                    }
                    break;
                }
            }
            Console.WriteLine($"Die akteulle Verkehrspunkte:{_totalpunkte}.");
            Punkteprüf();
        }
        public void SchweresDelikt()
        {
            for (int i = 0; i < _suenden.Length; i++)
            {
                if (_suenden[i] == 0)
                {
                    _suenden[i] = 2;
                    _totalpunkte += _suenden[i];
                    if(_suenden[_suenden.Length-1] != 0)
                    {
                        Console.WriteLine($"Ihr Punktekonto ist bereits vOll.");
                        Punkteprüf();
                        return;
                    }
                    break;
                }
            }
            Console.WriteLine($"Die akteulle Verkehrspunkte:{_totalpunkte}.");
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
            if (_totalpunkte == 12)
                Console.WriteLine($"Sie erhalten ein einmonatiges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");//oder 1 Monat Führerschen abgeben
            else if (13 <= _totalpunkte && _totalpunkte <= 15)
                Console.WriteLine($"Sie erhalten ein dreimonatiges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");
            else if (16 <= _totalpunkte && _totalpunkte <= 18)
                Console.WriteLine($"Sie erhalten ein sehsmonatiges Fahrverbot. Gesamtpunkte: {_totalpunkte}.");
            else if (_totalpunkte > 18)
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Punktekonto fahrer1 = new Punktekonto();
            fahrer1.Punktestand();
            fahrer1.SchweresDelikt();
            fahrer1.SchweresDelikt();
            fahrer1.Punktestand();
            fahrer1.LeichterVerstoß();
            fahrer1.LeichterVerstoß();
            fahrer1.SchweresDelikt();
            fahrer1.Punktestand();
            fahrer1.LeichterVerstoß();
            fahrer1.LeichterVerstoß();
            fahrer1.SchweresDelikt();
            fahrer1.LeichterVerstoß();
            fahrer1.LeichterVerstoß();
            fahrer1.LeichterVerstoß();

        }
    }
}
