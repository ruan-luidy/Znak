using System.Collections.Concurrent;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Znak
{
  /// <summary>
  /// O catálogo dos SF Symbols: busca por nome e, pra cada <see cref="Symbol"/>, o nome da Apple, o tamanho, a
  /// categoria e o desenho. Tudo também como extensão (<c>Symbol.GearshapeFill.Geometry()</c>).
  /// </summary>
  public static class Symbols
  {
    /// <summary>Quanto o desenho cresce além do corpo no quadro de tamanho fixo: a maioria cabe com folga igual.</summary>
    public const double FrameRatio = 34.0 / 28.0;

    private static readonly Lazy<Symbol[]> Everything = new(() => Enumerable.Range(0, Pack.Instance.Names.Length).Select(i => (Symbol)i).ToArray());
    private static readonly ConcurrentDictionary<Symbol, Geometry> Framed = new();

    /// <summary>O corpo em que o desenho foi tirado: a <see cref="Geometry(Symbol)"/> vem nessa escala.</summary>
    public static double PointSize => Pack.Instance.Unit;

    /// <summary>O lado do quadro em que o símbolo vai centrado no tamanho fixo (<see cref="FramedGeometry"/>).</summary>
    public static double FrameSize => PointSize * FrameRatio;

    public static int Count => Pack.Instance.Names.Length;

    public static IReadOnlyList<Symbol> All => Everything.Value;

    public static IEnumerable<Symbol> In(SymbolCategory category) => All.Where(s => s.Category() == category);

    /// <summary>Aceita o nome da Apple (<c>gearshape.fill</c>) e o do enum (<c>GearshapeFill</c>).</summary>
    public static bool TryParse(string? text, out Symbol symbol)
    {
      symbol = default;
      if (string.IsNullOrWhiteSpace(text))
        return false;

      text = text.Trim();
      if (Pack.Instance.ByName.TryGetValue(text, out var index))
      {
        symbol = (Symbol)index;
        return true;
      }

      return !text.Contains('.', StringComparison.Ordinal)
        && !char.IsDigit(text[0])
        && Enum.TryParse(text, ignoreCase: true, out symbol)
        && Enum.IsDefined(symbol);
    }

    public static Symbol Parse(string text) =>
      TryParse(text, out var symbol) ? symbol : throw new FormatException($"'{text}' is not an SF Symbol.");

    /// <summary>
    /// Os símbolos com todas as palavras da busca no nome (<c>"arrow up circle"</c>), do mais parecido pro menos: nome
    /// igual, nome que começa com a busca, depois os mais curtos.
    /// </summary>
    public static IEnumerable<Symbol> Search(string? query)
    {
      var terms = (query ?? "").ToLowerInvariant().Split([' ', '.', '-', '_'], StringSplitOptions.RemoveEmptyEntries);
      if (terms.Length == 0)
        return All;

      var whole = string.Join('.', terms);
      var names = Pack.Instance.Names;
      return All
        .Where(s => terms.All(t => names[(int)s].Contains(t, StringComparison.Ordinal)))
        .OrderBy(s => names[(int)s] == whole ? 0 : names[(int)s].StartsWith(whole, StringComparison.Ordinal) ? 1 : 2)
        .ThenBy(s => names[(int)s].Length)
        .ThenBy(s => (int)s);
    }

    /// <summary>O nome da Apple: <c>gearshape.fill</c>.</summary>
    public static string Name(this Symbol symbol) => Pack.Instance.Names[Index(symbol)];

    public static SymbolCategory Category(this Symbol symbol) => Pack.Instance.Categories[Index(symbol)];

    /// <summary>Largura e altura do desenho no <see cref="PointSize"/>.</summary>
    public static Size Size(this Symbol symbol) => Pack.Instance.Sizes[Index(symbol)];

    /// <summary>O desenho no <see cref="PointSize"/>, justo no símbolo. Congelado e o mesmo a cada chamada.</summary>
    public static Geometry Geometry(this Symbol symbol) => Pack.Instance.Geometry(Index(symbol));

    /// <summary>
    /// O desenho centrado num quadro de <see cref="FrameSize"/> (ou maior, se o símbolo não couber): num Path com
    /// Stretch="Uniform" todos os símbolos saem no mesmo corpo, em vez de cada um esticar até a borda.
    /// </summary>
    public static Geometry FramedGeometry(this Symbol symbol) => Framed.GetOrAdd(symbol, s =>
    {
      var group = new GeometryGroup { FillRule = FillRule.Nonzero };
      var side = FrameOf(s);
      // Dois pontos soltos nos cantos marcam o quadro: não pintam nada, mas entram no Bounds do Stretch
      group.Children.Add(new LineGeometry(new Point(0, 0), new Point(0, 0)));
      group.Children.Add(new LineGeometry(new Point(side, side), new Point(side, side)));
      group.Children.Add(Centered(s, side));
      group.Freeze();
      return group;
    });

    /// <summary>O traço no formato do atributo <c>d</c> do SVG (e do Path.Data).</summary>
    public static string PathData(this Symbol symbol) => Pack.Instance.PathData(Index(symbol));

    /// <summary>Um SVG de uma linha, no tamanho do desenho.</summary>
    public static string Svg(this Symbol symbol, string fill = "currentColor")
    {
      var size = symbol.Size();
      var w = size.Width.ToString("0.####", CultureInfo.InvariantCulture);
      var h = size.Height.ToString("0.####", CultureInfo.InvariantCulture);
      return $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {w} {h}\" width=\"{w}\" height=\"{h}\"><path fill=\"{fill}\" d=\"{symbol.PathData()}\"/></svg>";
    }

    /// <summary>Uma imagem quadrada (o quadro do <see cref="FramedGeometry"/>) pra Image.Source, ícone de janela, menu.</summary>
    public static DrawingImage Image(this Symbol symbol, Brush brush)
    {
      var side = FrameOf(symbol);
      var drawing = new DrawingGroup();
      drawing.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, side, side))));
      drawing.Children.Add(new GeometryDrawing(brush, null, Centered(symbol, side)));
      var image = new DrawingImage(drawing);
      if (brush.IsFrozen)
        image.Freeze();
      return image;
    }

    // O lado do quadro: o do corpo, ou o do símbolo quando ele é maior (person.3, os carros de lado)
    internal static double FrameOf(Symbol symbol)
    {
      var size = symbol.Size();
      return Math.Max(FrameSize, Math.Max(size.Width, size.Height));
    }

    private static GeometryGroup Centered(Symbol symbol, double side)
    {
      var size = symbol.Size();
      var group = new GeometryGroup
      {
        Children = { symbol.Geometry() },
        Transform = new TranslateTransform((side - size.Width) / 2, (side - size.Height) / 2),
      };
      group.Freeze();
      return group;
    }

    private static int Index(Symbol symbol)
    {
      var index = (int)symbol;
      if ((uint)index >= (uint)Pack.Instance.Names.Length)
        throw new ArgumentOutOfRangeException(nameof(symbol), symbol, "Not a symbol in the pack.");
      return index;
    }
  }
}
