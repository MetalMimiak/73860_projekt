using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace Kawiarnia
{
    // Uruchomienie programu z polskim formatem liczb i dat
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            CultureInfo kultura = new CultureInfo("pl-PL");
            CultureInfo.DefaultThreadCurrentCulture = kultura;
            CultureInfo.DefaultThreadCurrentUICulture = kultura;
            Thread.CurrentThread.CurrentCulture = kultura;

            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(kultura.IetfLanguageTag)));

            base.OnStartup(e);
        }
    }
}
