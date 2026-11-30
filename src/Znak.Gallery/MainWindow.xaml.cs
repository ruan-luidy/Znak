using System.Windows;
using System.Windows.Controls;
using HandyControl.Data;
using HandyControl.Tools;
using Uzor.Wpf.Animation;
using Uzor.Wpf.Services;
using Znak.Gallery.Browse;
using Znak.Gallery.Pages;

namespace Znak.Gallery
{
  public partial class MainWindow : HandyControl.Controls.Window
  {
    private readonly Dictionary<SymbolCategory, RadioButton> _categoryItems = [];
    private readonly RadioButton _overviewItem;
    private readonly RadioButton _allItem;

    public MainWindow(bool snapshots = false)
    {
      InitializeComponent();
      ApplyBackdrop(snapshots);
      EventHandler sync = (_, _) => SyncBackdrop();
      ThemeService.Changed += sync;
      Closed += (_, _) => ThemeService.Changed -= sync;

      Browse = new BrowseViewModel();
      BrowsePage = new BrowsePage { DataContext = Browse };
      HomePage = new HomePage();
      HomePage.Open += (_, category) => ShowCategory(category);

      _overviewItem = AddItem(Text.Overview, Symbol.Sparkles, 0, () => ShowOverview());
      _allItem = AddItem(Text.AllSymbols, Symbol.SquareGrid2x2Fill, Symbols.Count, () => ShowCategory(null));
      Nav.Children.Add(new TextBlock { Text = Text.CategoriesSection, Style = (Style)FindResource("SettingSection"), Margin = new Thickness(12, 16, 0, 6) });
      foreach (var category in Enum.GetValues<SymbolCategory>().OrderBy(Text.Category, StringComparer.CurrentCulture))
        _categoryItems[category] = AddItem(Text.Category(category), Catalog.IconOf(category), Symbols.In(category).Count(), () => ShowCategory(category));

      Host.Shown += (_, e) => Motion.SlideIn(e.View, 24);
      ShowOverview();
    }

    public BrowseViewModel Browse { get; }

    public BrowsePage BrowsePage { get; }

    public HomePage HomePage { get; }

    public void ShowOverview()
    {
      _overviewItem.IsChecked = true;
      Host.Page = HomePage;
    }

    public void ShowCategory(SymbolCategory? category)
    {
      (category is { } c ? _categoryItems[c] : _allItem).IsChecked = true;
      Browse.Show(category);
      Host.Page = BrowsePage;
      BrowsePage.ScrollToTop();
    }

    // Ícone no quadro fixo (todos no mesmo corpo) e a contagem apagada à direita, sem pílula
    private RadioButton AddItem(string title, Symbol icon, int count, Action open)
    {
      var label = new DockPanel();
      if (count > 0)
      {
        var number = new TextBlock
        {
          Text = count.ToString("N0", Text.Culture),
          FontSize = 11,
          Margin = new Thickness(8, 0, 0, 0),
          VerticalAlignment = VerticalAlignment.Center,
        };
        number.SetResourceReference(TextBlock.ForegroundProperty, "ThirdlyTextBrush");
        DockPanel.SetDock(number, Dock.Right);
        label.Children.Add(number);
      }
      label.Children.Add(new TextBlock { Text = title, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center });

      var item = new RadioButton
      {
        Content = label,
        GroupName = "Nav",
        Tag = icon.FramedGeometry(),
        Style = (Style)FindResource("SideNavItem"),
      };
      item.Click += (_, _) => open();
      Nav.Children.Add(item);
      return item;
    }

    // Mica no Windows 11; sem ele (e nas fotos, que não pegam o Mica), o cinza sólido do tema
    private void ApplyBackdrop(bool snapshots)
    {
      if (!snapshots && BackdropType.Mica.IsSupported())
      {
        SystemBackdropType = BackdropType.Mica;
        return;
      }

      SetResourceReference(BackgroundProperty, "Window.FallbackBrush");
    }

    // O Mica pinta no tema do DWM, não no do app: sem avisar, o fundo fica escuro debaixo das camadas do tema claro
    private void SyncBackdrop()
    {
      if (SystemBackdropType != BackdropType.Mica)
        return;
      if (ThemeService.IsDark)
        MicaHelper.ApplyDarkMode(this);
      else
        MicaHelper.RemoveDarkMode(this);
    }

    private void Theme_Click(object sender, RoutedEventArgs e) => ThemeService.Switch(!ThemeService.IsDark);
  }
}
