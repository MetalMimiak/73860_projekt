using Kawiarnia.Dane;
using Kawiarnia.Modele;
using System.Windows;
using System.Windows.Controls;

namespace Kawiarnia.Widoki
{
    // Zakładka do edycji stolików
    public partial class Widok_Stolikow : UserControl, I_Odswiezalny
    {
        private readonly Repozytorium_Stolikow _repozytorium =
            new Repozytorium_Stolikow(Baza_Danych.Connection_String);

        private List<Stolik> _stoliki = new List<Stolik>();

        public Widok_Stolikow()
        {
            InitializeComponent();
        }

        public void Odswiez()
        {
            try
            {
                _stoliki = _repozytorium.Pobierz_Wszystkie();
                Tabela_Stolikow.ItemsSource = _stoliki;
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się wczytać stolików.\n\n{blad.Message}");
            }
        }

        private Stolik Utworz_Z_Formularza(int id)
        {
            if (!int.TryParse(Pole_Numer.Text.Trim(), out int numer) ||
                !int.TryParse(Pole_Miejsca.Text.Trim(), out int miejsca))
            {
                throw new ArgumentException("Numer stolika i liczba miejsc muszą być liczbami całkowitymi.");
            }

            foreach (Stolik istniejacy in _stoliki)
            {
                if (istniejacy.Numer == numer && istniejacy.Id != id)
                {
                    throw new ArgumentException($"Stolik o numerze {numer} już istnieje.");
                }
            }

            return new Stolik(numer, miejsca, id);
        }

        private void Dodaj_Stolik(object sender, RoutedEventArgs e)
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
            if (Tabela_Stolikow.SelectedItem is not Stolik wybrany)
            {
                Komunikaty.Informacja("Najpierw zaznacz stolik w tabeli.");
                return;
            }

            try
            {
                _repozytorium.Zaktualizuj(Utworz_Z_Formularza(wybrany.Id));
                Odswiez();
                Resetuj_Formularz();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad(blad.Message);
            }
        }

        private void Usun_Stolik(object sender, RoutedEventArgs e)
        {
            if (Tabela_Stolikow.SelectedItem is not Stolik wybrany)
            {
                Komunikaty.Informacja("Najpierw zaznacz stolik w tabeli.");
                return;
            }

            if (wybrany.Czy_Zajety)
            {
                Komunikaty.Blad("Nie można usunąć stolika z otwartym zamówieniem.");
                return;
            }

            if (!Komunikaty.Potwierdz($"Usunąć stolik numer {wybrany.Numer}?"))
            {
                return;
            }

            try
            {
                _repozytorium.Usun(wybrany.Id);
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
            Tabela_Stolikow.SelectedItem = null;
            Pole_Numer.Clear();
            Pole_Miejsca.Clear();
        }

        private void Zmiana_Zaznaczenia(object sender, SelectionChangedEventArgs e)
        {
            if (Tabela_Stolikow.SelectedItem is Stolik stolik)
            {
                Pole_Numer.Text = stolik.Numer.ToString();
                Pole_Miejsca.Text = stolik.Liczba_Miejsc.ToString();
            }
        }
    }
}
