using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Znak.Gallery.Browse;

namespace Znak.Gallery.Pages
{
  public partial class BrowsePage : UserControl
  {
    // A barra de rolagem fina do HandyControl flutua por cima: deixa a folga dela
    private const double ScrollGutter = 14;

    public BrowsePage()
    {
      InitializeComponent();
    }

    private BrowseViewModel? Model => DataContext as BrowseViewModel;

    public void ScrollToTop()
    {
      if (FindScroll(Grid) is { } scroll)
        scroll.ScrollToTop();
    }

    public void ShowSelected()
    {
      if (Model is { Selected: { } item } model && model.Rows.Count > 0)
        Grid.ScrollIntoView(model.Rows[Math.Min(model.RowOf(item), model.Rows.Count - 1)]);
    }

    private void Grid_SizeChanged(object sender, SizeChangedEventArgs e) => Model?.FitWidth(Grid.ActualWidth - ScrollGutter);

    // Setas andam na grade (na busca só pra cima e pra baixo, o lado é do cursor); Ctrl+C copia o nome
    private void Page_PreviewKeyDown(object sender, KeyEventArgs e)
    {
      if (Model is not { } model)
        return;

      var typing = Keyboard.FocusedElement is TextBox;
      var (columns, rows) = e.Key switch
      {
        Key.Left when !typing => (-1, 0),
        Key.Right when !typing => (1, 0),
        Key.Up => (0, -1),
        Key.Down => (0, 1),
        _ => (0, 0),
      };
      if (columns != 0 || rows != 0)
      {
        var row = model.Move(columns, rows);
        if (row >= 0 && row < model.Rows.Count)
          Grid.ScrollIntoView(model.Rows[row]);
        e.Handled = true;
        return;
      }

      if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control && !typing)
      {
        model.CopyCommand.Execute("name");
        e.Handled = true;
      }
    }

    private static ScrollViewer? FindScroll(DependencyObject root)
    {
      for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
      {
        var child = VisualTreeHelper.GetChild(root, i);
        if ((child as ScrollViewer ?? FindScroll(child)) is { } found)
          return found;
      }

      return null;
    }
  }
}
