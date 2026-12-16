namespace E_Book_OOP_Klasse
{
    //Nicht meine Lösung.
    class Autor
    {
        private string _name;
        private DateOnly _geburtsdatum;
        private List<EBook> _bibliographie;

        public Autor(string name, DateOnly geburtsdatum)
        {
            _name = name;
            _geburtsdatum = geburtsdatum;
            _bibliographie = new List<EBook>();
        }
        public List<EBook> GetBibliographie()
        {
            return _bibliographie;
        }
        public bool IsAuthor(EBook item)
        {
            return _bibliographie.Contains(item) ? true : false;
        }
        public void addBook(EBook item)
        {
            if (!IsAuthor(item))
            {
                _bibliographie.Add(item);
                //item.AddAuthor(this);
            }
        }
        public string GetName() { return _name; }
        public DateOnly GetBirth() { return _geburtsdatum; }
    }
    class EBook
    {
        private int _erscheinungjahr;
        private Autor _autor;
        private List<MediaAsset> _mediaAssets;
        //private MediaAsset[] _medien;
        public EBook(int jahr, Autor autor)
        {
            _erscheinungjahr = jahr;
            _autor = autor;
            _mediaAssets = new List<MediaAsset>();
            _autor.addBook(this);
        }

        public void AddMedia(MediaAsset item)
        {
            _mediaAssets.Add(item);
        }
        public int AnzahlSeiten()
        {
            int anzahl = 0;
            foreach (MediaAsset item in _mediaAssets)
            {
                if (item is TextAsset)
                {
                    TextAsset textItem = item as TextAsset;
                    anzahl += textItem.Seiten();
                }
                else if (item is BildAsset)
                {
                    BildAsset ba = item as BildAsset;
                    anzahl += (int)ba.SeitenAnzahl() + 1;
                }
                else if (item is VideoAsset)
                {
                    VideoAsset va = item as VideoAsset;
                    anzahl += (int)va.SeitenAnzahl();
                }
                else
                {
                    AudioAsset aa = item as AudioAsset;
                    anzahl += 0;
                }
            }
            return anzahl;
        }
        public List<MediaAsset> GetAssets() { return _mediaAssets; }

    }
    class MediaAsset
    {
        protected string name;
        protected int größeByte;
        protected string sprache;
        public MediaAsset(string name)
        {
            this.name = name;
        }
        public string GetName() { return name; }
    }
    class TextAsset : MediaAsset
    {
        private int _zeichen;
        public TextAsset(string neuName, string text) : base(neuName)
        {
            _zeichen = text.Length;
            base.name += " text XD";
        }
        public TextAsset(string name, int anzahl) : base(name)
        {
            _zeichen = anzahl;
            base.name += " anzahl YD";
        }
        public int Seiten()
        {
            return 1 + _zeichen / 2000;
        }
    }
    class AudioAsset : MediaAsset
    {
        private int spieldauerSek;
        public AudioAsset(string name, int dauer) : base(name)
        {
            spieldauerSek = dauer;
        }

    }

    class BildAsset : MediaAsset
    {
        private int _pixelHöhe;
        private int _pixelBreite;
        public BildAsset(string name, int höhe, int breite) : base(name)
        {
            _pixelBreite = breite;
            _pixelHöhe = höhe;
        }

        public int SkalierteBreite(int faktor)
        {
            return _pixelBreite * faktor;
        }
        public int SkalierteHöhe(int faktor)
        {
            return _pixelHöhe * faktor;
        }
        public double SeitenAnzahl()
        {
            int sHöhe = _pixelHöhe * 960 / _pixelBreite;

            return sHöhe >= 600 ? 1 : 0.5;
        }
    }

    class VideoAsset : MediaAsset
    {
        private int _pixelHöhe;
        private int _pixelBreite;
        private int _spieldauerSek;
        public VideoAsset(string name, int höhe, int breite, int dauer) : base(name)
        {
            _pixelBreite = breite;
            _pixelHöhe = höhe;
            _spieldauerSek = dauer;
        }

        public int SkalierteBreite(int faktor)
        {
            return _pixelBreite * faktor;
        }
        public int SkalierteHöhe(int faktor)
        {
            return _pixelHöhe * faktor;
        }
        public double SeitenAnzahl()
        {
            int sHöhe = _pixelHöhe * 960 / _pixelBreite;

            return sHöhe >= 600 ? 1 : 0.5f;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Autor eins = new Autor("eins Stein", new DateOnly(1111, 11, 11));
            EBook kochBuch = new EBook(1855, eins);
            TextAsset ta = new TextAsset("langerText", 33333333);
            TextAsset ta2 = new TextAsset("Kurzer Text", "Hallo Welt");
            kochBuch.AddMedia(ta);
            kochBuch.AddMedia(ta2);
            Console.WriteLine(kochBuch.AnzahlSeiten());
            foreach (EBook eBook in eins.GetBibliographie())
            {
                foreach (MediaAsset ma in eBook.GetAssets())
                    Console.WriteLine(ma.GetName());
            }
        }
    }
}
