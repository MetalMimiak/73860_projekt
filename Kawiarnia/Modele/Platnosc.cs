namespace Kawiarnia.Modele
{
    // Klasa bazowa płatności
    public abstract class Platnosc
    {
        public decimal Kwota_Do_Zaplaty { get; }

        public abstract string Nazwa_Metody { get; }

        public virtual decimal Kwota_Wplacona
        {
            get
            {
                return Kwota_Do_Zaplaty;
            }
        }

        public decimal Reszta
        {
            get
            {
                return Kwota_Wplacona - Kwota_Do_Zaplaty;
            }
        }

        protected Platnosc(decimal kwota_do_zaplaty)
        {
            if (kwota_do_zaplaty <= 0M)
            {
                throw new ArgumentException("Kwota do zapłaty musi być większa od zera.");
            }

            Kwota_Do_Zaplaty = kwota_do_zaplaty;
        }
    }
}
