using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using Uzor.Wpf.Services;
using Znak.Gallery.Browse;

namespace Znak.Gallery
{
  // A foto de tudo sem aparecer na tela de ninguém (Znak.Gallery.exe --snapshots pasta [--lang en]): a janela abre fora
  // da área visível, sem barra de tarefas e sem poder ser ativada, e cada cena vira PNG, no escuro e no claro.
  // Com --readme pasta saem as capturas do README, no molde das do Provodnik.
  internal static class Snapshots
  {
    private const int ExStyle = -20;
    private const nint NoActivate = 0x08000000;
    private const nint ToolWindow = 0x00000080;

    // As do README: em 2x, com o canto, o contorno e a sombra da janela do Windows 11 e folga transparente em volta
    private const double Scale = 2;
    private const double Radius = 8;
    private const double Padding = 32;

    public static async Task RunAsync(MainWindow window, string folder)
    {
      Directory.CreateDirectory(folder);
      var log = new List<string>();
      await OpenOffscreenAsync(window).ConfigureAwait(true);

      var browse = window.Browse;
      foreach (var dark in new[] { true, false })
      {
        ThemeService.Apply(dark);
        var theme = dark ? "escuro" : "claro";

        window.ShowOverview();
        await Shot(window, folder, $"{theme}-01-inicio").ConfigureAwait(true);

        window.ShowCategory(null);
        await Shot(window, folder, $"{theme}-02-todos").ConfigureAwait(true);

        window.ShowCategory(SymbolCategory.Weather);
        await Select(window, Symbol.CloudSunRainFill).ConfigureAwait(true);
        await Shot(window, folder, $"{theme}-03-clima").ConfigureAwait(true);

        window.ShowCategory(null);
        browse.Query = Text.English ? "arrow up" : "seta pra cima";
        await Shot(window, folder, $"{theme}-04-busca").ConfigureAwait(true);

        window.ShowCategory(SymbolCategory.Health);
        browse.Size = GlyphSize.Large;
        await Select(window, Symbol.HeartFill).ConfigureAwait(true);
        await Shot(window, folder, $"{theme}-05-grande").ConfigureAwait(true);
        browse.Size = GlyphSize.Medium;

        window.ShowCategory(null);
        browse.Query = "zzzzqq";
        await Shot(window, folder, $"{theme}-06-vazio").ConfigureAwait(true);
        browse.Query = "";

        window.ShowOverview();
        window.HomePage.ScrollToEnd();
        await Shot(window, folder, $"{theme}-09-como-usar").ConfigureAwait(true);
      }

      // A janela estreita, no mínimo que ela deixa
      ThemeService.Apply(dark: true);
      window.Width = window.MinWidth;
      window.ShowCategory(SymbolCategory.Arrows);
      await Shot(window, folder, "escuro-07-estreito").ConfigureAwait(true);
      window.ShowOverview();
      await Shot(window, folder, "escuro-08-inicio-estreito").ConfigureAwait(true);

      var handle = new WindowInteropHelper(window).Handle;
      log.Add($"Janela do Znak na frente: {GetForegroundWindow() == handle}");
      await File.WriteAllLinesAsync(Path.Combine(folder, "snapshots.log"), log).ConfigureAwait(true);
      window.Close();
    }

    public static async Task ReadmeAsync(MainWindow window, string folder)
    {
      Directory.CreateDirectory(folder);
      window.Width = 1200;
      window.Height = 780;
      await OpenOffscreenAsync(window).ConfigureAwait(true);
      var browse = window.Browse;

      ThemeService.Apply(dark: true);
      window.ShowCategory(SymbolCategory.Weather);
      await Select(window, Symbol.CloudSunRainFill).ConfigureAwait(true);
      await Framed(window, folder, "browse").ConfigureAwait(true);

      window.ShowOverview();
      await Framed(window, folder, "overview").ConfigureAwait(true);

      window.ShowCategory(null);
      browse.Query = Text.English ? "arrow up" : "seta pra cima";
      await Framed(window, folder, "search").ConfigureAwait(true);
      browse.Query = "";

      ThemeService.Apply(dark: false);
      window.ShowCategory(SymbolCategory.Health);
      browse.Size = GlyphSize.Large;
      await Select(window, Symbol.HeartFill).ConfigureAwait(true);
      await Framed(window, folder, "light").ConfigureAwait(true);

      window.Close();
    }

