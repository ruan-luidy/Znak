using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using Uzor.Wpf.Services;

namespace Znak.Gallery
{
  public partial class App : Application
  {
    protected override async void OnStartup(StartupEventArgs e)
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
      var folder = Option(e.Args, "--snapshots");
      var readme = Option(e.Args, "--readme");
      var window = new MainWindow(snapshots: folder is not null || readme is not null);
      MainWindow = window;
      if (folder is not null)
      {
        await Snapshots.RunAsync(window, folder).ConfigureAwait(true);
        return;
      }

      if (readme is not null)
      {
        await Snapshots.ReadmeAsync(window, readme).ConfigureAwait(true);
        return;
      }

      window.Show();
    }

    private static string? Option(string[] args, string name)
    {
      var at = Array.IndexOf(args, name);
      return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
    }
  }
}
