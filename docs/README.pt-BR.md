<p align="center">
  <img src="../src/Znak.Gallery/Assets/znak.png" width="96" alt="Znak">
</p>

<h1 align="center">Znak</h1>

<p align="center">
  Os SF Symbols da Apple pra WPF: 4.491 símbolos como <code>Geometry</code> congelada, um ícone que mede como texto e extensões de XAML
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-3778bf" alt="Windows 10 e 11">
  <img src="https://img.shields.io/badge/.NET-8%20%7C%2010-512bd4" alt=".NET 8 e 10">
  <img src="https://img.shields.io/badge/WPF-sem%20depend%C3%AAncias-5cc41c" alt="WPF, sem dependências">
</p>

<p align="center">
  <a href="../README.md">English</a> · Português
</p>

![A vitrine, categoria Clima](images/pt/browse.png)

O Znak (*Знак*, "sinal" em russo) junta todos os SF Symbols, no peso Bold como a Apple desenha no corpo 28, num arquivo
só de 655 KB dentro da DLL e entrega cada um como `Geometry` congelada: pronta pro `Path.Data`, pra qualquer propriedade
de ícone que aceite Geometry ou pro `SymbolIcon` dele. Sem fonte pra instalar, sem renderizador de SVG, só o WPF.

> **Sobre a licença.** Os SF Symbols são da Apple. A Apple licencia eles pra apps nas plataformas dela e não deixa usar
> em ícone de app, logo ou qualquer uso de marca. O Znak não muda isso: confira se o seu uso está coberto antes de
> publicar alguma coisa com ele.

## Como usar

```xml
xmlns:znak="https://github.com/ruan-luidy/Znak"
```

### SymbolIcon

```xml
<znak:SymbolIcon Symbol="HeartFill" />
<znak:SymbolIcon Symbol="gearshape.fill" Size="16" />
```

O `SymbolIcon` pega o `Foreground` e o `FontSize` de quem está em volta, como um `TextBlock`: dentro de um botão sai na
cor e no tamanho do rótulo, e do lado de um texto fica alinhado com ele (a largura depende do símbolo, a altura é a da
linha). Com `Size` ele ocupa um quadrado fixo e todos os símbolos saem no mesmo corpo, que é o que uma grade ou uma
barra de ferramentas pede.

O símbolo vai pelo nome do enum (`GearshapeFill`, o IntelliSense lista os 4.491) ou pelo nome da Apple
(`gearshape.fill`).

### Como Geometry

```xml
<Path Data="{znak:Sf TrashFill}" Fill="White" Stretch="Uniform" Width="16" Height="16" />
<Button hc:IconElement.Geometry="{znak:Sf Bell, Framed=True}" />
<Image Source="{znak:SfImage StarFill, Brush=Gold}" Width="16" />
```

O `{znak:Sf}` devolve a `Geometry` do símbolo, justa no desenho. Com `Framed=True` ela vem centrada num quadro um pouco
maior que o corpo, e o `Stretch="Uniform"` deixa todos no mesmo tamanho em vez de esticar cada um até a borda (o
`minus` sairia largo, o `person.3` pequeno). O `{znak:SfImage}` dá uma `ImageSource` quadrada pra `Image`, ícone de
janela e menu. Pra binding tem o `SymbolGeometryConverter`.

### No código

```csharp
Geometry heart = Symbol.HeartFill.Geometry();        // congelada e guardada: a mesma instância sempre
Geometry minus = Symbol.Minus.FramedGeometry();
string name = Symbol.HeartFill.Name();               // "heart.fill"
SymbolCategory category = Symbol.HeartFill.Category(); // Health
string svg = Symbol.Bolt.Svg();                      // ou .PathData() pro atributo d
ImageSource star = Symbol.StarFill.Image(Brushes.Gold);

Symbols.TryParse("gearshape.fill", out var gear);
foreach (var symbol in Symbols.Search("arrow up circle")) { }
foreach (var symbol in Symbols.In(SymbolCategory.Weather)) { }
```

As categorias são as do app SF Symbols da Apple (Comunicação, Clima, Setas, Formas...), uma por símbolo.

## A vitrine

O `Znak.Gallery` é um navegador de símbolos no visual da [Uzor](https://github.com/ruan-luidy/Uzor), claro e escuro:
todos os símbolos por categoria, busca (que entende algumas palavras em português, "seta pra cima" acha `arrow.up`),
contorno ou preenchido, três tamanhos de grade e as setas do teclado pra andar. O escolhido aparece em todos os
tamanhos, no meio do texto e com o XAML, a Geometry, o C#, o SVG e o path prontos pra copiar.

![Início](images/pt/overview.png)

![Tema claro, grade grande](images/pt/light.png)

```
dotnet run --project src/Znak.Gallery
```

Pra revisar sem abrir nada na tela, `Znak.Gallery.exe --snapshots <pasta> [--lang en|pt]` fotografa cada cena em PNG,
no escuro e no claro, fora da tela e sem tomar o foco.

## Como o pacote funciona

O `data/symbolSet.json` tem os símbolos como path SVG (6,7 MB). O `tools/pack.cs` transforma ele no `symbols.znak`: cada
comando do path num byte, as coordenadas em décimos de milésimo como diferença em varint zigue-zague, Brotli por cima,
655 KB ao todo. A DLL lê o índice em uns 16 ms e decodifica a `Geometry` de um símbolo na primeira vez que pedem (os
4.491 levam uns 80 ms), depois congela e guarda. Os testes conferem cada símbolo decodificado contra o `Geometry.Parse`
do path original.

```
dotnet run tools/pack.cs -- data/symbolSet.json src/Znak.Wpf
```

refaz o pacote e o enum `Symbol` na mesma ordem.

## Compilar

```
git clone --recursive https://github.com/ruan-luidy/Znak
dotnet build Znak.slnx
dotnet test tests/Znak.Wpf.Tests
```

A biblioteca (`src/Znak.Wpf`) é `net8.0-windows` e `net10.0-windows` e não depende de nada. A vitrine usa a Uzor, que
vem como submódulo em `external/Uzor`, e o HandyControls.
