<p align="center">
  <img src="src/Znak.Gallery/Assets/znak.png" width="96" alt="Znak">
</p>

<h1 align="center">Znak</h1>

<p align="center">
  Apple's SF Symbols for WPF: 4,491 symbols as frozen <code>Geometry</code>, an icon that sizes like text, and XAML markup extensions
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Znak.Wpf"><img src="https://img.shields.io/nuget/v/Znak.Wpf?label=nuget&color=3778bf" alt="NuGet"></a>
  <a href="https://github.com/ruan-luidy/Znak/releases/latest"><img src="https://img.shields.io/github/v/release/ruan-luidy/Znak?label=gallery&color=3778bf" alt="Latest release"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-3778bf" alt="Windows 10 and 11">
  <img src="https://img.shields.io/badge/.NET-8%20%7C%2010-512bd4" alt=".NET 8 and 10">
  <img src="https://img.shields.io/badge/dependencies-none-5cc41c" alt="No dependencies">
</p>

<p align="center">
  English · <a href="docs/README.pt-BR.md">Português</a>
</p>

![The gallery, Weather category](docs/images/browse.png)

Znak (*Знак*, "sign" in Russian) puts every SF Symbol in your WPF app: the Bold weight, drawn the way Apple draws it at
28 pt, packed into a single 655 KB file inside the DLL. Each symbol comes out as a frozen `Geometry`, ready for
`Path.Data`, for any icon property that takes a Geometry, or for `SymbolIcon`, a small control that takes its color and
size from the text around it. No font to install, no SVG renderer, nothing but WPF.

It comes with a gallery to find the symbol you want and copy the XAML for it.

> **SF Symbols belong to Apple.** Apple licenses them for apps on Apple platforms and doesn't allow them in app icons,
> logos or any other trademark-related use. Znak doesn't change that: make sure your use is covered before you ship
> anything with it.

## Why

The usual way to get SF Symbols into WPF is a `ResourceDictionary` with one `PathGeometry` per symbol (6 MB of XAML for
the whole set). It works, but every icon is a `Path` you size and color by hand:

|  | PathGeometry in a ResourceDictionary | Znak |
|---|---|---|
| Picking a symbol | `{StaticResource SF.HeartFill}`, a string key | `Symbol="HeartFill"` with IntelliSense, or `Symbol.HeartFill` in C# |
| Apple's names | lost in the key | both: `HeartFill` or `heart.fill` |
| Size in the app | about 6 MB of XAML | a 655 KB pack, decoded symbol by symbol on first use |
| Next to text | `Width`/`Height` on every `Path` | `SymbolIcon` follows the `FontSize` around it |
| Color | `Fill` on every `Path` | follows the `Foreground` around it, so a button's icon matches its label |
| In a grid | `Stretch="Uniform"` makes a minus as wide as a gear | `Size` or `Framed=True` keep every symbol at the same optical size |
| From code | `TryFindResource("SF.Heart" + ...)` | `Geometry()`, `Name()`, `Category()`, `Svg()`, `Symbols.Search(...)` |

## Install

