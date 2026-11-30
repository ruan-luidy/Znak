<p align="center">
  <img src="../src/Znak.Gallery/Assets/znak.png" width="96" alt="Znak">
</p>

<h1 align="center">Znak</h1>

<p align="center">
  Os SF Symbols da Apple pra WPF: 4.491 símbolos como <code>Geometry</code> congelada, um ícone que mede como texto e extensões de XAML
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Znak.Wpf"><img src="https://img.shields.io/nuget/v/Znak.Wpf?label=nuget&color=3778bf" alt="NuGet"></a>
  <a href="https://github.com/ruan-luidy/Znak/releases/latest"><img src="https://img.shields.io/github/v/release/ruan-luidy/Znak?label=vitrine&color=3778bf" alt="Última versão"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-3778bf" alt="Windows 10 e 11">
  <img src="https://img.shields.io/badge/.NET-8%20%7C%2010-512bd4" alt=".NET 8 e 10">
  <img src="https://img.shields.io/badge/depend%C3%AAncias-nenhuma-5cc41c" alt="Sem dependências">
</p>

<p align="center">
  <a href="../README.md">English</a> · Português
</p>

![A vitrine, categoria Clima](images/pt/browse.png)

O Znak (*Знак*, "sinal" em russo) põe todos os SF Symbols no seu app WPF: o peso Bold, desenhado como a Apple desenha
no corpo 28, num arquivo só de 655 KB dentro da DLL. Cada símbolo sai como `Geometry` congelada, pronta pro
`Path.Data`, pra qualquer propriedade de ícone que aceite Geometry ou pro `SymbolIcon`, um controle pequeno que pega a
cor e o tamanho do texto em volta. Sem fonte pra instalar, sem renderizador de SVG, só o WPF.

Vem com uma vitrine pra achar o símbolo que você quer e copiar o XAML dele.

> **Os SF Symbols são da Apple.** A Apple licencia eles pra apps nas plataformas dela e não deixa usar em ícone de app,
> logo ou qualquer uso de marca. O Znak não muda isso: confira se o seu uso está coberto antes de publicar alguma coisa
> com ele.

## Por quê

O jeito comum de levar SF Symbols pro WPF é um `ResourceDictionary` com um `PathGeometry` por símbolo (6 MB de XAML pro
conjunto inteiro). Funciona, mas cada ícone vira um `Path` que você dimensiona e pinta na mão:

|  | PathGeometry num ResourceDictionary | Znak |
|---|---|---|
| Escolher o símbolo | `{StaticResource SF.HeartFill}`, uma chave em texto | `Symbol="HeartFill"` com IntelliSense, ou `Symbol.HeartFill` no C# |
| Nomes da Apple | somem na chave | os dois: `HeartFill` ou `heart.fill` |
| Tamanho no app | uns 6 MB de XAML | um pacote de 655 KB, aberto símbolo por símbolo no primeiro uso |
| Do lado do texto | `Width`/`Height` em cada `Path` | o `SymbolIcon` segue o `FontSize` em volta |
| Cor | `Fill` em cada `Path` | segue o `Foreground` em volta: o ícone do botão sai igual ao rótulo |
| Numa grade | o `Stretch="Uniform"` deixa o minus tão largo quanto a engrenagem | `Size` ou `Framed=True` deixam todos no mesmo corpo |
| No código | `TryFindResource("SF.Heart" + ...)` | `Geometry()`, `Name()`, `Category()`, `Svg()`, `Symbols.Search(...)` |

## Instalar

