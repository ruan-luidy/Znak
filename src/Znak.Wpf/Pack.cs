using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Znak
{
  // O symbols.znak aberto: o índice inteiro na memória e o traço de cada símbolo decodificado só quando pedem
  internal sealed class Pack
  {
    private static readonly Lazy<Pack> Loaded = new(Load);

    private readonly byte[] _data;
    private readonly int[] _offsets;
    private readonly int[] _lengths;
    private readonly Geometry?[] _geometries;

    private Pack(byte[] data)
    {
      _data = data;
      using var reader = new BinaryReader(new MemoryStream(data, writable: false), Encoding.UTF8);
      if (!reader.ReadBytes(4).AsSpan().SequenceEqual("ZNAK"u8) || reader.ReadByte() != 1)
        throw new InvalidDataException("symbols.znak com formato desconhecido.");

      Unit = reader.ReadSingle();
      var count = reader.Read7BitEncodedInt();
      Names = new string[count];
      Categories = new SymbolCategory[count];
      Sizes = new Size[count];
      _offsets = new int[count];
      _lengths = new int[count];
      _geometries = new Geometry?[count];
      ByName = new Dictionary<string, int>(count, StringComparer.Ordinal);
      for (var i = 0; i < count; i++)
      {
        Names[i] = reader.ReadString();
        Categories[i] = (SymbolCategory)reader.ReadByte();
        Sizes[i] = new Size(reader.ReadSingle(), reader.ReadSingle());
        _lengths[i] = reader.Read7BitEncodedInt();
        _offsets[i] = (int)reader.BaseStream.Position;
        reader.BaseStream.Seek(_lengths[i], SeekOrigin.Current);
        ByName[Names[i]] = i;
      }
    }

    public static Pack Instance => Loaded.Value;

    public double Unit { get; }

    public string[] Names { get; }

    public SymbolCategory[] Categories { get; }

    public Size[] Sizes { get; }

    public Dictionary<string, int> ByName { get; }

    public Geometry Geometry(int index)
    {
      if (Volatile.Read(ref _geometries[index]) is { } cached)
        return cached;

      var geometry = Decode(index);
      geometry.Freeze();
      return Interlocked.CompareExchange(ref _geometries[index], geometry, null) ?? geometry;
    }

    public string PathData(int index)
    {
      var text = new StringBuilder(_lengths[index] * 3);
      var path = new PathReader(_data.AsSpan(_offsets[index], _lengths[index]));
      var closes = false;
      while (path.Read(out var command))
      {
        switch (command)
        {
          case PathCommand.Move:
          case PathCommand.MoveOpen:
            if (closes)
              text.Append('Z');
            closes = command == PathCommand.Move;
            Append(text.Append('M'), path.X(), path.Y());
            break;
          case PathCommand.Line:
            Append(text.Append('L'), path.X(), path.Y());
            break;
          case PathCommand.Horizontal:
            Append(text.Append('H'), path.X());
            break;
          case PathCommand.Vertical:
            Append(text.Append('V'), path.Y());
            break;
          case PathCommand.Cubic:
            Append(text.Append('C'), path.X(), path.Y());
            Append(text.Append(' '), path.X(), path.Y());
            Append(text.Append(' '), path.X(), path.Y());
            break;
        }
      }

      if (closes)
        text.Append('Z');
      return text.ToString();
    }

    private static Pack Load()
    {
      using var resource = typeof(Pack).Assembly.GetManifestResourceStream("Znak.symbols.znak")
        ?? throw new InvalidOperationException("symbols.znak não está embutido no Znak.Wpf.");
      using var brotli = new BrotliStream(resource, CompressionMode.Decompress);
      using var buffer = new MemoryStream(2 * 1024 * 1024);
      brotli.CopyTo(buffer);
      return new Pack(buffer.ToArray());
    }

    private static void Append(StringBuilder text, double x) =>
      text.Append(x.ToString("0.####", CultureInfo.InvariantCulture));

    private static void Append(StringBuilder text, double x, double y)
    {
      Append(text, x);
      Append(text.Append(' '), y);
    }

    // O SVG pinta pela regra nonzero; a figura de dentro com o sentido trocado é que vira furo
    private StreamGeometry Decode(int index)
    {
      var geometry = new StreamGeometry { FillRule = FillRule.Nonzero };
      using (var context = geometry.Open())
      {
        var path = new PathReader(_data.AsSpan(_offsets[index], _lengths[index]));
        while (path.Read(out var command))
        {
          switch (command)
          {
            case PathCommand.Move:
            case PathCommand.MoveOpen:
              context.BeginFigure(new Point(path.X(), path.Y()), isFilled: true, isClosed: command == PathCommand.Move);
              break;
            case PathCommand.Line:
              context.LineTo(new Point(path.X(), path.Y()), isStroked: true, isSmoothJoin: false);
              break;
            case PathCommand.Horizontal:
              context.LineTo(new Point(path.X(), path.LastY), isStroked: true, isSmoothJoin: false);
              break;
            case PathCommand.Vertical:
              context.LineTo(new Point(path.LastX, path.Y()), isStroked: true, isSmoothJoin: false);
              break;
            case PathCommand.Cubic:
              context.BezierTo(
                new Point(path.X(), path.Y()),
                new Point(path.X(), path.Y()),
                new Point(path.X(), path.Y()),
                isStroked: true,
                isSmoothJoin: false);
              break;
          }
        }
      }

      return geometry;
    }
  }

  internal enum PathCommand : byte
  {
    Move,
    MoveOpen,
    Line,
    Horizontal,
    Vertical,
    Cubic,
  }

  // Coordenadas em décimos de milésimo, cada uma somada à anterior do mesmo eixo (varint zigue-zague)
  internal ref struct PathReader(ReadOnlySpan<byte> bytes)
  {
    private readonly ReadOnlySpan<byte> _bytes = bytes;
    private int _at;
    private int _x;
    private int _y;

    public readonly double LastX => _x / 10000.0;

    public readonly double LastY => _y / 10000.0;

    public bool Read(out PathCommand command)
    {
      if (_at >= _bytes.Length)
      {
        command = default;
        return false;
      }

      command = (PathCommand)_bytes[_at++];
      return true;
    }

    public double X()
    {
      _x += Delta();
      return LastX;
    }

    public double Y()
    {
      _y += Delta();
      return LastY;
    }

    private int Delta()
    {
      uint value = 0;
      var shift = 0;
      byte b;
      do
      {
        b = _bytes[_at++];
        value |= (uint)(b & 0x7F) << shift;
        shift += 7;
      }
      while ((b & 0x80) != 0);
      return (int)(value >> 1) ^ -(int)(value & 1);
    }
  }
}
