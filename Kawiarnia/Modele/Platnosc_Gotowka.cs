namespace Kawiarnia.Modele
{
    // Płatność gotówką z wydaniem reszty
    public class Platnosc_Gotowka : Platnosc
    {
        private readonly decimal _wplacono;

        public override string Nazwa_Metody
        {
            get
            {
                return "Gotówka";
            }
        }

        public override decimal Kwota_Wplacona
        {
            get
            {
                return _wplacono;
            }
        }

        public Platnosc_Gotowka(decimal kwota_do_zaplaty, decimal wplacono) : base(kwota_do_zaplaty)
        {
            if (wplacono < kwota_do_zaplaty)
            {
                throw new ArgumentException("Wpłacona kwota jest mniejsza niż kwota do zapłaty.");
            }

            _wplacono = wplacono;
        }
    }
}
