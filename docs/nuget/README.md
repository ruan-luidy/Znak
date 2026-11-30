# Znak

Apple's SF Symbols for WPF: 4,491 symbols as frozen `Geometry`, an icon that sizes like text, and XAML markup
extensions. The Bold weight, as Apple draws it at 28 pt, in a 655 KB pack inside the DLL. No dependencies besides WPF.

![The Znak gallery](https://raw.githubusercontent.com/ruan-luidy/Znak/main/docs/images/browse.png)

> **SF Symbols belong to Apple.** Apple licenses them for apps on Apple platforms and doesn't allow them in app icons,
> logos or any other trademark-related use. Make sure your use is covered before you ship anything with them.

## Usage

```
dotnet add package Znak.Wpf
```

```xml
xmlns:znak="https://github.com/ruan-luidy/Znak"

<!-- takes the color and size of the text around it -->
<znak:SymbolIcon Symbol="HeartFill" />
<znak:SymbolIcon Symbol="gearshape.fill" Size="16" />

<!-- as a Geometry; Framed keeps every symbol at the same size when stretched -->
<Path Data="{znak:Sf TrashFill}" Fill="White" Stretch="Uniform" Width="16" Height="16" />
<Button hc:IconElement.Geometry="{znak:Sf Bell, Framed=True}" />

<!-- as an ImageSource -->
<Image Source="{znak:SfImage StarFill, Brush=Gold}" Width="16" />
```

```csharp
using Znak;

Geometry heart = Symbol.HeartFill.Geometry();   // frozen and cached
string name = Symbol.HeartFill.Name();          // "heart.fill"
string svg = Symbol.Bolt.Svg();
foreach (var symbol in Symbols.Search("arrow up circle")) { }
foreach (var symbol in Symbols.In(SymbolCategory.Weather)) { }
```

The full guide, the gallery to browse every symbol and copy its XAML, and the source:
[github.com/ruan-luidy/Znak](https://github.com/ruan-luidy/Znak).
