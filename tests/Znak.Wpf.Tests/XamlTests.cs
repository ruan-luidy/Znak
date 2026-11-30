using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Znak.Tests
{
  public class XamlTests
  {
    private const string Namespaces =
      "xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:znak=\"https://github.com/ruan-luidy/Znak\"";

    [Fact]
    public void OXamlEntendeOsDoisNomesNasExtensoesENoControle() => Sta(() =>
    {
      var panel = (StackPanel)XamlReader.Parse($$"""
        <StackPanel {{Namespaces}}>
          <Path Data="{znak:Sf gearshape.fill}" />
          <Path Data="{znak:Sf Minus, Framed=True}" />
          <znak:SymbolIcon Symbol="heart.fill" />
          <znak:SymbolIcon Symbol="TrashFill" Size="16" />
          <Image Source="{znak:SfImage StarFill, Brush=Gold}" />
        </StackPanel>
        """);

      Assert.Same(Symbol.GearshapeFill.Geometry(), ((Path)panel.Children[0]).Data);
      Assert.Same(Symbol.Minus.FramedGeometry(), ((Path)panel.Children[1]).Data);
      Assert.Equal(Symbol.HeartFill, ((SymbolIcon)panel.Children[2]).Symbol);
      Assert.Equal(Symbol.TrashFill, ((SymbolIcon)panel.Children[3]).Symbol);
      Assert.IsType<DrawingImage>(((Image)panel.Children[4]).Source);
    });

    [Fact]
    public void OIconeNoCorpoDoTextoMedeOSimboloEscalado() => Sta(() =>
    {
      var icon = new SymbolIcon { Symbol = Symbol.GearshapeFill, FontSize = 28 };
      icon.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
      Assert.Equal(Symbol.GearshapeFill.Size().Width, icon.DesiredSize.Width, 2);
      Assert.Equal(Symbols.FrameSize, icon.DesiredSize.Height, 2);

      icon.FontSize = 14;
      icon.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
      Assert.Equal(Symbol.GearshapeFill.Size().Width / 2, icon.DesiredSize.Width, 2);
    });

    [Fact]
    public void OIconeHerdaOCorpoEACorDeQuemEstaEmVolta() => Sta(() =>
    {
      var icon = new SymbolIcon { Symbol = Symbol.Plus };
      var button = new Button { Content = icon, FontSize = 20, Foreground = Brushes.Tomato };
      button.Measure(new Size(200, 200));
      Assert.Equal(20, icon.FontSize);
      Assert.Same(Brushes.Tomato, icon.Foreground);
    });

    [Fact]
    public void ComSizeOcupaOQuadradoESemSimboloNaoOcupaNada() => Sta(() =>
    {
      var icon = new SymbolIcon { Symbol = Symbol.Person3Fill, Size = 16 };
      icon.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
      Assert.Equal(new Size(16, 16), icon.DesiredSize);

      var empty = new SymbolIcon();
      empty.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
      Assert.Equal(default, empty.DesiredSize);
    });

    [Fact]
    public void OConversorDoBindingDevolveOQuadroOuOJusto()
    {
      var converter = new SymbolGeometryConverter();
      Assert.Same(Symbol.Bell.FramedGeometry(), converter.Convert(Symbol.Bell, typeof(Geometry), null, null!));
      Assert.Same(Symbol.Bell.Geometry(), converter.Convert("bell", typeof(Geometry), "Tight", null!));
      Assert.Same(DependencyProperty.UnsetValue, converter.Convert("nada.disso", typeof(Geometry), null, null!));
    }

    // Controle do WPF só nasce em thread STA
    private static void Sta(Action test)
    {
      ExceptionDispatchInfo? failure = null;
      var thread = new Thread(() =>
      {
        try
        {
          test();
        }
        catch (Exception e)
        {
          failure = ExceptionDispatchInfo.Capture(e);
        }
      });
      thread.SetApartmentState(ApartmentState.STA);
      thread.Start();
      thread.Join();
      failure?.Throw();
    }
  }
}
