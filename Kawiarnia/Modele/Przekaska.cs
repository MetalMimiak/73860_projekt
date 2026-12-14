namespace Kawiarnia.Modele
{
    // Przekąska mięsna lub wegetariańska
    public class Przekaska : Pozycja_Menu
    {
        public bool Czy_Wegetarianska { get; set; }

        public override string Typ_Pozycji
        {
            get
            {
                return "Przekąska";
            }
        }

        public override string Szczegoly
        {
            get
            {
                return Czy_Wegetarianska ? "wegetariańska" : "mięsna";
            }
        }

        public Przekaska(string nazwa, decimal cena, bool czy_wegetarianska,
            bool czy_dostepna = true, int id = 0)
            : base(nazwa, cena, czy_dostepna, id)
        {
            Czy_Wegetarianska = czy_wegetarianska;
        }
    }
}
