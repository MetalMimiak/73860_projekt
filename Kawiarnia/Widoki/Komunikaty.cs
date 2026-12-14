using System.Globalization;
using System.Windows;

namespace Kawiarnia.Widoki
{
    // Okienka z komunikatami i odczyt kwot
    public static class Komunikaty
    {
        public static void Blad(string tresc)
        {
            MessageBox.Show(tresc, "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void Informacja(string tresc)
        {
            MessageBox.Show(tresc, "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static bool Potwierdz(string pytanie)
        {
            return MessageBox.Show(pytanie, "Potwierdzenie", MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public static bool Czytaj_Kwote(string tekst, out decimal kwota)
        {
            return decimal.TryParse(tekst.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out kwota);
        }
    }
}
