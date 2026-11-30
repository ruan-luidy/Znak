using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Uzor.Wpf.Services;
using Znak;

namespace Znak.Gallery.Browse
{
  public enum FillFilter
  {
    All,
    Outline,
    Filled,
  }

  public enum GlyphSize
  {
    Small,
    Medium,
    Large,
  }

  // A grade dos símbolos: o resultado da busca cortado em linhas do tamanho da largura (a lista virtualiza por linha)
  public sealed partial class BrowseViewModel : ObservableObject
  {
    private static readonly SymbolItem[] Items = Symbols.All.Select(s => new SymbolItem(s)).ToArray();

    private List<SymbolItem> _results = [];
    private int _columns = 6;
    private double _width;
    private double _cellWidth = 108;

    [ObservableProperty]
    private string _query = "";

    [ObservableProperty]
    private SymbolCategory? _category;

    [ObservableProperty]
    private FillFilter _fill;

    [ObservableProperty]
    private GlyphSize _size = GlyphSize.Medium;

    [ObservableProperty]
    private IReadOnlyList<SymbolRow> _rows = [];

    [ObservableProperty]
    private SymbolItem? _selected;

    public BrowseViewModel()
    {
      Refresh();
    }

    public string Title => Category is { } category ? Text.Category(category) : Text.AllSymbols;

    public Symbol TitleIcon => Category is { } category ? Catalog.IconOf(category) : Symbol.SquareGrid2x2Fill;

    public string CountText => Text.Count(_results.Count);

    public bool IsEmpty => _results.Count == 0;

    public double IconSize => Size switch
    {
      GlyphSize.Small => 24,
      GlyphSize.Large => 44,
      _ => 32,
    };

    // A menor largura da célula; a de verdade estica pra linha encher a grade sem sobra na direita
    public double MinCellWidth => Size switch
    {
      GlyphSize.Small => 92,
      GlyphSize.Large => 132,
      _ => 108,
    };

    public double CellWidth => _cellWidth;

    public double CellHeight => IconSize + 58;

    public IReadOnlyList<SymbolItem> Results => _results;

    public void Show(SymbolCategory? category)
    {
      Query = "";
      Category = category;
    }

    // A largura útil da grade mudou: quantos cabem por linha
    public void FitWidth(double width)
    {
      _width = width;
      if (width <= 0)
        return;
      var columns = Math.Max(1, (int)(width / MinCellWidth));
      _cellWidth = Math.Floor(width / columns);
      OnPropertyChanged(nameof(CellWidth));
      if (columns == _columns)
        return;
      _columns = columns;
      BuildRows();
    }

    // Setas do teclado: pro lado anda um, pra cima e pra baixo anda uma linha
    public int Move(int columns, int rows)
    {
      if (_results.Count == 0)
        return -1;
      var at = Selected is null ? 0 : _results.IndexOf(Selected);
      var next = Math.Clamp(at + columns + rows * _columns, 0, _results.Count - 1);
      Select(_results[next]);
      return next / _columns;
    }

    public int RowOf(SymbolItem item) => Math.Max(0, _results.IndexOf(item)) / _columns;

    [RelayCommand]
    private void Select(SymbolItem? item)
    {
      if (Selected is { } old)
        old.IsSelected = false;
      Selected = item;
      if (item is not null)
        item.IsSelected = true;
    }

    [RelayCommand]
    private void Copy(string? what)
    {
      if (Selected is not { } item)
        return;
      var symbol = item.Symbol;
      var (text, label) = what switch
      {
        "xaml" => ($"<znak:SymbolIcon Symbol=\"{symbol}\" />", "XAML"),
        "geometry" => ($"{{znak:Sf {symbol}, Framed=True}}", "Geometry"),
        "code" => ($"Symbol.{symbol}.Geometry()", "C#"),
        "svg" => (symbol.Svg(), "SVG"),
        "path" => (symbol.PathData(), "Path"),
        _ => (symbol.Name(), symbol.Name()),
      };
      try
      {
        Clipboard.SetText(text);
        ToastService.Success(Text.CopiedWhat(label), Text.Copied);
      }
      catch (System.Runtime.InteropServices.COMException)
      {
        // a área de transferência presa por outro programa: tenta de novo no próximo clique
      }
    }

    partial void OnQueryChanged(string value) => Refresh();

    partial void OnCategoryChanged(SymbolCategory? value)
    {
      OnPropertyChanged(nameof(Title));
      OnPropertyChanged(nameof(TitleIcon));
      Refresh();
    }

    partial void OnFillChanged(FillFilter value) => Refresh();

    partial void OnSizeChanged(GlyphSize value)
    {
      OnPropertyChanged(nameof(IconSize));
      OnPropertyChanged(nameof(CellHeight));
      _columns = 0;
      FitWidth(_width);
    }

    private void Refresh()
    {
      var found = Symbols.Search(Catalog.Translate(Query));
      if (Category is { } category)
        found = found.Where(s => s.Category() == category);
      _results = found
        .Select(s => Items[(int)s])
        .Where(i => Fill switch
        {
          FillFilter.Outline => !i.IsFilled,
          FillFilter.Filled => i.IsFilled,
          _ => true,
        })
        .ToList();

      OnPropertyChanged(nameof(CountText));
      OnPropertyChanged(nameof(IsEmpty));
      OnPropertyChanged(nameof(Results));
      BuildRows();
      if (Selected is null || !_results.Contains(Selected))
        Select(_results.FirstOrDefault());
    }

    private void BuildRows()
    {
      if (_columns <= 0)
        return;
      Rows = _results.Chunk(_columns).Select(c => new SymbolRow(c)).ToList();
    }
  }

  public sealed record SymbolRow(IReadOnlyList<SymbolItem> Items);

  public sealed partial class SymbolItem(Symbol symbol) : ObservableObject
  {
    [ObservableProperty]
    private bool _isSelected;

    public Symbol Symbol { get; } = symbol;

    public string Name { get; } = symbol.Name();

    // Espaço de largura zero depois de cada ponto: o nome comprido quebra a linha no ponto, não no meio da palavra
    public string WrappedName { get; } = symbol.Name().Replace(".", ".​", StringComparison.Ordinal);

    public bool IsFilled { get; } = symbol.Name().Split('.').Contains("fill");

    public string Category => Text.Category(Symbol.Category());

    public string EnumName => $"Symbol.{Symbol}";

    public string SizeText
    {
      get
      {
        var size = Symbol.Size();
        return Text.Drawing(size.Width, size.Height);
      }
    }

    // Os trechos como aparecem no painel: quebram no ponto (copiar monta o texto limpo)
    public string XamlSnippet => $"<znak:SymbolIcon Symbol=\"{Symbol}\" />";

    public string GeometrySnippet => $"{{znak:Sf {Symbol}, Framed=True}}";

    public string CodeSnippet => $"Symbol.{Symbol}.​Geometry()";
  }
}
