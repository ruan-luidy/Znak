using System.Windows.Markup;
using System.Windows.Media;

namespace Znak
{
  //   <Path Data="{znak:Sf GearshapeFill}" Fill="White" Stretch="Uniform" Width="16" Height="16" />
  //   <Button hc:IconElement.Geometry="{znak:Sf trash.fill, Framed=True}" />
  // Com Framed o desenho vem no quadro de tamanho fixo e os símbolos saem todos no mesmo corpo; sem, cada um estica
  // até a borda (o minus fica largo, o person.3 fica pequeno).

  /// <summary>O símbolo como Geometry, pra Path.Data ou ícone por Geometry; Framed põe no quadro de tamanho fixo.</summary>
  [MarkupExtensionReturnType(typeof(Geometry))]
  public sealed class SfExtension : MarkupExtension
  {
    public SfExtension()
    {
    }

    public SfExtension(Symbol symbol)
    {
      Symbol = symbol;
    }

    [ConstructorArgument("symbol")]
    public Symbol Symbol { get; set; }

    public bool Framed { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider) =>
      Framed ? Symbol.FramedGeometry() : Symbol.Geometry();
  }

  //   <Image Source="{znak:SfImage HeartFill, Brush=Crimson}" Width="16" />

  /// <summary>O símbolo como imagem quadrada, pra Image.Source, ícone de janela ou de menu.</summary>
  [MarkupExtensionReturnType(typeof(ImageSource))]
  public sealed class SfImageExtension : MarkupExtension
  {
    public SfImageExtension()
    {
    }

    public SfImageExtension(Symbol symbol)
    {
      Symbol = symbol;
    }

    [ConstructorArgument("symbol")]
    public Symbol Symbol { get; set; }

    public Brush Brush { get; set; } = Brushes.Black;

    public override object ProvideValue(IServiceProvider serviceProvider) => Symbol.Image(Brush);
  }
}
