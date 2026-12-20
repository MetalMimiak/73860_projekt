using Kawiarnia.Dane;
using Kawiarnia.Modele;
using System.Windows;
using System.Windows.Controls;

namespace Kawiarnia.Widoki
{
    // Zakładka z wystawionymi paragonami
    public partial class Widok_Paragonow : UserControl, I_Odswiezalny
    {
        private readonly Repozytorium_Paragonow _repozytorium =
            new Repozytorium_Paragonow(Baza_Danych.Connection_String);

        public Widok_Paragonow()
        {
            InitializeComponent();
        }

        public void Odswiez()
        {
            try
            {
                List<Paragon> paragony = _repozytorium.Pobierz_Wszystkie();
                Tabela_Paragonow.ItemsSource = paragony;

                decimal utarg = 0M;
                decimal utarg_dzisiaj = 0M;
                decimal gotowka = 0M;
                decimal karta = 0M;

                foreach (Paragon paragon in paragony)
                {
                    utarg += paragon.Suma;

                    if (paragon.Metoda_Platnosci == "Gotówka")
                    {
                        gotowka += paragon.Suma;
                    }
                    else if (paragon.Metoda_Platnosci == "Karta")
                    {
                        karta += paragon.Suma;
                    }

                    if (paragon.Data_Wystawienia.Date == DateTime.Today)
                    {
                        utarg_dzisiaj += paragon.Suma;
                    }
                }

                Tekst_Utarg.Text = $"Dzisiaj: {utarg_dzisiaj:F2} zł  |  " +
                    $"Liczba paragonów: {paragony.Count}, łączna kwota: {utarg:F2} zł\n" +
                    $"Gotówka: {gotowka:F2} zł  |  Karta: {karta:F2} zł";
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się wczytać paragonów.\n\n{blad.Message}");
            }
        }

        private void Zmiana_Zaznaczenia(object sender, SelectionChangedEventArgs e)
        {
            Paragon? paragon = Tabela_Paragonow.SelectedItem as Paragon;
            Pole_Podglad.Text = paragon?.Generuj_Tekst() ?? string.Empty;
        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (Tabela_Paragonow.SelectedItem is Paragon paragon)
            {
                Okno_Paragonu.Zapisz_Do_Pliku(paragon);
            }
            else
            {
                Komunikaty.Informacja("Najpierw zaznacz paragon w tabeli.");
            }
        }
    }
}
