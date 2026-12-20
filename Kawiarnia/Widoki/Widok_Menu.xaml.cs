using Kawiarnia.Dane;
using Kawiarnia.Modele;
using System.Windows;
using System.Windows.Controls;

namespace Kawiarnia.Widoki
{
    // Zakładka do edycji menu
    public partial class Widok_Menu : UserControl, I_Odswiezalny
    {
        private readonly Repozytorium_Menu _repozytorium = new Repozytorium_Menu(Baza_Danych.Connection_String);

        public Widok_Menu()
        {
            InitializeComponent();
        }

        public void Odswiez()
        {
            try
            {
                List<Pozycja_Menu> znalezione = new List<Pozycja_Menu>();

                foreach (Pozycja_Menu pozycja in _repozytorium.Pobierz_Wszystkie())
                {
                    if (pozycja.Nazwa.Contains(Pole_Szukaj.Text.Trim(), StringComparison.CurrentCultureIgnoreCase))
                    {
                        znalezione.Add(pozycja);
                    }
                }

                Tabela_Menu.ItemsSource = znalezione;
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się wczytać menu.\n\n{blad.Message}");
            }
        }

        private void Zmiana_Szukania(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
            {
                Odswiez();
            }
        }

        private string Wybrany_Typ()
        {
            foreach (RadioButton przycisk in Panel_Typow.Children)
            {
                if (przycisk.IsChecked == true)
                {
                    return przycisk.Content.ToString() ?? "";
                }
            }

            return "Kawa";
        }

        private Pozycja_Menu Utworz_Z_Formularza(int id)
        {
            string nazwa = Pole_Nazwa.Text;
            bool czy_dostepna = Pole_Dostepna.IsChecked == true;

            if (!Komunikaty.Czytaj_Kwote(Pole_Cena.Text, out decimal cena))
            {
                throw new ArgumentException("Cena musi być liczbą, np. 12,50.");
            }

            switch (Wybrany_Typ())
            {
                case "Kawa":
                    return new Kawa(nazwa, cena, Czytaj_Liczbe(Pole_Pojemnosc, "Pojemność"),
                        Pole_Z_Mlekiem.IsChecked == true, czy_dostepna, id);
                case "Napój":
                    return new Napoj(nazwa, cena, Czytaj_Liczbe(Pole_Pojemnosc, "Pojemność"), czy_dostepna, id);
                case "Deser":
                    return new Deser(nazwa, cena, Czytaj_Liczbe(Pole_Waga, "Waga"), czy_dostepna, id);
                default:
                    return new Przekaska(nazwa, cena, Pole_Wegetarianska.IsChecked == true, czy_dostepna, id);
            }
        }

        private static int Czytaj_Liczbe(TextBox pole, string nazwa_pola)
        {
            if (!int.TryParse(pole.Text.Trim(), out int liczba))
            {
                throw new ArgumentException($"{nazwa_pola} musi być liczbą całkowitą.");
            }

            return liczba;
        }

        private void Dodaj_Pozycje(object sender, RoutedEventArgs e)
        {
            try
            {
                _repozytorium.Dodaj(Utworz_Z_Formularza(0));
                Odswiez();
                Resetuj_Formularz();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Zapisz_Zmiany(object sender, RoutedEventArgs e)
        {
            if (Tabela_Menu.SelectedItem is not Pozycja_Menu wybrana)
            {
                Komunikaty.Informacja("Najpierw zaznacz pozycję w tabeli.");
                return;
            }

            try
            {
                _repozytorium.Zaktualizuj(Utworz_Z_Formularza(wybrana.Id));
                Odswiez();
                Resetuj_Formularz();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Usun_Pozycje(object sender, RoutedEventArgs e)
        {
            if (Tabela_Menu.SelectedItem is not Pozycja_Menu wybrana)
            {
                Komunikaty.Informacja("Najpierw zaznacz pozycję w tabeli.");
                return;
            }

            if (!Komunikaty.Potwierdz($"Usunąć pozycję \"{wybrana.Nazwa}\" z menu?"))
            {
                return;
            }

            try
            {
                _repozytorium.Usun(wybrana.Id);
                Odswiez();
                Resetuj_Formularz();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Wyczysc_Formularz(object sender, RoutedEventArgs e)
        {
            Resetuj_Formularz();
        }

        private void Resetuj_Formularz()
        {
            Tabela_Menu.SelectedItem = null;
            Panel_Typow.IsEnabled = true;
            Pole_Nazwa.Clear();
            Pole_Cena.Clear();
            Pole_Pojemnosc.Clear();
            Pole_Waga.Clear();
            Pole_Z_Mlekiem.IsChecked = false;
            Pole_Wegetarianska.IsChecked = false;
            Pole_Dostepna.IsChecked = true;
        }

        private void Zmiana_Typu(object sender, RoutedEventArgs e)
        {
            if (Panel_Napoj == null || Pole_Z_Mlekiem == null || Panel_Deser == null || Pole_Wegetarianska == null)
            {
                return;
            }

            string typ = Wybrany_Typ();
            Panel_Napoj.Visibility = typ == "Kawa" || typ == "Napój" ? Visibility.Visible : Visibility.Collapsed;
            Pole_Z_Mlekiem.Visibility = typ == "Kawa" ? Visibility.Visible : Visibility.Collapsed;
            Panel_Deser.Visibility = typ == "Deser" ? Visibility.Visible : Visibility.Collapsed;
            Pole_Wegetarianska.Visibility = typ == "Przekąska" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Zmiana_Zaznaczenia(object sender, SelectionChangedEventArgs e)
        {
            if (Tabela_Menu.SelectedItem is not Pozycja_Menu pozycja)
            {
                Panel_Typow.IsEnabled = true;
                return;
            }

            Panel_Typow.IsEnabled = false;
            foreach (RadioButton przycisk in Panel_Typow.Children)
            {
                przycisk.IsChecked = przycisk.Content.ToString() == pozycja.Typ_Pozycji;
            }

            Pole_Nazwa.Text = pozycja.Nazwa;
            Pole_Cena.Text = pozycja.Cena.ToString("F2");
            Pole_Dostepna.IsChecked = pozycja.Czy_Dostepna;

            if (pozycja is Napoj napoj)
            {
                Pole_Pojemnosc.Text = napoj.Pojemnosc_Ml.ToString();
            }

            if (pozycja is Kawa kawa)
            {
                Pole_Z_Mlekiem.IsChecked = kawa.Czy_Z_Mlekiem;
            }

            if (pozycja is Deser deser)
            {
                Pole_Waga.Text = deser.Waga_G.ToString();
            }

            if (pozycja is Przekaska przekaska)
            {
                Pole_Wegetarianska.IsChecked = przekaska.Czy_Wegetarianska;
            }
        }
    }
}
