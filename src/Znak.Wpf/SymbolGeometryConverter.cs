using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Znak
{
  /// <summary>
  /// Binding de Symbol (ou do nome dele) pra Geometry, com o quadro fixo:
  /// <c>hc:IconElement.Geometry="{Binding Icon, Converter={StaticResource SymbolGeometry}}"</c>.
  /// ConverterParameter="Tight" devolve o desenho justo, sem o quadro.
  /// </summary>
  [ValueConversion(typeof(Symbol), typeof(System.Windows.Media.Geometry))]
  public sealed class SymbolGeometryConverter : IValueConverter
  {
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
      var symbol = value switch
      {
        Symbol s => s,
        string text when Symbols.TryParse(text, out var parsed) => parsed,
        _ => (Symbol?)null,
      };
      if (symbol is not { } found)
        return DependencyProperty.UnsetValue;
      return parameter is "Tight" ? found.Geometry() : found.FramedGeometry();
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
      throw new NotSupportedException();
  }
}
