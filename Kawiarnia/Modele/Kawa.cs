namespace Kawiarnia.Modele
{
    // Kawa to napój, który może być z mlekiem
    public class Kawa : Napoj
    {
        public bool Czy_Z_Mlekiem { get; set; }

        public override string Typ_Pozycji
        {
            get
            {
                return "Kawa";
            }
        }

        public override string Szczegoly
        {
            get
            {
                string mleko = Czy_Z_Mlekiem ? "z mlekiem" : "bez mleka";
                return $"{base.Szczegoly}, {mleko}";
            }
        }

        public Kawa(string nazwa, decimal cena, int pojemnosc_ml, bool czy_z_mlekiem,
            bool czy_dostepna = true, int id = 0)
            : base(nazwa, cena, pojemnosc_ml, czy_dostepna, id)
        {
            Czy_Z_Mlekiem = czy_z_mlekiem;
        }
    }
}
