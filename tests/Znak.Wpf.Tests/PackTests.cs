using System.IO;
using System.Text.Json;
using System.Windows.Media;

namespace Znak.Tests
{
  public class PackTests
  {
    private static readonly Lazy<Dictionary<string, string>> Source = new(() =>
    {
      using var json = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "symbolSet.json")));
      return json.RootElement.GetProperty("symbols").EnumerateObject()
        .ToDictionary(e => e.Name, e => e.Value.GetProperty("bold").GetProperty("path").GetString()!);
    });

    [Fact]
    public void OPacoteTemTodosOsSimbolosDoEnumNaMesmaOrdem()
    {
      Assert.Equal(Source.Value.Count, Symbols.Count);
      Assert.Equal(Enum.GetValues<Symbol>().Length, Symbols.Count);
      Assert.Equal(Source.Value.Keys, Symbols.All.Select(s => s.Name()));
      Assert.Equal(28, Symbols.PointSize);
    }

    [Fact]
    public void ONomeDoEnumVemDoNomeDaApple()
    {
      Assert.Equal("gearshape.fill", Symbol.GearshapeFill.Name());
      Assert.Equal("0.circle", Symbol.Number0Circle.Name());
      Assert.Equal("square.and.arrow.up.trianglebadge.exclamationmark", Symbol.SquareAndArrowUpTrianglebadgeExclamationmark.Name());
    }

    [Fact]
    public void ODesenhoDeCadaSimboloBateComOPathOriginal()
    {
      foreach (var (name, path) in Source.Value)
      {
        var expected = Geometry.Parse(path).Bounds;
        var actual = Symbols.Parse(name).Geometry().Bounds;
        Assert.True(Same(expected, actual), $"{name}: {expected} != {actual}");
      }
    }

    [Fact]
    public void OPathDataVoltaNoMesmoDesenho()
    {
      foreach (var symbol in Symbols.All)
        Assert.True(Same(symbol.Geometry().Bounds, Geometry.Parse(symbol.PathData()).Bounds), symbol.Name());
    }

    [Fact]
    public void AGeometryVemCongeladaESempreAMesma()
    {
      var geometry = Symbol.HeartFill.Geometry();
      Assert.True(geometry.IsFrozen);
      Assert.Same(geometry, Symbol.HeartFill.Geometry());
      Assert.Equal(FillRule.Nonzero, ((StreamGeometry)geometry).FillRule);
    }

    [Fact]
    public void OQuadroFixoEQuadradoEComportaOSimbolo()
    {
      var minus = Symbol.Minus.FramedGeometry().Bounds;
      Assert.Equal(Symbols.FrameSize, minus.Width, 3);
      Assert.Equal(Symbols.FrameSize, minus.Height, 3);

      var wide = Symbol.Person3Fill.FramedGeometry().Bounds;
      Assert.Equal(Symbol.Person3Fill.Size().Width, wide.Width, 1);
      Assert.Equal(wide.Width, wide.Height, 2);
    }

    [Fact]
    public void OSvgTemOTamanhoEOPath()
    {
      var svg = Symbol.Heart.Svg("#fff");
      Assert.StartsWith("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 ", svg, StringComparison.Ordinal);
      Assert.Contains($"d=\"{Symbol.Heart.PathData()}\"", svg, StringComparison.Ordinal);
      Assert.Contains("fill=\"#fff\"", svg, StringComparison.Ordinal);
    }

    // A geometria cai em float no pacote: até 0,001 de diferença no corpo 28
    private static bool Same(System.Windows.Rect a, System.Windows.Rect b) =>
      Math.Abs(a.X - b.X) < 0.001 && Math.Abs(a.Y - b.Y) < 0.001
      && Math.Abs(a.Width - b.Width) < 0.001 && Math.Abs(a.Height - b.Height) < 0.001;
  }
}
