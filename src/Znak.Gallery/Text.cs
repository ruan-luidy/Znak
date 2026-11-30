using System.Globalization;
using Znak;

namespace Znak.Gallery
{
  // Os textos da vitrine: português no Windows em português, inglês no resto (ou --lang pt/en). Decide antes da janela abrir.
  public static class Text
  {
    public static bool English { get; set; } = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "pt";

    public static CultureInfo Culture => English ? CultureInfo.GetCultureInfo("en-US") : CultureInfo.GetCultureInfo("pt-BR");

    public static string Tagline => Pick($"{Symbols.Count:N0} SF Symbols pra WPF", $"{Symbols.Count:N0} SF Symbols for WPF");

    public static string Overview => Pick("Início", "Overview");

    public static string AllSymbols => Pick("Todos os símbolos", "All symbols");

    public static string CategoriesSection => Pick("CATEGORIAS", "CATEGORIES");

    public static string ThemeTip => Pick("Trocar entre claro e escuro", "Switch between light and dark");

    public static string SearchPlaceholder => Pick("Buscar, ex: seta pra cima, gear", "Search, e.g. arrow up, gear");

    public static string FilterAll => Pick("Contorno e preenchido", "Outline and filled");

    public static string FilterOutline => Pick("Contorno", "Outline");

    public static string FilterFill => Pick("Preenchido", "Filled");

    public static string SizeSmall => Pick("Pequeno", "Small");

    public static string SizeMedium => Pick("Médio", "Medium");

    public static string SizeLarge => Pick("Grande", "Large");

    public static string EmptyTitle => Pick("Nenhum símbolo com esse nome", "No symbol matches");

    public static string EmptyText => Pick("Os nomes são em inglês, como no app da Apple: arrow, person, cloud.", "Try another word: arrow, person, cloud.");

    public static string CopyName => Pick("Copiar o nome", "Copy the name");

    public static string Sizes => Pick("TAMANHOS", "SIZES");

    public static string InText => Pick("NO TEXTO", "IN TEXT");

    public static string InTextSample => Pick("Configurações", "Settings");

    public static string Usage => Pick("USO", "USAGE");

    public static string Copy => Pick("Copiar", "Copy");

    public static string CopySvg => Pick("Copiar SVG", "Copy SVG");

    public static string CopyPath => Pick("Copiar o path", "Copy the path");

    public static string Copied => Pick("Copiado", "Copied");

    public static string HeroText => Pick(
      $"Os {Symbols.Count:N0} SF Symbols da Apple como Geometry congelada pra WPF: um ícone que mede como texto, extensões de XAML e um pacote só, embutido na DLL, sem depender de nada.",
      $"Apple's {Symbols.Count:N0} SF Symbols as frozen Geometry for WPF: an icon that sizes like text, XAML markup extensions and a single pack embedded in the DLL, with no dependencies.");

    public static string Browse => Pick("Explorar os símbolos", "Browse symbols");

    public static string CopyXmlns => Pick("Copiar o xmlns", "Copy the xmlns");

    public static string StatSymbols => Pick("Símbolos", "Symbols");

    public static string StatSymbolsCaption => Pick("os nomes da Apple", "Apple's names");

    public static string StatCategories => Pick("Categorias", "Categories");

    public static string StatCategoriesCaption => Pick("as do app SF Symbols", "the SF Symbols app's");

    public static string StatWeight => Pick("Peso", "Weight");

    public static string StatWeightCaption => Pick("corpo 28, como na Apple", "size 28, as Apple draws it");

    public static string StatPack => Pick("Pacote", "Pack");

    public static string StatPackCaption => Pick("Brotli, dentro da DLL", "Brotli, inside the DLL");

    public static string HowToUse => Pick("COMO USAR", "HOW TO USE");

    public static string UseXaml => Pick("No XAML, no corpo do texto", "In XAML, sized like text");

    public static string UseGeometry => Pick("Onde já se usa Geometry", "Wherever a Geometry goes");

