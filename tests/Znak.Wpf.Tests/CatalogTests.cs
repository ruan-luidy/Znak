namespace Znak.Tests
{
  public class CatalogTests
  {
    [Theory]
    [InlineData("gearshape.fill", Symbol.GearshapeFill)]
    [InlineData("GearshapeFill", Symbol.GearshapeFill)]
    [InlineData("gearshapefill", Symbol.GearshapeFill)]
    [InlineData(" heart ", Symbol.Heart)]
    [InlineData("0.circle", Symbol.Number0Circle)]
    [InlineData("Number0Circle", Symbol.Number0Circle)]
    public void AceitaONomeDaAppleEODoEnum(string text, Symbol expected)
    {
      Assert.True(Symbols.TryParse(text, out var symbol));
      Assert.Equal(expected, symbol);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("-1")]
    [InlineData("gearshape.fil")]
    [InlineData("Gear.Shape")]
    public void RecusaOQueNaoESimbolo(string? text)
    {
      Assert.False(Symbols.TryParse(text, out _));
      if (text is not null)
        Assert.Throws<FormatException>(() => Symbols.Parse(text));
    }

    [Fact]
    public void ABuscaPoeONomeIgualPrimeiroEPedeTodasAsPalavras()
    {
      Assert.Equal(Symbol.Gear, Symbols.Search("gear").First());
      Assert.Equal(Symbol.ArrowUpCircle, Symbols.Search("arrow up circle").First());
      Assert.All(Symbols.Search("arrow up circle"), s =>
      {
        var name = s.Name();
        Assert.Contains("arrow", name, StringComparison.Ordinal);
        Assert.Contains("up", name, StringComparison.Ordinal);
        Assert.Contains("circle", name, StringComparison.Ordinal);
      });
      Assert.Equal(Symbols.Count, Symbols.Search("  ").Count());
      Assert.Empty(Symbols.Search("zzzzqq"));
    }

    [Theory]
    [InlineData(Symbol.CloudSunFill, SymbolCategory.Weather)]
    [InlineData(Symbol.ArrowUp, SymbolCategory.Arrows)]
    [InlineData(Symbol.SquareAndArrowUp, SymbolCategory.Arrows)]
    [InlineData(Symbol.CarSideFill, SymbolCategory.Transportation)]
    [InlineData(Symbol.CarTopDoorFrontLeftOpen, SymbolCategory.Automotive)]
    [InlineData(Symbol.FigureRun, SymbolCategory.Fitness)]
    [InlineData(Symbol.FigureWalk, SymbolCategory.Human)]
    [InlineData(Symbol.FigureRoll, SymbolCategory.Accessibility)]
    [InlineData(Symbol.Number5Circle, SymbolCategory.Indices)]
    [InlineData(Symbol.XSquareroot, SymbolCategory.Math)]
    [InlineData(Symbol.PlusViewfinder, SymbolCategory.CamerasAndPhotos)]
    [InlineData(Symbol.CheckmarkShield, SymbolCategory.PrivacyAndSecurity)]
    [InlineData(Symbol.DollarsignCircle, SymbolCategory.Commerce)]
    [InlineData(Symbol.RublesignCircle, SymbolCategory.Commerce)]
    [InlineData(Symbol.HeartFill, SymbolCategory.Health)]
    [InlineData(Symbol.LJoystick, SymbolCategory.Gaming)]
    [InlineData(Symbol.Folder, SymbolCategory.ObjectsAndTools)]
    public void SeparaNasCategoriasDoAppDaApple(Symbol symbol, SymbolCategory expected) =>
      Assert.Equal(expected, symbol.Category());

    [Fact]
    public void TodaCategoriaTemSimbolo()
    {
      foreach (var category in Enum.GetValues<SymbolCategory>())
        Assert.NotEmpty(Symbols.In(category));
      Assert.Equal(Symbols.Count, Enum.GetValues<SymbolCategory>().Sum(c => Symbols.In(c).Count()));
    }
  }
}
