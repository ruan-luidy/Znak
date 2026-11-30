using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using Uzor.Wpf.Services;

namespace Znak.Gallery
{
  public partial class App : Application
  {
    protected override void OnStartup(StartupEventArgs e)
    {
      base.OnStartup(e);
      if (Option(e.Args, "--lang") is { } lang)
        Text.English = lang != "pt";

      // Número e data no idioma da vitrine, no C# e no XAML
      CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = Text.Culture;
      CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = Text.Culture;
      FrameworkElement.LanguageProperty.OverrideMetadata(
        typeof(FrameworkElement),
        new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(Text.Culture.IetfLanguageTag)));

      ThemeService.Apply(dark: true);
      var window = new MainWindow();
      MainWindow = window;
      window.Show();
    }

    private static string? Option(string[] args, string name)
    {
      var at = Array.IndexOf(args, name);
      return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
    }
  }
}
