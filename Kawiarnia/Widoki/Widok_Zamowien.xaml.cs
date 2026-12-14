using Kawiarnia.Dane;
using Kawiarnia.Modele;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Kawiarnia.Widoki
{
    // Zakładka do przyjmowania zamówień
    public partial class Widok_Zamowien : UserControl, I_Odswiezalny
    {
        private readonly Repozytorium_Menu _menu = new Repozytorium_Menu(Baza_Danych.Connection_String);
        private readonly Repozytorium_Stolikow _stoliki = new Repozytorium_Stolikow(Baza_Danych.Connection_String);
        private readonly Repozytorium_Zamowien _zamowienia = new Repozytorium_Zamowien(Baza_Danych.Connection_String);
        private readonly Repozytorium_Paragonow _paragony = new Repozytorium_Paragonow(Baza_Danych.Connection_String);

        private Zamowienie? _zamowienie;
        private int _id_stolika;

        public Widok_Zamowien()
        {
            InitializeComponent();
        }

        public void Odswiez()
        {
            Wczytaj_Menu();
            Wczytaj_Stoliki();
        }

        private string Wybrana_Kategoria()
        {
            foreach (RadioButton przycisk in Panel_Kategorii.Children)
            {
                if (przycisk.IsChecked == true)
                {
                    return przycisk.Content.ToString() ?? "";
                }
            }

            return "Wszystkie";
        }

        private void Wczytaj_Menu()
        {
            try
            {
                string kategoria = Wybrana_Kategoria();
                List<Pozycja_Menu> dostepne = new List<Pozycja_Menu>();

                foreach (Pozycja_Menu pozycja in _menu.Pobierz_Wszystkie())
                {
                    bool pasuje = kategoria == "Wszystkie" || pozycja.Typ_Pozycji == kategoria;

                    bool znaleziona = pozycja.Nazwa.Contains(Pole_Szukaj.Text.Trim(),
                        StringComparison.CurrentCultureIgnoreCase);

                    if (pozycja.Czy_Dostepna && pasuje && znaleziona)
                    {
                        dostepne.Add(pozycja);
                    }
                }

                Tabela_Menu.ItemsSource = dostepne;
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się wczytać menu.\n\n{blad.Message}");
            }
        }

        private void Wczytaj_Stoliki()
        {
            try
            {
                Pozycja_Zamowienia? zaznaczona = Tabela_Zamowienia.SelectedItem as Pozycja_Zamowienia;
                int? wybrane_id = (Lista_Stolikow.SelectedItem as Stolik)?.Id;
                List<Stolik> stoliki = _stoliki.Pobierz_Wszystkie();
                Lista_Stolikow.ItemsSource = stoliki;
                Lista_Stolikow.SelectedItem = stoliki.Find(stolik => stolik.Id == wybrane_id);
                Wczytaj_Zamowienie();
                Zaznacz_Pozycje(zaznaczona);

                int wolne = stoliki.FindAll(stolik => !stolik.Czy_Zajety).Count;
                Tekst_Wolne.Text = $"Wolne stoliki: {wolne} z {stoliki.Count}";
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się wczytać stolików.\n\n{blad.Message}");
            }
        }

        private void Zaznacz_Pozycje(Pozycja_Zamowienia? poprzednia)
        {
            if (_zamowienie == null || poprzednia == null)
            {
                return;
            }

            foreach (Pozycja_Zamowienia pozycja in _zamowienie.Pozycje)
            {
                if (pozycja.Nazwa == poprzednia.Nazwa && pozycja.Cena_Jednostkowa == poprzednia.Cena_Jednostkowa)
                {
                    Tabela_Zamowienia.SelectedItem = pozycja;
                    return;
                }
            }
        }

        private void Wczytaj_Zamowienie()
        {
            _zamowienie = null;

            if (Lista_Stolikow.SelectedItem is Stolik stolik)
            {
                _zamowienie = _zamowienia.Pobierz_Otwarte(stolik);
            }

            Pokaz_Zamowienie();
        }

        private void Pokaz_Zamowienie()
        {
            Tabela_Zamowienia.ItemsSource = null;
            Tabela_Zamowienia.ItemsSource = _zamowienie?.Pozycje;
            Tekst_Suma.Text = $"Suma: {_zamowienie?.Suma ?? 0M:F2} zł";
            Pokaz_Reszte();

            if (Lista_Stolikow.SelectedItem is not Stolik stolik)
            {
                Tekst_Naglowek.Text = "Wybierz stolik";
            }
            else if (_zamowienie == null)
            {
                Tekst_Naglowek.Text = $"Stolik {stolik.Numer} - brak zamówienia";
            }
            else
            {
                Tekst_Naglowek.Text = $"Stolik {stolik.Numer} - zamówienie od {_zamowienie.Data_Otwarcia:HH:mm}";
            }
        }

        private void Pokaz_Reszte()
        {
            Tekst_Reszta.Text = string.Empty;

            if (_zamowienie == null || Wybor_Gotowka.IsChecked != true ||
                !Komunikaty.Czytaj_Kwote(Pole_Wplata.Text, out decimal wplacono))
            {
                return;
            }

            decimal roznica = wplacono - _zamowienie.Suma;
            Tekst_Reszta.Text = roznica >= 0M ? $"Reszta: {roznica:F2} zł" : $"Brakuje: {-roznica:F2} zł";
        }

        private void Zapisz_Zamowienie()
        {
            if (_zamowienie == null)
            {
                return;
            }

            if (_zamowienie.Pozycje.Count > 0)
            {
                _zamowienia.Zapisz(_zamowienie);
            }
            else if (_zamowienie.Id != 0)
            {
                _zamowienia.Usun(_zamowienie.Id);
            }

            Wczytaj_Stoliki();
        }

        private void Dodaj_Wybrana_Pozycje()
        {
            if (Lista_Stolikow.SelectedItem is not Stolik stolik)
            {
                Komunikaty.Informacja("Najpierw wybierz stolik.");
                return;
            }

            if (Tabela_Menu.SelectedItem is not Pozycja_Menu pozycja)
            {
                Komunikaty.Informacja("Najpierw zaznacz pozycję w menu.");
                return;
            }

            if (!int.TryParse(Pole_Ilosc.Text.Trim(), out int ilosc))
            {
                Komunikaty.Blad("Ilość musi być liczbą całkowitą.");
                return;
            }

            try
            {
                Zamowienie zamowienie = _zamowienie ?? new Zamowienie(stolik.Id, stolik.Numer, DateTime.Now);
                zamowienie.Dodaj_Pozycje(pozycja, ilosc);
                _zamowienie = zamowienie;
                Zapisz_Zamowienie();
                Pole_Ilosc.Text = "1";
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Zmien_Ilosc_Zaznaczonej(int zmiana)
        {
            if (_zamowienie == null || Tabela_Zamowienia.SelectedItem is not Pozycja_Zamowienia pozycja)
            {
                Komunikaty.Informacja("Najpierw zaznacz pozycję w zamówieniu.");
                return;
            }

            try
            {
                if (pozycja.Ilosc + zmiana == 0)
                {
                    _zamowienie.Usun_Pozycje(pozycja);
                }
                else
                {
                    pozycja.Zmien_Ilosc(pozycja.Ilosc + zmiana);
                }

                Zapisz_Zamowienie();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Dodaj_Do_Zamowienia(object sender, RoutedEventArgs e)
        {
            Dodaj_Wybrana_Pozycje();
        }

        private void Dwuklik_W_Menu(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is FrameworkElement element && element.DataContext is Pozycja_Menu)
            {
                Dodaj_Wybrana_Pozycje();
            }
        }

        private void Zmniejsz_Ilosc(object sender, RoutedEventArgs e)
        {
            Zmien_Ilosc_Zaznaczonej(-1);
        }

        private void Zwieksz_Ilosc(object sender, RoutedEventArgs e)
        {
            Zmien_Ilosc_Zaznaczonej(1);
        }

        private void Usun_Pozycje(object sender, RoutedEventArgs e)
        {
            if (_zamowienie == null || Tabela_Zamowienia.SelectedItem is not Pozycja_Zamowienia pozycja)
            {
                Komunikaty.Informacja("Najpierw zaznacz pozycję w zamówieniu.");
                return;
            }

            try
            {
                _zamowienie.Usun_Pozycje(pozycja);
                Zapisz_Zamowienie();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Anuluj_Zamowienie(object sender, RoutedEventArgs e)
        {
            if (_zamowienie == null)
            {
                Komunikaty.Informacja("Wybrany stolik nie ma otwartego zamówienia.");
                return;
            }

            if (!Komunikaty.Potwierdz("Anulować całe zamówienie?"))
            {
                return;
            }

            try
            {
                _zamowienia.Usun(_zamowienie.Id);
                Wczytaj_Stoliki();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Wystaw_Paragon(object sender, RoutedEventArgs e)
        {
            if (_zamowienie == null)
            {
                Komunikaty.Informacja("Nie ma zamówienia do rozliczenia.");
                return;
            }

            try
            {
                Platnosc platnosc;

                if (Wybor_Gotowka.IsChecked == true)
                {
                    if (!Komunikaty.Czytaj_Kwote(Pole_Wplata.Text, out decimal wplacono))
                    {
                        Komunikaty.Blad("Wpisz wpłaconą kwotę, np. 50 albo 50,50.");
                        return;
                    }

                    platnosc = new Platnosc_Gotowka(_zamowienie.Suma, wplacono);
                }
                else
                {
                    platnosc = new Platnosc_Karta(_zamowienie.Suma);
                }

                Paragon paragon = _paragony.Wystaw(_zamowienie, platnosc);
                Pole_Wplata.Clear();
                Wczytaj_Stoliki();

                Okno_Paragonu okno = new Okno_Paragonu(paragon);
                okno.Owner = Window.GetWindow(this);
                okno.ShowDialog();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Zmiana_Stolika(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Lista_Stolikow.SelectedItem is Stolik stolik && stolik.Id != _id_stolika)
                {
                    _id_stolika = stolik.Id;
                    Pole_Wplata.Clear();
                }

                Wczytaj_Zamowienie();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Zmiana_Kategorii(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
            {
                Wczytaj_Menu();
            }
        }

        private void Zmiana_Szukania(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
            {
                Wczytaj_Menu();
            }
        }

        private void Zmiana_Wplaty(object sender, TextChangedEventArgs e)
        {
            Pokaz_Reszte();
        }

        private void Zmiana_Platnosci(object sender, RoutedEventArgs e)
        {
            if (Panel_Gotowka != null)
            {
                Panel_Gotowka.Visibility = Wybor_Gotowka.IsChecked == true
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                Pokaz_Reszte();
            }
        }
    }
}