Pelo [NuGet](https://www.nuget.org/packages/Znak.Wpf):

```
dotnet add package Znak.Wpf
```

ou, no `.csproj`:

```xml
<PackageReference Include="Znak.Wpf" Version="0.1.1" />
```

O `.nupkg` também vai em cada [release](https://github.com/ruan-luidy/Znak/releases/latest). Pra compilar a partir do
código, como submódulo:

```
git submodule add https://github.com/ruan-luidy/Znak external/Znak
```

```xml
<ProjectReference Include="..\external\Znak\src\Znak.Wpf\Znak.Wpf.csproj" />
```

Precisa de .NET 8 ou mais novo no Windows (`net8.0-windows` pra cima) com WPF, e mais nada: nem HandyControl, nem
pacote de ícones.

## Começo rápido

1. `dotnet add package Znak.Wpf` e ponha o namespace na janela ou no user control:

   ```xml
   xmlns:znak="https://github.com/ruan-luidy/Znak"
   ```

2. Use um símbolo:

   ```xml
   <znak:SymbolIcon Symbol="HeartFill" />
   ```

3. Ache os outros na [vitrine](#a-vitrine) (ou no IntelliSense) e copie o XAML de lá.

## Guia

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/pt/guide-dark.png">
  <img src="images/pt/guide-light.png" alt="SymbolIcon do lado do texto e dentro de botões, com Size, e como Geometry com e sem Framed">
</picture>

### Nomes

Cada símbolo é um membro do enum `Symbol`, com o nome da Apple e cada parte começando em maiúscula; nome que começa
com número ganha `Number` na frente. O XAML aceita os dois.

| Apple | `Symbol` |
|---|---|
| `heart.fill` | `HeartFill` |
| `square.and.arrow.up` | `SquareAndArrowUp` |
| `0.circle` | `Number0Circle` |

No C#, `Symbols.TryParse("heart.fill", out var heart)` e `Symbols.Parse(...)` também aceitam os dois, e
`Symbol.HeartFill.Name()` devolve o da Apple.

### SymbolIcon, no corpo do texto

```xml
<StackPanel Orientation="Horizontal" TextElement.FontSize="16">
  <znak:SymbolIcon Symbol="GearshapeFill" Margin="0,0,6,0" />
  <TextBlock Text="Configurações" />
</StackPanel>
```

O `SymbolIcon` se comporta como um pedaço de texto. `Foreground` e `FontSize` são herdados, então ele pega a cor e o
tamanho de onde estiver e desenha o símbolo nesse corpo, do jeito que os SF Symbols foram feitos pra usar: com
`FontSize="13"` o símbolo tem o tamanho de um texto de 13. A largura depende do símbolo (o minus é mais largo que a
setinha), a altura é a da linha, e o símbolo fica no meio dela, alinhado com o texto do lado.

| Propriedade | |
|---|---|
| `Symbol` | o símbolo; vazio não desenha nada |
| `Foreground` | herdado, como o `TextBlock.Foreground` |
| `FontSize` | herdado; o corpo em que o símbolo sai |
| `Size` | opcional: um quadrado fixo, veja abaixo |

### Quadrado fixo: Size

```xml
<znak:SymbolIcon Symbol="Minus" Size="24" />
```

Com `Size`, o ícone ocupa um quadrado de `Size` × `Size` e todos os símbolos saem na mesma escala dentro dele, então a
grade ou a barra de ferramentas fica certinha: o minus continua um traço curto, a engrenagem fica do tamanho do mais.
Símbolo mais largo que o quadrado (`person.3`, os carros de lado) diminui até caber.

### Dentro de botões

Como a cor e o tamanho são herdados, o `SymbolIcon` dentro de um botão não precisa de mais nada:

```xml
<Button>
  <StackPanel Orientation="Horizontal">
    <znak:SymbolIcon Symbol="SquareAndArrowUp" Margin="0,0,6,0" />
    <TextBlock Text="Compartilhar" />
  </StackPanel>
</Button>
```

Desabilitado, com o mouse em cima, apertado: o que o estilo do botão fizer com o `Foreground`, o ícone acompanha.

### Como Geometry: {znak:Sf}

```xml
<Path Data="{znak:Sf TrashFill}" Fill="White" Stretch="Uniform" Width="16" Height="16" />
<Button hc:IconElement.Geometry="{znak:Sf Bell, Framed=True}" />
```

O `{znak:Sf}` devolve a `Geometry` do símbolo, justa no desenho, pra tudo que aceita uma: `Path.Data`, o
`IconElement.Geometry` do HandyControl, um `GeometryDrawing`, os seus templates.

Com `Stretch="Uniform"` a geometria justa enche a caixa: o minus sai tão largo quanto a caixa e o símbolo alto, tão alto
quanto. `Framed=True` devolve o símbolo no meio de um quadrado um pouco maior que o corpo: esticados na mesma caixa,
todos saem do mesmo tamanho, como o `SymbolIcon` com `Size`. Use nos lugares de ícone que esticam.

### Como imagem: {znak:SfImage}

```xml
<Image Source="{znak:SfImage StarFill, Brush=Gold}" Width="16" />
<MenuItem Header="Favorito">
  <MenuItem.Icon>
    <Image Source="{znak:SfImage StarFill, Brush=Gold}" />
  </MenuItem.Icon>
</MenuItem>
```

Uma `DrawingImage` quadrada (o mesmo quadro do `Framed`), pra tudo que pede `ImageSource`. No código:
`Symbol.StarFill.Image(Brushes.Gold)`.

### Binding

O `SymbolIcon.Symbol` aceita binding como qualquer propriedade. O view model pode expor um `Symbol` ou um texto com o
nome da Apple:

```csharp
public Symbol Icon => IsPlaying ? Symbol.PauseFill : Symbol.PlayFill;
```

```xml
<znak:SymbolIcon Symbol="{Binding Icon}" />
```

Pra propriedades que pedem `Geometry`, o `SymbolGeometryConverter` transforma um `Symbol` (ou o nome dele) na geometria
no quadro, ou na justa com `ConverterParameter=Tight`:

```xml
<Window.Resources>
  <znak:SymbolGeometryConverter x:Key="SymbolGeometry" />
</Window.Resources>

<Button hc:IconElement.Geometry="{Binding Icon, Converter={StaticResource SymbolGeometry}}" />
```

### No código

```csharp
using Znak;

Geometry heart = Symbol.HeartFill.Geometry();           // congelada e guardada: a mesma instância sempre
Geometry minus = Symbol.Minus.FramedGeometry();         // no quadro
string name = Symbol.HeartFill.Name();                  // "heart.fill"
SymbolCategory category = Symbol.HeartFill.Category();  // SymbolCategory.Health
Size size = Symbol.HeartFill.Size();                    // o desenho no corpo 28: 28,5 × 26,4
string svg = Symbol.Bolt.Svg();                         // um SVG de uma linha, fill="currentColor" por padrão
string d = Symbol.Bolt.PathData();                      // só o atributo d
ImageSource star = Symbol.StarFill.Image(Brushes.Gold);
```

| `Symbols` | |
|---|---|
| `All`, `Count` | todos os símbolos, na ordem da Apple |
| `In(categoria)` | os símbolos de uma categoria |
| `Search(busca)` | os que têm todas as palavras da busca no nome, o mais parecido primeiro: `"arrow up circle"` |
| `TryParse`, `Parse` | o nome da Apple ou o do enum |
| `PointSize` | 28, o corpo em que os desenhos foram tirados |
| `FrameSize` | o lado do quadro (34 no corpo 28) |

As geometrias são congeladas, então dá pra usar de qualquer thread.

### Categorias e busca

Cada símbolo tem uma das categorias do app SF Symbols da Apple: Comunicação, Clima, Mapas, Objetos e ferramentas,
Dispositivos, Câmeras e fotos, Jogos, Conectividade, Transporte, Automotivo, Acessibilidade, Privacidade e segurança,
Pessoas, Casa, Exercícios, Natureza, Edição, Formatação de texto, Mídia, Teclado, Comércio, Tempo, Saúde, Formas,
Setas, Índices e Matemática (no enum `SymbolCategory`, em inglês). Dá pra montar um seletor de ícone pros seus
usuários:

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

## A vitrine

O `Znak.Gallery.exe`, no [último release](https://github.com/ruan-luidy/Znak/releases/latest) (um arquivo só, nada pra
instalar, Windows 10/11 x64), é um navegador de símbolos no visual da [Uzor](https://github.com/ruan-luidy/Uzor), claro
e escuro:

- todos os símbolos por categoria, com quantos tem cada uma;
- busca por palavras em qualquer ordem (`arrow up circle`); algumas palavras em português também valem ("seta pra
  cima" acha `arrow.up`);
- só contorno ou só preenchido, e três tamanhos de grade;
- o escolhido em todos os tamanhos, no meio do texto e com o XAML, a Geometry, o C#, o SVG e o path prontos pra copiar.

![Início](images/pt/overview.png)

![Buscando](images/pt/search.png)

![Tema claro, grade grande](images/pt/light.png)

| Tecla | |
|---|---|
| ← → | símbolo anterior e próximo |
| ↑ ↓ | uma linha pra cima ou pra baixo (também da busca) |
| Ctrl+C | copia o nome do escolhido |

## Desempenho

Medido num PC de mesa:

- a DLL tem 840 KB, e o pacote dentro dela 655 KB;
- a primeira chamada lê o índice do pacote em uns 16 ms (uns 2 MB depois de aberto);
- a `Geometry` de cada símbolo é montada na primeira vez que pedem, em uns 18 µs, e depois fica congelada e guardada: os
  4.491 levam uns 80 ms;
- a geometria é um `StreamGeometry`, o tipo mais leve que o WPF tem.

## Como o pacote funciona

O `tools/pack/symbolSet.json` tem os símbolos como path SVG, 6,7 MB deles. O `tools/pack/pack.cs` transforma isso no
`src/Znak.Wpf/Data/symbols.znak`: cada comando do path vira um byte, cada coordenada um número inteiro de décimos de
milésimo guardado como a diferença pra anterior num varint zigue-zague, e Brotli por cima. 655 KB ao todo, sem perder
nada: os testes remontam os 4.491 símbolos e comparam cada um com o que o próprio WPF lê do path original.

A mesma ferramenta escreve o `Symbol.g.cs` (os enums, na ordem do pacote) e separa os símbolos em categorias pela
primeira palavra do nome. Pra refazer os dois:

```
dotnet run tools/pack/pack.cs -- tools/pack/symbolSet.json src/Znak.Wpf
```

## Perguntas

**Outros pesos? Multicolorido, hierárquico?** Ainda não: o conjunto tem só o peso Bold e uma cor por símbolo (o
`Foreground`). O `pack.cs` lê a entrada `bold` de cada símbolo; uma exportação com outros pesos daria pra empacotar do
mesmo jeito.

**O que acontece com um nome errado no XAML?** O mesmo que com qualquer valor de enum errado: a tela não abre, com
`'heart.fil' is not an SF Symbol.`. No C# o enum é conferido na compilação.

**Precisa de HandyControl ou da Uzor?** Não. Só a vitrine usa; a biblioteca é só WPF.

**.NET Framework?** Não, .NET 8 ou mais novo.

**Posso usar um símbolo no ícone ou no logo do meu app?** Não. A licença da Apple não deixa SF Symbols em ícone, logo ou
uso de marca. O ícone da própria vitrine é do [Phosphor](https://phosphoricons.com) por isso.

**Deu algum problema.** Abra uma [issue](https://github.com/ruan-luidy/Znak/issues) com o nome do símbolo e um print.

## Compilar

```
git clone --recursive https://github.com/ruan-luidy/Znak
dotnet build Znak.slnx
dotnet test tests/Znak.Wpf.Tests
dotnet run --project src/Znak.Gallery
```

`src/Znak.Wpf` é a biblioteca, `src/Znak.Gallery` a vitrine, `tests/Znak.Wpf.Tests` os testes e `tools/` o gerador
do pacote e o do ícone. A Uzor vem como submódulo em `external/Uzor`, por isso o `--recursive`.

`Znak.Gallery.exe --snapshots <pasta> [--lang en|pt]` fotografa cada tela da vitrine em PNG, no escuro e no claro,
fora da tela e sem tomar o foco; `--readme <pasta>` tira as imagens deste README. Uma tag `vX.Y.Z` monta o release: o
pacote e o exe único da vitrine.

## Créditos

SF Symbols da Apple. A vitrine é feita em cima da [Uzor](https://github.com/ruan-luidy/Uzor) e do
[HandyControl](https://github.com/HandyOrg/HandyControl); o ícone dela é do [Phosphor](https://phosphoricons.com).

## Licença

O código (a biblioteca, a vitrine e as ferramentas) é [MIT](../LICENSE). Os SF Symbols em si, no
`tools/pack/symbolSet.json` e no pacote feito a partir dele, são da Apple e não entram nessa licença.
