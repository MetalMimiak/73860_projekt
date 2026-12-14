namespace Kawiarnia.Modele
{
    // Zamówienie przypisane do stolika
    public class Zamowienie
    {
        private readonly List<Pozycja_Zamowienia> _pozycje = new List<Pozycja_Zamowienia>();

        public int Id { get; set; }
        public int Id_Stolika { get; }
        public int Numer_Stolika { get; }
        public DateTime Data_Otwarcia { get; }

        public IReadOnlyList<Pozycja_Zamowienia> Pozycje
        {
            get
            {
                return _pozycje;
            }
        }

        public decimal Suma
        {
            get
            {
                decimal suma = 0M;

                foreach (Pozycja_Zamowienia pozycja in _pozycje)
                {
                    suma += pozycja.Wartosc;
                }

                return suma;
            }
        }

        public Zamowienie(int id_stolika, int numer_stolika, DateTime data_otwarcia, int id = 0)
        {
            Id = id;
            Id_Stolika = id_stolika;
            Numer_Stolika = numer_stolika;
            Data_Otwarcia = data_otwarcia;
        }

        public void Dodaj_Pozycje(Pozycja_Menu pozycja_menu, int ilosc)
        {
            if (!pozycja_menu.Czy_Dostepna)
            {
                throw new InvalidOperationException("Ta pozycja jest obecnie niedostępna.");
            }

            if (ilosc <= 0)
            {
                throw new ArgumentException("Ilość musi być liczbą od 1 do 100.");
            }

            foreach (Pozycja_Zamowienia pozycja in _pozycje)
            {
                if (pozycja.Id_Pozycji_Menu == pozycja_menu.Id && pozycja.Cena_Jednostkowa == pozycja_menu.Cena)
                {
                    pozycja.Zmien_Ilosc(pozycja.Ilosc + ilosc);
                    return;
                }
            }

            _pozycje.Add(new Pozycja_Zamowienia(pozycja_menu.Id, pozycja_menu.Nazwa, pozycja_menu.Cena, ilosc));
        }

        public void Dodaj_Wczytana_Pozycje(Pozycja_Zamowienia pozycja)
        {
            _pozycje.Add(pozycja);
        }

        public void Usun_Pozycje(Pozycja_Zamowienia pozycja)
        {
            _pozycje.Remove(pozycja);
        }
    }
}
