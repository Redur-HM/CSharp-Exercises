namespace TV_Klasse
{
    class Tv
    {
        private bool _switchedOn;
        private int _volume;
        private int _kanal = 1;
        public void SetVolume(int volume)
        {
            if (volume < 0)
            {
                Console.WriteLine("Volume ist zu niedrig");
                _volume = 0;
            }
            else if (volume > 100)
            {
                Console.WriteLine("Volume ist zu hoch");
                _volume = 100;
            }
            else
            {
                _volume = volume;
            }
        }
        public int RaiseVolume(int zahl)
        {
            if (zahl < 0)
            {
                Console.WriteLine("Ungültiger Wert");
                return _volume;
            }
            if (_volume + zahl > 100)
            {
                Console.WriteLine("Höchstes Volume erreicht");
                _volume = 100;
                return _volume;
            }
            else
            {
                _volume = _volume + zahl;
                return _volume;
            }
        }
        public int LowerVolume(int zahl)
        {
            if (zahl < 0)
            {
                Console.WriteLine("Ungültiger Wert");
                return _volume;
            }

            if (_volume - zahl < 0)
            {
                Console.WriteLine("Niedrigstes Volume erreicht");
                _volume = 0;
                return _volume;
            }
            else
            {
                _volume = _volume - zahl;
                return _volume;
            }
            
        }
        public void TurnOn()
        {
            _switchedOn = true;
        }
        public void TurnOff()
        {
            _switchedOn = false;
        }
        public bool IstOn()
        {
            return _switchedOn;
        }
        public void SetKanal(int kanal)
        {
            if (kanal < 1 || kanal > 3)
            {
                Console.WriteLine("Ungültige Kanalnummer");
            }
            else
            {
                _kanal = kanal;
            }
        }

        public int KanalWechseln(string updown)
        {
            if (updown == "up")
            {
                if (_kanal < 3)
                {
                    _kanal++;
                }
                else
                {
                    Console.WriteLine("Höchster Kanal erreicht");
                }
            }
            else if (updown == "down")
            {
                if (_kanal > 1)
                {
                    _kanal--;
                }
                else
                {
                    Console.WriteLine("Niedrigster Kanal erreicht");
                }
            }
            else
            {
                Console.WriteLine("Falsche Eingabe");
            }

            return _kanal;
        }
        public void GetInfo()
        {
            if (IstOn())
            {
                Console.WriteLine($"TV is an");
                Console.WriteLine($"Volume is {(_volume)}");
                Console.WriteLine($"Kanal is {(_kanal)}");
            }
            else
            {
                Console.WriteLine($"TV is aus");
            }
        }
    }// Ende Tv-Klasse
    internal class Program
    {
        static void Main(string[] args)
        {

            
            Tv fernseher = new Tv();

            // 1. Test: TurnOn und TurnOff
            Console.WriteLine("=== Test Ein/Aus ===");
            fernseher.GetInfo();
            fernseher.TurnOn();
            fernseher.GetInfo();
            Console.WriteLine("IstOn: " + fernseher.IstOn());
            fernseher.TurnOff();
            fernseher.GetInfo();

            // 2. Test: SetVolume
            fernseher.TurnOn();
            Console.WriteLine("\n=== Test SetVolume ===");
            fernseher.SetVolume(50);
            fernseher.GetInfo();

            fernseher.SetVolume(-10);
            fernseher.GetInfo();

            fernseher.SetVolume(120);
            fernseher.GetInfo();

            // 3. Test: RaiseVolume
            Console.WriteLine("\n=== Test RaiseVolume ===");
            fernseher.SetVolume(50);
            fernseher.RaiseVolume(10);
            fernseher.GetInfo();

            fernseher.RaiseVolume(100);
            fernseher.GetInfo();

            fernseher.RaiseVolume(-5);
            fernseher.GetInfo();

            // 4. Test: LowerVolume
            Console.WriteLine("\n=== Test LowerVolume ===");
            fernseher.SetVolume(50);
            fernseher.LowerVolume(10);
            fernseher.GetInfo();

            fernseher.LowerVolume(100);
            fernseher.GetInfo();

            fernseher.LowerVolume(-5);
            fernseher.GetInfo();

            // 5. Test: SetKanal
            Console.WriteLine("\n=== Test SetKanal ===");
            fernseher.SetKanal(2);
            fernseher.GetInfo();

            fernseher.SetKanal(5);
            fernseher.GetInfo();

            // 6. Test: KanalWechseln
            Console.WriteLine("\n=== Test KanalWechseln ===");
            fernseher.SetKanal(1);
            fernseher.KanalWechseln("down");
            fernseher.GetInfo();

            fernseher.KanalWechseln("up");
            fernseher.GetInfo();

            fernseher.SetKanal(3);
            fernseher.KanalWechseln("up");
            fernseher.GetInfo();

            fernseher.KanalWechseln("down");
            fernseher.GetInfo();

            fernseher.KanalWechseln("abc");
            fernseher.GetInfo();
            

        }
    }
}
