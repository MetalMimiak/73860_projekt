namespace Kawiarnia.Modele
{
    // Klasa bazowa dla wszystkiego, co jest w menu
    public abstract class Pozycja_Menu
    {
        private string _nazwa = string.Empty;
        private decimal _cena;

        public int Id { get; set; }

        public string Nazwa
        {
            get
            {
                return _nazwa;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nazwa pozycji nie może być pusta.");
                }

                _nazwa = value.Trim();
            }
        }

        public decimal Cena
        {
            get
            {
                return _cena;
            }
            set
            {
                decimal cena = Math.Round(value, 2);

                if (cena <= 0M)
                {
                    throw new ArgumentException("Cena musi być większa od zera.");
                }

                _cena = cena;
            }
        }

        public bool Czy_Dostepna { get; set; }

        public abstract string Typ_Pozycji { get; }
        public abstract string Szczegoly { get; }

        protected Pozycja_Menu(string nazwa, decimal cena, bool czy_dostepna, int id)
        {
            Id = id;
            Nazwa = nazwa;
            Cena = cena;
            Czy_Dostepna = czy_dostepna;
        }
    }
}
