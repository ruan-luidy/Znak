<p align="center">
  <img src="src/Znak.Gallery/Assets/znak.png" width="96" alt="Znak">
</p>

<h1 align="center">Znak</h1>

<p align="center">
  Apple's SF Symbols for WPF: 4,491 symbols as frozen <code>Geometry</code>, an icon that sizes like text, and XAML markup extensions
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-3778bf" alt="Windows 10 and 11">
  <img src="https://img.shields.io/badge/.NET-8%20%7C%2010-512bd4" alt=".NET 8 and 10">
  <img src="https://img.shields.io/badge/WPF-no%20dependencies-5cc41c" alt="WPF, no dependencies">
</p>

<p align="center">
  English · <a href="docs/README.pt-BR.md">Português</a>
</p>

![The gallery, Weather category](docs/images/browse.png)

Znak (*Знак*, "sign" in Russian) packs every SF Symbol, in the Bold weight as Apple draws it at 28 pt, into a single
655 KB file inside the DLL and hands each one out as a frozen `Geometry`: ready for `Path.Data`, for any icon property
that takes a Geometry, or for its own `SymbolIcon` control. No font to install, no SVG renderer, nothing but WPF.

> **About the license.** SF Symbols belong to Apple. Apple licenses them for apps on Apple platforms and doesn't allow
> them in app icons, logos or any other trademark-related use. Znak doesn't change that: make sure your use is covered
> before you ship anything with it.

## Using it

```xml
xmlns:znak="https://github.com/ruan-luidy/Znak"
```

### SymbolIcon

```xml
<znak:SymbolIcon Symbol="HeartFill" />
<znak:SymbolIcon Symbol="gearshape.fill" Size="16" />
```

`SymbolIcon` takes the `Foreground` and `FontSize` around it, like a `TextBlock`: inside a button it comes out in the
label's color and size, and next to text it lines up with it (the width depends on the symbol, the height is a line's).
With `Size` it sits in a fixed square instead, and every symbol comes out at the same optical size, which is what a
grid or a toolbar wants.

Symbols go by their enum name (`GearshapeFill`, IntelliSense lists all 4,491) or by Apple's name (`gearshape.fill`).

### As a Geometry

```xml
<Path Data="{znak:Sf TrashFill}" Fill="White" Stretch="Uniform" Width="16" Height="16" />
<Button hc:IconElement.Geometry="{znak:Sf Bell, Framed=True}" />
<Image Source="{znak:SfImage StarFill, Brush=Gold}" Width="16" />
```

`{znak:Sf}` returns the symbol's `Geometry`, tight around the drawing. With `Framed=True` it comes centered in a square
frame a little larger than the point size, so `Stretch="Uniform"` keeps every symbol at the same size instead of
stretching each one to the edges (a `minus` would come out wide, `person.3` small). `{znak:SfImage}` gives a square
`ImageSource` for `Image`, window icons and menus. For bindings there's `SymbolGeometryConverter`.

### In code

```csharp
Geometry heart = Symbol.HeartFill.Geometry();        // frozen and cached: the same instance every time
Geometry minus = Symbol.Minus.FramedGeometry();
string name = Symbol.HeartFill.Name();               // "heart.fill"
SymbolCategory category = Symbol.HeartFill.Category(); // Health
string svg = Symbol.Bolt.Svg();                      // or .PathData() for the d attribute
ImageSource star = Symbol.StarFill.Image(Brushes.Gold);

Symbols.TryParse("gearshape.fill", out var gear);
foreach (var symbol in Symbols.Search("arrow up circle")) { }
foreach (var symbol in Symbols.In(SymbolCategory.Weather)) { }
```

Categories are the ones from Apple's SF Symbols app (Communication, Weather, Arrows, Shapes...), one per symbol.

## The gallery

`Znak.Gallery` is a symbol browser in the [Uzor](https://github.com/ruan-luidy/Uzor) look, light and dark: every symbol
by category, search (it also understands a few Portuguese words), outline or filled, three grid sizes and arrow keys to
move. The selected symbol shows at every size, inline with text, and with the XAML, Geometry, C#, SVG and path ready to
copy.

![Overview](docs/images/overview.png)

![Light theme, large grid](docs/images/light.png)

```
dotnet run --project src/Znak.Gallery
```

To review it without opening anything on screen, `Znak.Gallery.exe --snapshots <folder> [--lang en|pt]` renders every
scene to PNG, dark and light, off screen and without taking focus.

## How the pack works

`data/symbolSet.json` holds the symbols as SVG paths (6.7 MB). `tools/pack.cs` turns it into `symbols.znak`: each path
command as a byte, coordinates in ten-thousandths as zigzag varint deltas, Brotli on top, 655 KB in all. The DLL reads
the index in about 16 ms and decodes a symbol's `Geometry` the first time it's asked for (all 4,491 take about 80 ms),
then freezes and keeps it. The tests check every decoded symbol against `Geometry.Parse` of the original path.

```
dotnet run tools/pack.cs -- data/symbolSet.json src/Znak.Wpf
```

regenerates the pack and the `Symbol` enum in the same order.

## Building

```
git clone --recursive https://github.com/ruan-luidy/Znak
dotnet build Znak.slnx
dotnet test tests/Znak.Wpf.Tests
```

The library (`src/Znak.Wpf`) targets `net8.0-windows` and `net10.0-windows` and depends on nothing. The gallery uses
Uzor, which comes as a submodule in `external/Uzor`, and HandyControls.
