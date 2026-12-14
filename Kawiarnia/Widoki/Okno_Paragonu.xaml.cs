using Kawiarnia.Modele;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace Kawiarnia.Widoki
{
    // Okno z treścią wystawionego paragonu
    public partial class Okno_Paragonu : Window
    {
        private readonly Paragon _paragon;

        public Okno_Paragonu(Paragon paragon)
        {
            InitializeComponent();
            _paragon = paragon;
            Pole_Tresc.Text = paragon.Generuj_Tekst();
        }

        public static void Zapisz_Do_Pliku(Paragon paragon)
        {
            SaveFileDialog okno_zapisu = new SaveFileDialog();
            okno_zapisu.FileName = $"paragon_{paragon.Numer}.txt";
            okno_zapisu.Filter = "Plik tekstowy (*.txt)|*.txt";

            if (okno_zapisu.ShowDialog() != true)
            {
                return;
            }

            try
            {
                File.WriteAllText(okno_zapisu.FileName, paragon.Generuj_Tekst());
            }
            catch (Exception blad)
            {
                Komunikaty.Blad($"Nie udało się zapisać pliku.\n\n{blad.Message}");
            }
        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            Zapisz_Do_Pliku(_paragon);
        }
    }
}
