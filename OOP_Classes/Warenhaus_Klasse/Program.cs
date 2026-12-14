namespace Warenhaus_Klasse
{
    internal class Program
    {
        class Warenhaus
        {
            private string _name;
            private int _warenbestand;
            private decimal _kassenbestand;
            public decimal _umsatz;
            decimal _anfanggeld;
            public Warenhaus(string name, int warenbestand, decimal kassenbestand)
            {
                _name = name;
                _warenbestand = warenbestand;
                _kassenbestand = kassenbestand;
                _umsatz = 0;
                _anfanggeld = _kassenbestand;
            }
            public void Getinfo()
            {
                Console.WriteLine($"Daten für {_name}: Warenbestand: {_warenbestand}, Kassenbestand: {_kassenbestand}");
            }
            public void Einkauf(int z)
            {
                if (_kassenbestand >= 10 * z)
                {
                    _kassenbestand -= 10 * z;
                    _warenbestand += z;
                }
            }
            public void Verkauf(int z)
            {
                if (_warenbestand >= z)
                {
                    _kassenbestand += 20 * z;
                    _warenbestand -= z;
                }
            }
            public static decimal BerechnenUmsatz(Warenhaus[] warenhaeuser)
            {
                decimal total = 0;
                foreach (Warenhaus x in warenhaeuser)
                {
                    total += x._umsatz;
                }
                return total;
            }
            public static decimal Kassenveraenderung(Warenhaus[] warenhaeuser)
            {
                decimal total = 0;
                foreach (Warenhaus wh in warenhaeuser)
                {
                    total += wh._umsatz;
                }
                return total;
            }
        }
        static void Main(string[] args)
        {
            Warenhaus w1 = new Warenhaus("Laptops", 3, 0);
            w1.Verkauf(3);
            w1.Getinfo();
            w1.Einkauf(3);
            w1.Getinfo();
            Warenhaus[] wher = new Warenhaus[5];
            for (int i = 0; i < wher.Length; i++)
            {
                wher[i] = new Warenhaus($"Warenhaus0{i + 1}", 10, 50);
            }
            for (int i = 0; i < 100; i++)
            {
                int index = Random.Shared.Next(5);
                Thread.Sleep(20);
                if (Random.Shared.Next(2) == 0)
                {
                    wher[index].Verkauf(1);
                    wher[index].Getinfo();
                }
                else
                {
                    wher[index].Einkauf(1);
                    wher[index].Getinfo();
                }
                Console.WriteLine();
            }
            for (int i = 0; i < wher.Length; i++)
            {
                wher[i].Getinfo();
                Console.WriteLine("--------*----------*--------");
            }
        }
    }
}
