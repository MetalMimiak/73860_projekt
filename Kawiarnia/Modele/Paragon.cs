using System.Text;

namespace Kawiarnia.Modele
{
    // Paragon i jego treść do wyświetlenia
    public class Paragon
    {
        private const int Szerokosc = 36;

        public int Numer { get; }
        public DateTime Data_Wystawienia { get; }
        public int Numer_Stolika { get; }
        public string Metoda_Platnosci { get; }
        public decimal Suma { get; }
        public decimal Wplacono { get; }
        public decimal Reszta { get; }
        public IReadOnlyList<Pozycja_Zamowienia> Pozycje { get; }

        public Paragon(int numer, DateTime data_wystawienia, int numer_stolika, string metoda_platnosci,
            decimal suma, decimal wplacono, decimal reszta, IReadOnlyList<Pozycja_Zamowienia> pozycje)
        {
            Numer = numer;
            Data_Wystawienia = data_wystawienia;
            Numer_Stolika = numer_stolika;
            Metoda_Platnosci = metoda_platnosci;
            Suma = suma;
            Wplacono = wplacono;
            Reszta = reszta;
            Pozycje = pozycje;
        }

        public string Generuj_Tekst()
        {
            string linia = new string('-', Szerokosc);
            StringBuilder tekst = new StringBuilder();

            tekst.AppendLine("KAWIARNIA");
            tekst.AppendLine("PARAGON NIEFISKALNY");
            tekst.AppendLine(linia);
            tekst.AppendLine($"Nr: {Numer}");
            tekst.AppendLine($"Data: {Data_Wystawienia:dd.MM.yyyy HH:mm}");
            tekst.AppendLine($"Stolik: {Numer_Stolika}");
            tekst.AppendLine(linia);

            foreach (Pozycja_Zamowienia pozycja in Pozycje)
            {
                tekst.AppendLine(pozycja.Nazwa);
                string rachunek = $"  {pozycja.Ilosc} x {pozycja.Cena_Jednostkowa:F2}";
                tekst.AppendLine(Wyrownaj(rachunek, $"{pozycja.Wartosc:F2} zł"));
            }

            tekst.AppendLine(linia);
            tekst.AppendLine(Wyrownaj("SUMA", $"{Suma:F2} zł"));
            tekst.AppendLine(Wyrownaj("Płatność", Metoda_Platnosci));
            tekst.AppendLine(Wyrownaj("Wpłacono", $"{Wplacono:F2} zł"));
            tekst.AppendLine(Wyrownaj("Reszta", $"{Reszta:F2} zł"));
            tekst.AppendLine(linia);
            tekst.AppendLine("Dziękujemy i zapraszamy ponownie!");

            return tekst.ToString();
        }

        private static string Wyrownaj(string lewa, string prawa)
        {
            return lewa.PadRight(Szerokosc - prawa.Length) + prawa;
        }
    }
}
