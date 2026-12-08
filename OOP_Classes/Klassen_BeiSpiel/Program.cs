namespace Klassen_BeiSpiel
{
    class Auto
    {
        private string _marke = "Herbert";
        private bool _isGestartet;
        public string farbe;
        private string motor;

        public void SetMarke(string marke)
        {
            _marke = ">>>" + marke + "<<<";
        }
        public string GetMarke()
        {
            return _marke;
        }
        public bool IstAn()
        {
            return _isGestartet;
        }
        public void setMotor(string motor)
        {
            this.motor = motor;
        }
        public string GetMotor()
        {
            return motor;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Auto auto = new Auto();
            auto.SetMarke("Benz");
            Console.WriteLine(auto.GetMarke());
            Console.WriteLine(auto.IstAn());
            auto.farbe = "Blau";
            Console.WriteLine(auto.farbe);
            auto.farbe = "Volkswagen";
            Console.WriteLine(auto.farbe);
            auto.setMotor("VR6");
            Console.WriteLine(auto.GetMotor());
        }
    }
}
