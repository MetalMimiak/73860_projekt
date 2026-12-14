namespace Kawiarnia.Modele
{
    // Jedna linia zamówienia
    public class Pozycja_Zamowienia
    {
        public int? Id_Pozycji_Menu { get; }
        public string Nazwa { get; }
        public decimal Cena_Jednostkowa { get; }
        public int Ilosc { get; private set; }

        public decimal Wartosc
        {
            get
            {
                return Cena_Jednostkowa * Ilosc;
            }
        }

        public Pozycja_Zamowienia(int? id_pozycji_menu, string nazwa, decimal cena_jednostkowa, int ilosc)
        {
            Id_Pozycji_Menu = id_pozycji_menu;
            Nazwa = nazwa;
            Cena_Jednostkowa = cena_jednostkowa;
            Zmien_Ilosc(ilosc);
        }

        public void Zmien_Ilosc(int nowa_ilosc)
        {
            if (nowa_ilosc <= 0 || nowa_ilosc > 100)
            {
                throw new ArgumentException("Ilość musi być liczbą od 1 do 100.");
            }

            Ilosc = nowa_ilosc;
        }
    }
}
