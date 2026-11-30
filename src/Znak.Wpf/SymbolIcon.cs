using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace Znak
{
  /// <summary>
  /// Um SF Symbol que se comporta como texto: pega a cor (<see cref="Foreground"/>) e o corpo (<see cref="FontSize"/>)
  /// de quem está em volta, então dentro de um botão sai na cor e no tamanho do rótulo, como o Image(systemName:) da
  /// Apple. A largura varia com o símbolo e a altura é a da linha, pra alinhar com o texto do lado.
  /// Com <see cref="Size"/> ele ocupa um quadrado fixo e todos os símbolos saem no mesmo corpo (grade, barra de ferramentas).
  /// </summary>
  public class SymbolIcon : FrameworkElement
  {
    public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(
      nameof(Symbol),
      typeof(Symbol?),
      typeof(SymbolIcon),
      new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ForegroundProperty = TextElement.ForegroundProperty.AddOwner(
      typeof(SymbolIcon),
      new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty FontSizeProperty = TextElement.FontSizeProperty.AddOwner(
      typeof(SymbolIcon),
      new FrameworkPropertyMetadata(SystemFonts.MessageFontSize, FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
      nameof(Size),
      typeof(double),
      typeof(SymbolIcon),
      new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

    static SymbolIcon()
    {
      SnapsToDevicePixelsProperty.OverrideMetadata(typeof(SymbolIcon), new FrameworkPropertyMetadata(true));
    }

    public Symbol? Symbol
    {
      get => (Symbol?)GetValue(SymbolProperty);
      set => SetValue(SymbolProperty, value);
    }

    public Brush? Foreground
    {
      get => (Brush?)GetValue(ForegroundProperty);
      set => SetValue(ForegroundProperty, value);
    }

    public double FontSize
    {
      get => (double)GetValue(FontSizeProperty);
      set => SetValue(FontSizeProperty, value);
    }

    /// <summary>Lado do quadrado fixo; vazio (NaN), o símbolo segue o <see cref="FontSize"/>.</summary>
    public double Size
    {
      get => (double)GetValue(SizeProperty);
      set => SetValue(SizeProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
      if (Symbol is not { } symbol)
        return default;
      if (!double.IsNaN(Size))
        return new Size(Size, Size);

      var scale = FontSize / Symbols.PointSize;
      var size = symbol.Size();
      return new Size(size.Width * scale, Math.Max(Symbols.FrameSize, size.Height) * scale);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
      if (Symbol is not { } symbol || Foreground is not { } brush)
        return;

      var size = symbol.Size();
      var scale = double.IsNaN(Size) ? FontSize / Symbols.PointSize : Size / Symbols.FrameOf(symbol);
      var x = (RenderSize.Width - size.Width * scale) / 2;
      var y = (RenderSize.Height - size.Height * scale) / 2;
      drawingContext.PushTransform(new MatrixTransform(scale, 0, 0, scale, x, y));
      drawingContext.DrawGeometry(brush, null, symbol.Geometry());
      drawingContext.Pop();
    }
  }
}
