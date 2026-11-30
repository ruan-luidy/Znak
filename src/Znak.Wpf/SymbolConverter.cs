using System.ComponentModel;
using System.Globalization;

namespace Znak
{
  /// <summary>Deixa o XAML escrever o símbolo pelo nome da Apple (<c>gearshape.fill</c>) além do nome do enum.</summary>
  public sealed class SymbolConverter : EnumConverter
  {
    public SymbolConverter()
      : base(typeof(Symbol))
    {
    }

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
      value is string text
        ? Symbols.TryParse(text, out var symbol) ? symbol : throw new FormatException($"'{text}' is not an SF Symbol.")
        : base.ConvertFrom(context, culture, value);
  }
}