From [NuGet](https://www.nuget.org/packages/Znak.Wpf):

```
dotnet add package Znak.Wpf
```

or, in the `.csproj`:

```xml
<PackageReference Include="Znak.Wpf" Version="0.1.1" />
```

The `.nupkg` is also attached to every [release](https://github.com/ruan-luidy/Znak/releases/latest). To build from the
source instead, as a submodule:

```
git submodule add https://github.com/ruan-luidy/Znak external/Znak
```

```xml
<ProjectReference Include="..\external\Znak\src\Znak.Wpf\Znak.Wpf.csproj" />
```

It needs .NET 8 or later on Windows (`net8.0-windows` and up) with WPF, and nothing else: no HandyControl, no icon pack.

## Quick start

1. `dotnet add package Znak.Wpf`, then add the namespace to your window or user control:

   ```xml
   xmlns:znak="https://github.com/ruan-luidy/Znak"
   ```

2. Use a symbol:

   ```xml
   <znak:SymbolIcon Symbol="HeartFill" />
   ```

3. Find the others in the [gallery](#the-gallery) (or in IntelliSense) and copy the XAML from it.

## Guide

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/images/guide-dark.png">
  <img src="docs/images/guide-light.png" alt="SymbolIcon next to text and inside buttons, with Size, and as a Geometry with and without Framed">
</picture>

### Names

Every symbol is a member of the `Symbol` enum, named after Apple's name with each part capitalized; a name that starts
with a digit gets `Number` in front. XAML takes either one.

| Apple | `Symbol` |
|---|---|
| `heart.fill` | `HeartFill` |
| `square.and.arrow.up` | `SquareAndArrowUp` |
| `0.circle` | `Number0Circle` |

In C#, `Symbols.TryParse("heart.fill", out var heart)` and `Symbols.Parse(...)` take either name too, and
`Symbol.HeartFill.Name()` gives Apple's back.

### SymbolIcon, sized like text

```xml
<StackPanel Orientation="Horizontal" TextElement.FontSize="16">
  <znak:SymbolIcon Symbol="GearshapeFill" Margin="0,0,6,0" />
  <TextBlock Text="Settings" />
</StackPanel>
```

`SymbolIcon` behaves like a piece of text. `Foreground` and `FontSize` are inherited, so it picks up the color and size
of whatever it sits in, and draws the symbol at that size the way SF Symbols are meant to be used: at `FontSize="13"` a
symbol is as big as 13 pt text. Its width depends on the symbol (a minus is wider than a chevron), its height is a
line's, and the symbol is centered in it, so it lines up with the text next to it.

| Property | |
|---|---|
| `Symbol` | the symbol; empty draws nothing |
| `Foreground` | inherited, like `TextBlock.Foreground` |
| `FontSize` | inherited; the size the symbol is drawn at |
| `Size` | optional: a fixed square, see below |

### A fixed square: Size

```xml
<znak:SymbolIcon Symbol="Minus" Size="24" />
```

With `Size`, the icon takes a `Size` × `Size` square and every symbol is drawn at the same scale inside it, so a grid
or a toolbar looks even: the minus stays a short line, the gear stays the size of the plus. Symbols wider than the
square (`person.3`, the side views of cars) shrink to fit.

### Inside buttons

Because the color and size are inherited, a `SymbolIcon` in a button needs nothing else:

```xml
<Button>
  <StackPanel Orientation="Horizontal">
    <znak:SymbolIcon Symbol="SquareAndArrowUp" Margin="0,0,6,0" />
    <TextBlock Text="Share" />
  </StackPanel>
</Button>
```

Disabled, hovered, pressed: whatever the button's style does to its `Foreground`, the icon follows.

### As a Geometry: {znak:Sf}

```xml
<Path Data="{znak:Sf TrashFill}" Fill="White" Stretch="Uniform" Width="16" Height="16" />
<Button hc:IconElement.Geometry="{znak:Sf Bell, Framed=True}" />
```

`{znak:Sf}` returns the symbol's `Geometry`, tight around the drawing, for anything that takes one: `Path.Data`,
HandyControl's `IconElement.Geometry`, a `GeometryDrawing`, your own templates.

With `Stretch="Uniform"` a tight geometry fills the box, so a minus comes out as wide as the box and a tall symbol as
tall. `Framed=True` returns the symbol centered in a square a little larger than the point size: stretched into the
same box, every symbol ends up at the same size, like `SymbolIcon` with `Size`. Use it for icon slots that stretch.

### As an image: {znak:SfImage}

```xml
<Image Source="{znak:SfImage StarFill, Brush=Gold}" Width="16" />
<MenuItem Header="Favorite">
  <MenuItem.Icon>
    <Image Source="{znak:SfImage StarFill, Brush=Gold}" />
  </MenuItem.Icon>
</MenuItem>
```

A square `DrawingImage` (the same frame as `Framed`), for anything that wants an `ImageSource`. From code:
`Symbol.StarFill.Image(Brushes.Gold)`.

### Bindings

`SymbolIcon.Symbol` binds like any other property. A view model can expose a `Symbol`, or a string with Apple's name:

```csharp
public Symbol Icon => IsPlaying ? Symbol.PauseFill : Symbol.PlayFill;
```

```xml
<znak:SymbolIcon Symbol="{Binding Icon}" />
```

For properties that take a `Geometry`, `SymbolGeometryConverter` turns a `Symbol` (or its name) into the framed
geometry, or the tight one with `ConverterParameter=Tight`:

```xml
<Window.Resources>
  <znak:SymbolGeometryConverter x:Key="SymbolGeometry" />
</Window.Resources>

<Button hc:IconElement.Geometry="{Binding Icon, Converter={StaticResource SymbolGeometry}}" />
```

### In code

```csharp
using Znak;

Geometry heart = Symbol.HeartFill.Geometry();           // frozen and cached: the same instance every time
Geometry minus = Symbol.Minus.FramedGeometry();         // in the square frame
string name = Symbol.HeartFill.Name();                  // "heart.fill"
SymbolCategory category = Symbol.HeartFill.Category();  // SymbolCategory.Health
Size size = Symbol.HeartFill.Size();                    // the drawing at 28 pt: 28.5 × 26.4
string svg = Symbol.Bolt.Svg();                         // a one-line SVG, fill="currentColor" by default
string d = Symbol.Bolt.PathData();                      // just the d attribute
ImageSource star = Symbol.StarFill.Image(Brushes.Gold);
```

| `Symbols` | |
|---|---|
| `All`, `Count` | every symbol, in Apple's order |
| `In(category)` | the symbols of one category |
| `Search(query)` | symbols with every word of the query in the name, best match first: `"arrow up circle"` |
| `TryParse`, `Parse` | Apple's name or the enum's |
| `PointSize` | 28, the size the drawings were taken at |
| `FrameSize` | the side of the square frame (34 at 28 pt) |

The geometries are frozen, so they can be used from any thread.

### Categories and search

Every symbol has one of the categories from Apple's SF Symbols app: Communication, Weather, Maps, Objects & Tools,
Devices, Cameras & Photos, Gaming, Connectivity, Transportation, Automotive, Accessibility, Privacy & Security, Human,
Home, Fitness, Nature, Editing, Text Formatting, Media, Keyboard, Commerce, Time, Health, Shapes, Arrows, Indices and
Math. That's enough to build an icon picker for your own users:

```csharp
var results = Symbols.Search(query).Where(s => s.Category() == SymbolCategory.Weather).Take(200).ToList();
```

```xml
<ItemsControl ItemsSource="{Binding Results}">
  <ItemsControl.ItemsPanel>
    <ItemsPanelTemplate><WrapPanel /></ItemsPanelTemplate>
  </ItemsControl.ItemsPanel>
  <ItemsControl.ItemTemplate>
    <DataTemplate>
      <znak:SymbolIcon Symbol="{Binding}" Size="24" Margin="6" ToolTip="{Binding}" />
    </DataTemplate>
  </ItemsControl.ItemTemplate>
</ItemsControl>
```

## The gallery

`Znak.Gallery.exe`, in the [latest release](https://github.com/ruan-luidy/Znak/releases/latest) (one file, nothing to
install, Windows 10/11 x64), is a symbol browser in the look of [Uzor](https://github.com/ruan-luidy/Uzor), light and
dark:

- every symbol by category, with the count of each;
- search by words, in any order (`arrow up circle`); a few Portuguese words work too;
- outline or filled only, and three grid sizes;
- the selected symbol at every size, inline with text, and the XAML, Geometry, C#, SVG and path ready to copy.

![Overview](docs/images/overview.png)

![Searching](docs/images/search.png)

![Light theme, large grid](docs/images/light.png)

| Key | |
|---|---|
| ← → | previous and next symbol |
| ↑ ↓ | one row up or down (also from the search box) |
| Ctrl+C | copy the selected symbol's name |

## Performance

Measured on a desktop PC:

- the DLL is 840 KB, the pack inside it 655 KB;
- the first call reads the pack's index in about 16 ms (about 2 MB once unpacked);
- each symbol's `Geometry` is built the first time it's asked for, in about 18 µs, then frozen and kept: all 4,491
  take about 80 ms;
- a geometry is a `StreamGeometry`, the lightest kind WPF has.

## How the pack works

`tools/pack/symbolSet.json` holds the symbols as SVG paths, 6.7 MB of them. `tools/pack/pack.cs` turns it into
`src/Znak.Wpf/Data/symbols.znak`: every path command becomes a byte, every coordinate a whole number of ten-thousandths
stored as the difference from the previous one in a zigzag varint, and Brotli goes on top. 655 KB in all, with nothing
lost: the tests rebuild all 4,491 symbols and compare each one with WPF's own parse of the original path.

The same tool writes `Symbol.g.cs` (the enums, in the pack's order) and sorts the symbols into categories by the first
word of their name. To regenerate both:

```
dotnet run tools/pack/pack.cs -- tools/pack/symbolSet.json src/Znak.Wpf
```

## FAQ

**Other weights? Multicolor, hierarchical?** Not yet: the set has the Bold weight only, and one color per symbol (the
`Foreground`). `pack.cs` reads the `bold` entry of each symbol; an export with other weights could be packed the same
way.

**What happens with a typo in XAML?** The same as with any wrong enum value: the view fails to load with
`'heart.fil' is not an SF Symbol.`. In C# the enum is checked when you build.

**Does it need HandyControl or Uzor?** No. Only the gallery uses them; the library is WPF alone.

**.NET Framework?** No, .NET 8 or later.

**Can I use a symbol in my app's icon or logo?** No. Apple's license doesn't allow SF Symbols in icons, logos or other
trademark-related use. The gallery's own icon is from [Phosphor](https://phosphoricons.com) for that reason.

**Something's wrong.** Open an [issue](https://github.com/ruan-luidy/Znak/issues) with the symbol's name and a
screenshot.

## Build

```
git clone --recursive https://github.com/ruan-luidy/Znak
dotnet build Znak.slnx
dotnet test tests/Znak.Wpf.Tests
dotnet run --project src/Znak.Gallery
```

`src/Znak.Wpf` is the library, `src/Znak.Gallery` the gallery, `tests/Znak.Wpf.Tests` the tests and `tools/` the pack
generator and the icon generator. Uzor comes as a submodule in `external/Uzor`, hence `--recursive`.

`Znak.Gallery.exe --snapshots <folder> [--lang en|pt]` renders every screen of the gallery to PNG, dark and light, off
screen and without taking focus; `--readme <folder>` renders the pictures in this README. A `vX.Y.Z` tag builds the
release: the package and the gallery's single exe.

## Credits

SF Symbols by Apple. The gallery is built on [Uzor](https://github.com/ruan-luidy/Uzor) and
[HandyControl](https://github.com/HandyOrg/HandyControl); its icon is from [Phosphor](https://phosphoricons.com).

## License

The code (the library, the gallery and the tools) is [MIT](LICENSE). The SF Symbols themselves, in
`tools/pack/symbolSet.json` and in the pack built from it, are Apple's and are not covered by that license.
