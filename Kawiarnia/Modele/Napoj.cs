namespace Kawiarnia.Modele
{
    // Napój o określonej pojemności
    public class Napoj : Pozycja_Menu
    {
        private int _pojemnosc_ml;

        public int Pojemnosc_Ml
        {
            get
            {
                return _pojemnosc_ml;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Pojemność musi być większa od zera.");
                }

                _pojemnosc_ml = value;
            }
        }

        public override string Typ_Pozycji
        {
            get
            {
                return "Napój";
            }
        }

        public override string Szczegoly
        {
            get
            {
                return $"{Pojemnosc_Ml} ml";
            }
        }

        public Napoj(string nazwa, decimal cena, int pojemnosc_ml, bool czy_dostepna = true, int id = 0)
            : base(nazwa, cena, czy_dostepna, id)
        {
            Pojemnosc_Ml = pojemnosc_ml;
        }
    }
}