    // Fora da tela, sem barra de tarefas e sem poder ser ativada
    private static async Task OpenOffscreenAsync(Window window)
    {
      window.WindowStartupLocation = WindowStartupLocation.Manual;
      window.Left = -32000;
      window.Top = -32000;
      window.ShowActivated = false;
      window.ShowInTaskbar = false;
      // Lançada do terminal a janela ganha o direito de ir pra frente: sem poder ser ativada, não toma o foco de ninguém
      window.SourceInitialized += (_, _) =>
      {
        var handle = new WindowInteropHelper(window).Handle;
        SetWindowLongPtr(handle, ExStyle, GetWindowLongPtr(handle, ExStyle) | NoActivate | ToolWindow);
      };
      window.Show();
      await Task.Delay(800).ConfigureAwait(true);
    }

    // A janela como o Windows 11 mostra, sobre fundo transparente: fica bem no tema claro e no escuro do GitHub
    private static async Task Framed(Window window, string folder, string name)
    {
      await Task.Delay(900).ConfigureAwait(true);
      window.UpdateLayout();
      var width = window.ActualWidth;
      var height = window.ActualHeight;
      var content = new RenderTargetBitmap((int)(width * Scale), (int)(height * Scale), 96 * Scale, 96 * Scale, PixelFormats.Pbgra32);
      content.Render(window);

      var corners = new CornerRadius(Radius);
      var outline = ThemeService.IsDark ? Color.FromArgb(0x30, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x26, 0x00, 0x00, 0x00);
      var frame = new Border
      {
        Width = width,
        Height = height,
        CornerRadius = corners,
        Background = (Brush)window.FindResource("Window.FallbackBrush"),
        Effect = new DropShadowEffect { BlurRadius = 36, ShadowDepth = 8, Direction = 270, Opacity = ThemeService.IsDark ? 0.45 : 0.25, Color = Colors.Black },
        Child = new Grid
        {
          Children =
          {
            new Image { Source = content, Width = width, Height = height, Clip = new RectangleGeometry(new Rect(0, 0, width, height), Radius, Radius) },
            new Border { CornerRadius = corners, BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(outline) },
          },
        },
      };
      var page = new Grid { Margin = new Thickness(Padding), Children = { frame } };
      var size = new Size(width + 2 * Padding, height + 2 * Padding);
      page.Measure(size);
      page.Arrange(new Rect(size));
      page.UpdateLayout();

      var image = new RenderTargetBitmap((int)(size.Width * Scale), (int)(size.Height * Scale), 96 * Scale, 96 * Scale, PixelFormats.Pbgra32);
      image.Render(page);
      var encoder = new PngBitmapEncoder();
      encoder.Frames.Add(BitmapFrame.Create(image));
      using var file = File.Create(Path.Combine(folder, name + ".png"));
      encoder.Save(file);
    }

    private static async Task Select(MainWindow window, Symbol symbol)
    {
      await Task.Delay(300).ConfigureAwait(true);
      var item = window.Browse.Results.FirstOrDefault(i => i.Symbol == symbol);
      window.Browse.SelectCommand.Execute(item);
      window.BrowsePage.ShowSelected();
    }

    private static async Task Shot(Window window, string folder, string name)
    {
      await Task.Delay(700).ConfigureAwait(true);
      window.UpdateLayout();
      var dpi = VisualTreeHelper.GetDpi(window);
      var bitmap = new RenderTargetBitmap(
        (int)Math.Ceiling(window.ActualWidth * dpi.DpiScaleX),
        (int)Math.Ceiling(window.ActualHeight * dpi.DpiScaleY),
        dpi.PixelsPerInchX,
        dpi.PixelsPerInchY,
        PixelFormats.Pbgra32);
      bitmap.Render(window);
      var encoder = new PngBitmapEncoder();
      encoder.Frames.Add(BitmapFrame.Create(bitmap));
      using var file = File.Create(Path.Combine(folder, name + ".png"));
      encoder.Save(file);
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern nint GetWindowLongPtr(nint window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern nint SetWindowLongPtr(nint window, int index, nint value);

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();
  }
}
