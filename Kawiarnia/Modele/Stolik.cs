namespace Kawiarnia.Modele
{
    // Stolik w kawiarni
    public class Stolik
    {
        private int _numer;
        private int _liczba_miejsc;

        public int Id { get; set; }

        public int Numer
        {
            get
            {
                return _numer;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Numer stolika musi być większy od zera.");
                }

                _numer = value;
            }
        }

        public int Liczba_Miejsc
        {
            get
            {
                return _liczba_miejsc;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Liczba miejsc musi być większa od zera.");
                }

                _liczba_miejsc = value;
            }
        }

        public bool Czy_Zajety { get; set; }

        public string Status
        {
            get
            {
                return Czy_Zajety ? "zajęty" : "wolny";
            }
        }

        public Stolik(int numer, int liczba_miejsc, int id = 0)
        {
            Id = id;
            Numer = numer;
            Liczba_Miejsc = liczba_miejsc;
        }
    }
}
