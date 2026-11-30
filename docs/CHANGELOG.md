# Novidades

## 0.1.1

- O pacote vai pro nuget.org (`dotnet add package Znak.Wpf`), com o ícone, um README próprio pra página dele e a licença com o aviso de que os SF Symbols são da Apple.

## 0.1.0

- Os 4.491 SF Symbols (peso Bold, como a Apple desenha no corpo 28) num pacote só de 655 KB dentro da DLL. Cada um sai como `Geometry` congelada, montada na primeira vez que pedem e guardada.
- `SymbolIcon`: pega a cor e o tamanho do texto em volta (dentro de um botão sai igual ao rótulo) ou ocupa um quadrado fixo com `Size`, com todos os símbolos no mesmo corpo.
- `{znak:Sf}` pra `Path.Data` e ícone por Geometry, com `Framed=True` pra todos saírem do mesmo tamanho; `{znak:SfImage}` pra `Image` e menu; `SymbolGeometryConverter` pra binding.
- O enum `Symbol` com os 4.491 nomes no IntelliSense; o XAML aceita também o nome da Apple (`gearshape.fill`).
- Nome, categoria (as 27 do app SF Symbols), tamanho, SVG e path de cada símbolo; busca por palavras e por categoria.
- A vitrine (`Znak.Gallery.exe`, um arquivo só): categorias, busca (com algumas palavras em português), contorno ou preenchido, três tamanhos de grade, as setas do teclado e o XAML, a Geometry, o C#, o SVG e o path pra copiar, no claro e no escuro.
