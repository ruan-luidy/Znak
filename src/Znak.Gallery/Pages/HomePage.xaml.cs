using System.Windows;
using System.Windows.Controls;
using Uzor.Wpf.Services;

namespace Znak.Gallery.Pages
{
  public partial class HomePage : UserControl
  {
    public const string Xmlns = "xmlns:znak=\"https://github.com/ruan-luidy/Znak\"";

    public const string XamlSample = Xmlns + "\n<znak:SymbolIcon Symbol=\"HeartFill\" />\n<znak:SymbolIcon Symbol=\"gearshape.fill\" Size=\"16\" />";

    public const string GeometrySample = "<Path Data=\"{znak:Sf TrashFill}\" Stretch=\"Uniform\" />\n<Button hc:IconElement.Geometry=\"{znak:Sf Bell, Framed=True}\" />";

    public const string CodeSample = "var heart = Symbol.HeartFill.Geometry();\nvar svg = Symbol.Bolt.Svg();\nforeach (var s in Symbols.Search(\"arrow up\")) Console.WriteLine(s.Name());";

    // O mosaico do hero: símbolos de várias categorias, alguns no azul
    private static readonly Symbol[] MosaicSymbols =
    [
      Symbol.HeartFill, Symbol.StarFill, Symbol.BoltFill, Symbol.CloudSunRainFill, Symbol.LeafFill, Symbol.FlameFill, Symbol.Airplane,
      Symbol.CarFill, Symbol.GamecontrollerFill, Symbol.CameraFill, Symbol.MusicNote, Symbol.PaperplaneFill, Symbol.BellFill, Symbol.LockFill,
      Symbol.GlobeAmericasFill, Symbol.GearshapeFill, Symbol.TrashFill, Symbol.FolderFill, Symbol.Magnifyingglass, Symbol.Person2Fill, Symbol.HouseFill,
      Symbol.CartFill, Symbol.ClockFill, Symbol.Wifi, Symbol.MoonStarsFill, Symbol.Sparkles, Symbol.FigureRun, Symbol.PaintbrushPointedFill,
    ];

    public HomePage()
    {
      InitializeComponent();
      SymbolCount.Text = Symbols.Count.ToString("N0", Text.Culture);
      CategoryCount.Text = Enum.GetValues<SymbolCategory>().Length.ToString(Text.Culture);
      PackSize.Text = $"{PackBytes() / 1024:N0} KB";

      for (var i = 0; i < MosaicSymbols.Length; i++)
      {
        var icon = new SymbolIcon { Symbol = MosaicSymbols[i], Size = 28 };
        if (i % 9 == 4)
          icon.SetResourceReference(SymbolIcon.ForegroundProperty, "PrimaryBrush");
        Mosaic.Children.Add(new Border { Width = 58, Height = 58, Child = icon });
      }

      Categories.ItemsSource = Enum.GetValues<SymbolCategory>()
        .OrderBy(Text.Category, StringComparer.CurrentCulture)
        .Select(CategoryCard.Of)
        .ToList();
    }

    public event EventHandler<SymbolCategory?>? Open;

    public void ScrollToEnd() => Scroll.ScrollToEnd();

    private static long PackBytes()
    {
      using var pack = typeof(Symbols).Assembly.GetManifestResourceStream("Znak.symbols.znak");
      return pack?.Length ?? 0;
    }

    // O mosaico no meio da altura do hero, qualquer que seja ela
    private void Hero_SizeChanged(object sender, SizeChangedEventArgs e)
    {
      Mosaic.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
      Canvas.SetTop(Mosaic, (e.NewSize.Height - Mosaic.DesiredSize.Height) / 2);
    }

    private void Browse_Click(object sender, RoutedEventArgs e) => Open?.Invoke(this, null);

    private void Category_Click(object sender, RoutedEventArgs e)
    {
      if (sender is FrameworkElement { Tag: CategoryCard card })
        Open?.Invoke(this, card.Category);
    }

    private void CopyXmlns_Click(object sender, RoutedEventArgs e)
    {
      try
      {
        Clipboard.SetText(Xmlns);
        ToastService.Success(Text.CopiedWhat("xmlns"), Text.Copied);
      }
      catch (System.Runtime.InteropServices.COMException)
      {
        // a área de transferência presa por outro programa
      }
    }
  }

  // Uma categoria no início: o ícone, quantos tem e um símbolo de cada uma das primeiras famílias dela
  public sealed record CategoryCard(SymbolCategory Category, string Name, string CountText, Symbol Icon, IReadOnlyList<Symbol> Samples)
  {
    public static CategoryCard Of(SymbolCategory category)
    {
      var symbols = Symbols.In(category).ToList();
      var samples = symbols
        .GroupBy(s => s.Name().Split('.')[0])
        .Select(g => g.FirstOrDefault(s => s.Name() == g.Key + ".fill", g.First()))
        .Where(s => s != Catalog.IconOf(category))
        .Take(7)
        .ToList();
      return new CategoryCard(category, Text.Category(category), Text.Count(symbols.Count), Catalog.IconOf(category), samples);
    }
  }
}
