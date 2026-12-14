namespace Kawiarnia.Modele
{
    // Deser o określonej wadze
    public class Deser : Pozycja_Menu
    {
        private int _waga_g;

        public int Waga_G
        {
            get
            {
                return _waga_g;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Waga musi być większa od zera.");
                }

                _waga_g = value;
            }
        }

        public override string Typ_Pozycji
        {
            get
            {
                return "Deser";
            }
        }

        public override string Szczegoly
        {
            get
            {
                return $"{Waga_G} g";
            }
        }

        public Deser(string nazwa, decimal cena, int waga_g, bool czy_dostepna = true, int id = 0)
            : base(nazwa, cena, czy_dostepna, id)
        {
            Waga_G = waga_g;
        }
    }
}
