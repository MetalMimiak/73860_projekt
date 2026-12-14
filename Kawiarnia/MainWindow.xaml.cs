using Kawiarnia.Dane;
using Kawiarnia.Widoki;
using System.Windows;
using System.Windows.Controls;

namespace Kawiarnia
{
    // Okno główne z zakładkami
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                Baza_Danych.Utworz_Baze();
                Odswiez_Aktywna_Zakladke();
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się otworzyć bazy danych.\n\n{blad.Message}");
            }
        }

        private void Zmiana_Zakladki(object sender, SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == Zakladki && IsLoaded)
            {
                Odswiez_Aktywna_Zakladke();
            }
        }

        private void Odswiez_Aktywna_Zakladke()
        {
            if (Zakladki.SelectedContent is I_Odswiezalny widok)
            {
                widok.Odswiez();
            }
            else if (Zakladki.Items[0] is TabItem { Content: I_Odswiezalny pierwszy })
            {
                pierwszy.Odswiez();
            }
        }
    }
}