    public static string UseCode => Pick("No código", "In code");

    public static string License => Pick(
      "Os SF Symbols são da Apple, e a licença deles cobre apps nas plataformas da Apple.",
      "SF Symbols belong to Apple, and their license covers apps on Apple platforms.");

    public static string GuideText => Pick("No corpo do texto: a cor e o tamanho vêm de quem está em volta", "Sized like text: color and size come from around it");

    public static string GuideSize => Pick("Com Size: todos no mesmo quadrado, no mesmo corpo", "With Size: every symbol in the same square, at the same optical size");

    public static string GuideTight => Pick("Stretch=\"Uniform\": cada um enche a caixa", "Stretch=\"Uniform\": each one fills the box");

    public static string GuideFramed => Pick("Framed=True: todos no mesmo tamanho", "Framed=True: all at the same size");

    public static string GuideSamples(int i) => i switch
    {
      0 => Pick("Configurações", "Settings"),
      1 => Pick("Enviar", "Send"),
      2 => Pick("Favoritos", "Favorites"),
      3 => Pick("Compartilhar", "Share"),
      _ => Pick("Apagar", "Delete"),
    };

    public static string Count(int count) => Pick($"{count:N0} símbolos", $"{count:N0} symbols");

    public static string Drawing(double width, double height) => Pick(
      $"Desenho de {width:0.#} × {height:0.#} no corpo 28",
      $"{width:0.#} × {height:0.#} drawing at size 28");

    public static string CopiedWhat(string what) => Pick($"{what} na área de transferência.", $"{what} on the clipboard.");

    public static string Category(SymbolCategory category) => category switch
    {
      SymbolCategory.Communication => Pick("Comunicação", "Communication"),
      SymbolCategory.Weather => Pick("Clima", "Weather"),
      SymbolCategory.Maps => Pick("Mapas", "Maps"),
      SymbolCategory.ObjectsAndTools => Pick("Objetos e ferramentas", "Objects & Tools"),
      SymbolCategory.Devices => Pick("Dispositivos", "Devices"),
      SymbolCategory.CamerasAndPhotos => Pick("Câmeras e fotos", "Cameras & Photos"),
      SymbolCategory.Gaming => Pick("Jogos", "Gaming"),
      SymbolCategory.Connectivity => Pick("Conectividade", "Connectivity"),
      SymbolCategory.Transportation => Pick("Transporte", "Transportation"),
      SymbolCategory.Automotive => Pick("Automotivo", "Automotive"),
      SymbolCategory.Accessibility => Pick("Acessibilidade", "Accessibility"),
      SymbolCategory.PrivacyAndSecurity => Pick("Privacidade e segurança", "Privacy & Security"),
      SymbolCategory.Human => Pick("Pessoas", "Human"),
      SymbolCategory.Home => Pick("Casa", "Home"),
      SymbolCategory.Fitness => Pick("Exercícios", "Fitness"),
      SymbolCategory.Nature => Pick("Natureza", "Nature"),
      SymbolCategory.Editing => Pick("Edição", "Editing"),
      SymbolCategory.TextFormatting => Pick("Formatação de texto", "Text Formatting"),
      SymbolCategory.Media => Pick("Mídia", "Media"),
      SymbolCategory.Keyboard => Pick("Teclado", "Keyboard"),
      SymbolCategory.Commerce => Pick("Comércio", "Commerce"),
      SymbolCategory.Time => Pick("Tempo", "Time"),
      SymbolCategory.Health => Pick("Saúde", "Health"),
      SymbolCategory.Shapes => Pick("Formas", "Shapes"),
      SymbolCategory.Arrows => Pick("Setas", "Arrows"),
      SymbolCategory.Indices => Pick("Índices", "Indices"),
      SymbolCategory.Math => Pick("Matemática", "Math"),
      _ => category.ToString(),
    };

    private static string Pick(string pt, string en) => English ? en : pt;
  }
}
