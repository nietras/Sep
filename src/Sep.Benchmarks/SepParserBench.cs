using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;

namespace nietras.SeparatedValues.Benchmarks;

public class SepParserBench
{
    const int CharsLength = 32 * 1024;
    public record FillerSpec(string Name, char Separator, string Text)
    {
        public int Copies => CharsLength / Text.Length;
        public int TotalLength => Copies * Text.Length;
        public override string ToString() => $"{Name} {TotalLength:D8}";
    }

    public record ParserSpec(string Name, object Instance)
    {
        public override string ToString() => Name;
    }

#pragma warning disable CA1823 // Avoid unused private fields
    const string PackageAssetsText = @"75fcf875-017d-4579-bfd9-791d3e6767f0,2020-11-28T01:50:41.2449947+00:00,Akinzekeel.BlazorGrid,0.9.1-preview,2020-11-27T22:42:54.3100000+00:00,AvailableAssets,RuntimeAssemblies,,,net5.0,,,,,,lib/net5.0/BlazorGrid.dll,BlazorGrid.dll,.dll,lib,net5.0,.NETCoreApp,5.0.0.0,,,0.0.0.0\r\n";
#pragma warning restore CA1823 // Avoid unused private fields

    readonly ParserSpec[] _parsers;
    readonly FillerSpec[] _fillers;
    ISepParser? _parser;
    SepParserOptions _parserOptions;
    readonly int _parserPaddingLengthMax = 32;
    SepReaderState? _state;

    public SepParserBench()
    {
#pragma warning disable CA1307 // Specify StringComparison for clarity
        _parsers = SepParserFactory.CreateAcceleratedParsers().Select(p =>
            new ParserSpec(p.Key.Replace("SepParser", "").Replace("SepParserVector", ""), p.Value)).ToArray();
#pragma warning restore CA1307 // Specify StringComparison for clarity
        _parserPaddingLengthMax = Math.Max(_parserPaddingLengthMax,
            _parsers.Select(p => ((ISepParser)p.Instance).PaddingLength).Max());
#if false //DEBUG
        _fillers = new FillerSpec[]
        {
            new("Sequence", ';', FillSequence)
        };
#else
        _fillers =
        [
            new("0_Assets___", ',', PackageAssetsText),
            //new("1_Floats___", ';', FloatsText),
            //new("1_ManyChars", ';', FillFor(";\n\r\"____;___\n___" + "\r___\"___####ˉˉˉˉ")),
            //new("2_FewSep___", ';', FillFor("ˉˉ;ˉˉˉˉˉˉˉˉˉˉˉˉ;ˉˉˉˉˉˉˉˉˉˉˉ;ˉˉˉˉˉˉˉˉˉ;ˉˉˉˉˉ")),
            //new("3_NoChars__", ';', FillFor("ˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉ")),
            //new("4_FullSeps_", ';', FillFor(";;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;")),
        ];
#endif
        Parser = _parsers.First();
        Filler = _fillers.First();
        GlobalSetup();
    }

    [ParamsSource(nameof(Parsers))]
    public ParserSpec Parser { get; set; }
    public IEnumerable<ParserSpec> Parsers() => _parsers;

    [ParamsSource(nameof(Fillers))]
    public FillerSpec Filler { get; set; }
    public IEnumerable<FillerSpec> Fillers() => _fillers;

    public int Length => _state!._charsDataEnd;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _parser = (ISepParser)Parser.Instance;
        _parserOptions = new SepParserOptions(new Sep(Filler.Separator));
        var text = Filler.Text;
        var copies = Filler.Copies;
        _state = new();
        _state._chars = ArrayPool<char>.Shared.Rent(Filler.TotalLength + _parser.PaddingLength);
        FillCopies(text, copies);
        _state._charsDataEnd = Filler.TotalLength;
        _state._chars.ClearPaddingAfterData(_state._charsDataEnd, _parser.PaddingLength);
        _state._colEndsOrColInfos = ArrayPool<int>.Shared.Rent(SepReaderState.ColEndsInitialLength);
        _state._parsedRows = ArrayPool<SepRowInfo>.Shared.Rent(SepReaderState.ParsedRowsLength);
    }


    [Benchmark(Baseline = true)]
    public void ParseColEnds()
    {
        _state!._currentRowColCount = 0;
        _state!._parsingLineNumber = 0;
        _state!._charsParseStart = 0;
        _state!._parsedRowsCount = 0;
        _state._parsingRowCharsStartIndex = 0;
        _state._parsingRowColCount = 0;
        _state._parsingRowColEndsOrInfosStartIndex = 0;
        _state._parsingRowQuoteCount = 0;
        _parser!.ParseColEnds(_state, _parserOptions);
    }

    //[Benchmark]
    public void Copy()
    {
        FillCopies(Filler.Text, Filler.Copies);
    }

    void FillCopies(string text, int copies)
    {
        var charsSpan = _state!._chars.AsSpan();
        for (var i = 0; i < copies; i++)
        {
            text.AsSpan().CopyTo(charsSpan.Slice(i * text.Length, text.Length));
        }
    }
}
