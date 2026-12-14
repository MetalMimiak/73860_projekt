namespace Kawiarnia.Modele
{
    // Płatność kartą
    public class Platnosc_Karta : Platnosc
    {
        public override string Nazwa_Metody
        {
            get
            {
                return "Karta";
            }
        }

        public Platnosc_Karta(decimal kwota_do_zaplaty) : base(kwota_do_zaplaty)
        {
        }
    }
}
