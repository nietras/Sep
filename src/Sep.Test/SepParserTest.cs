using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace nietras.SeparatedValues.Test;

[TestClass]
public class SepParserTest
{
    readonly SepReaderState _state = new();
    readonly SepReaderState _stateUnescape = new(colUnquoteUnescape: true);
    readonly char[] _chars;
    readonly int[] _colEndsOrColInfos;

    public SepParserTest()
    {
        _chars = new char[2048];
        _colEndsOrColInfos = new int[2048];

        _state._chars = _chars;
        _state._colEndsOrColInfos = _colEndsOrColInfos;

        _stateUnescape._chars = _chars;
        _stateUnescape._colEndsOrColInfos = _colEndsOrColInfos;
    }

    public static IEnumerable<object[]> Parsers => SepParserFactory.CreateAvailableParsers()
        .Select(f => new object[] { f.Value });

    public static IEnumerable<object[]> ParsersAndColInfos => Parsers
        .SelectMany(p => new[] { new object[] { p[0], false }, new object[] { p[0], true } });

    [TestMethod]
    [DynamicData(nameof(ParsersAndColInfos))]
    public void SepParserTest_Options(object parserObject, bool colInfos)
    {
        var parser = (ISepParser)parserObject;
        foreach (var separator in new[] { '\t', Sep.Min.Separator, ';', ',', Sep.Max.Separator })
        {
            foreach (var disableQuotes in new[] { false, true })
            {
                var options = new SepParserOptions(new Sep(separator), disableQuotes);
                using var state = CreateState($"\"a{separator}b\"{separator}\u013B\u017E\u0122\u010A\u010D\r\n");
                Parse(parser, state, colInfos, options);
                Assert.AreEqual(1, state._parsedRowsCount);
                Assert.AreEqual(new SepRowInfo(2, disableQuotes ? 3 : 2), state._parsedRows[0]);
                Assert.AreEqual((nuint)0, state._parsingRowQuoteCount);
            }
        }
    }

    [TestMethod]
    [DynamicData(nameof(ParsersAndColInfos))]
    public void SepParserTest_LineEndingOptions(object parserObject, bool colInfos)
    {
        var parser = (ISepParser)parserObject;
        var options = new SepParserOptions(Sep.Default);
        foreach (var lineEnding in new[] { '\n', '\r' })
        {
            foreach (var useLineFeed in new[] { false, true })
            {
                var custom = useLineFeed
                    ? options with { LineFeed = (byte)lineEnding, CarriageReturn = byte.MaxValue }
                    : options with { LineFeed = byte.MaxValue, CarriageReturn = (byte)lineEnding };
                using var state = CreateState("a;b" + lineEnding);
                Parse(parser, state, colInfos, custom);
                Assert.AreEqual(1, state._parsedRowsCount);
                Assert.AreEqual(new SepRowInfo(2, 2), state._parsedRows[0]);
            }
        }
    }

    [TestMethod]
    public void SepParserTest_Stateless()
    {
        var types = typeof(ISepParser).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(ISepParser).IsAssignableFrom(type));
        Assert.IsNotEmpty(types);
        foreach (var type in types)
        {
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.AreEqual(0, fields.Length, $"{type.Name} must not contain fields.");
            Assert.IsNull(type.TypeInitializer, $"{type.Name} must not require static initialization.");
        }
    }

    [TestMethod]
    [DynamicData(nameof(ParsersAndColInfos))]
    public void SepParserTest_QuoteCount_NoProgress(object parserObject, bool colInfos)
    {
        var parser = (ISepParser)parserObject;
        using var state = CreateState("");
        state._parsingRowQuoteCount = nuint.MaxValue;
        Parse(parser, state, colInfos);
        Assert.AreEqual(nuint.MaxValue, state._parsingRowQuoteCount);
        Assert.AreEqual(0, state._charsParseStart);

        ";".AsSpan().CopyTo(state._chars);
        state._charsDataEnd = 1;
        state._parsingRowColCount = state._colEndsOrColInfos.Length / (colInfos ? 2 : 1) - parser.PaddingLength;
        state._parsingRowQuoteCount = 3;
        Parse(parser, state, colInfos);
        Assert.AreEqual((nuint)3, state._parsingRowQuoteCount);
        Assert.AreEqual(0, state._charsParseStart);
    }

    [TestMethod]
    [DynamicData(nameof(ParsersAndColInfos))]
    public void SepParserTest_QuoteCount_ContinuationAndIndependentStates(object parserObject, bool colInfos)
    {
        var parser = (ISepParser)parserObject;
        var text = "\"" + new string('x', 80) + ";\"\"q\r\nmore\";end\r\nplain;\"last\"\"open";
        using var state = CreateState(text[..81]);
        Parse(parser, state, colInfos);
        Assert.AreEqual((nuint)1, state._parsingRowQuoteCount);
        Assert.AreEqual(0, state._parsedRowsCount);

        using var independent = CreateState("a;b\n");
        Parse(parser, independent, colInfos);
        Assert.AreEqual((nuint)0, independent._parsingRowQuoteCount);
        Assert.AreEqual(new SepRowInfo(2, 2), independent._parsedRows[0]);

        text.AsSpan().CopyTo(state._chars);
        state._charsDataEnd = text.Length;
        Parse(parser, state, colInfos);
        Assert.AreEqual((nuint)3, state._parsingRowQuoteCount);
        Assert.AreEqual(text.Length, state._charsParseStart);
        Assert.AreEqual(1, state._parsedRowsCount);
        Assert.AreEqual(new SepRowInfo(3, 2), state._parsedRows[0]);
        Assert.AreEqual(1, state._parsingRowColCount);
        if (colInfos) { Assert.AreEqual(4, state._colEndsOrColInfos[3]); }
    }

    static void Parse(ISepParser parser, SepReaderState state, bool colInfos, SepParserOptions? options = null)
    {
        var parserOptions = options ?? new(Sep.Default);
        if (colInfos) { parser.ParseColInfos(state, parserOptions); }
        else { parser.ParseColEnds(state, parserOptions); }
    }

    static SepReaderState CreateState(string text)
    {
        var state = new SepReaderState
        {
            _chars = ArrayPool<char>.Shared.Rent(2048),
            _colEndsOrColInfos = ArrayPool<int>.Shared.Rent(2048),
            _charsDataEnd = text.Length,
            _arrayPool = new(),
        };
        Array.Clear(state._chars);
        Array.Clear(state._colEndsOrColInfos);
        state._colEndsOrColInfos[0] = -1;
        text.AsSpan().CopyTo(state._chars);
        return state;
    }

    [TestMethod]
    public void SepParserTest_Best()
    {
        var best = SepParserFactory.Best;
        Assert.IsNotNull(best);
        Assert.AreSame(best, SepParserFactory.Best);

        var forceParserName = SepParserFactory.GetForceParserName();
        if (string.IsNullOrEmpty(forceParserName))
        {
            Assert.IsInstanceOfType(best, GetBestExpectedType());

        }
        else if (!SepParserFactory.CreateAvailableParsers().ContainsKey(forceParserName))
        {
            Assert.Inconclusive($"Unknown or unavailable forced parser name '{forceParserName}'");
        }

        static Type GetBestExpectedType()
        {
            if (Environment.Is64BitProcess && Avx512BW.IsSupported)
            { return typeof(SepParserAvx512To2x256To512CmpOrMoveMaskTzcnt); }
            if (Avx512BW.IsSupported)
            { return typeof(SepParserAvx512To256CmpOrMoveMaskTzcnt); }
            if (Environment.Is64BitProcess && Vector512.IsHardwareAccelerated)
            { return typeof(SepParserVector512NrwCmpExtMsbTzcnt); }
            if (Avx2.IsSupported) { return typeof(SepParserAvx2PackCmpOrMoveMaskTzcnt); }
            if (Sse2.IsSupported) { return typeof(SepParserSse2PackCmpOrMoveMaskTzcnt); }
            if (Environment.Is64BitProcess && AdvSimd.Arm64.IsSupported) { return typeof(SepParserAdvSimdNrwCmpOrBulkMoveMaskTzcnt); }
            if (Vector256.IsHardwareAccelerated) { return typeof(SepParserVector256NrwCmpExtMsbTzcnt); }
            if (Vector128.IsHardwareAccelerated) { return typeof(SepParserVector128NrwCmpExtMsbTzcnt); }
            if (Vector64.IsHardwareAccelerated) { return typeof(SepParserVector64NrwCmpExtMsbTzcnt); }
            return typeof(SepParserIndexOfAny);
        }
    }

    [TestMethod]
    public void SepParserTest_Selection()
    {
        var accelerated = SepParserFactory.CreateAcceleratedParsers().First().Value;
        Assert.AreEqual(accelerated.GetType(), SepParserFactory.GetBest(string.Empty).GetType());
        Assert.AreEqual(accelerated.GetType(), SepParserFactory.GetBest("UnavailableParser").GetType());
        foreach (var (name, parser) in SepParserFactory.CreateAvailableParsers())
        {
            Assert.AreEqual(parser.GetType(), SepParserFactory.GetBest(name).GetType());
        }
    }

    [TestMethod]
    public void SepParserTest_AcceleratedParsers()
    {
        var factories = SepParserFactory.CreateAcceleratedParsers();
        Assert.IsNotEmpty(factories);
    }

    [TestMethod]
    public void SepParserTest_AvailableParsers()
    {
        var factories = SepParserFactory.CreateAvailableParsers();
        Assert.IsNotEmpty(factories);
        Assert.AreEqual(Environment.Is64BitProcess && Avx512BW.IsSupported,
            factories.ContainsKey(nameof(SepParserAvx512To2x256To512CmpOrMoveMaskTzcnt)));
    }


    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_Properties(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        Assert.IsGreaterThanOrEqualTo(0, parser.PaddingLength);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_Sequence(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;

        _state._charsDataEnd = FillChars(new(Enumerable.Range(0, 256).Select(i => (char)i).ToArray()));
        _state._parsingLineNumber = 3;

        parser.ParseColEnds(_state, new SepParserOptions(Sep.Default));

        // No assert, test is mainly for debugging SIMD code easily
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColInfos_Sequence(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;

        _stateUnescape._charsDataEnd = FillChars(new(Enumerable.Range(0, 256).Select(i => (char)i).ToArray()));
        _stateUnescape._parsingLineNumber = 3;

        parser.ParseColInfos(_stateUnescape, new SepParserOptions(Sep.Default));

        // No assert, test is mainly for debugging SIMD code easily
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_Short(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;

        var charsEnd = FillChars("ˉ_;___;ˉˉ\n");
        _state._charsDataEnd = charsEnd;
        _state._parsingLineNumber = 3;

        parser.ParseColEnds(_state, new SepParserOptions(Sep.Default));

        var expected = new int[] { 2, 6, 9 };
        Assert.AreEqual(1, _state._parsedRowsCount);
        var row = _state._parsedRows[0];
        AreEqual(expected, _colEndsOrColInfos, 0, row.ColCount);
        Assert.AreEqual(charsEnd, _state._charsParseStart);
        Assert.AreEqual(4, _state._parsingLineNumber);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_FullWidthQuoteMask(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        var width = IntPtr.Size * 8;
        // Enter the all-quotes block with quoteCount == 1 and no separators.
        var charsEnd = FillChars("\"" + new string('a', width - 1) + new string('"', width + 1) + "\n");
        AssertParserOutput(parser, charsStart: 0, charsEnd,
            [new([charsEnd - 1], charsEnd, RowLineEndingOffset: 1, LineNumber: 4)]);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_Long(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;

        var charsEnd = FillChars(";ˉ;ˉ\n\rˉ\";\";ˉˉ#ˉˉˉˉˉ\rˉˉˉˉ\nˉˉ\r\nˉ;ˉˉ\";\r\n\"ˉˉ,ˉ;ˉ.ˉ;ˉ\nˉˉ\rˉ");
        var expectedSet = new Expected[]
        {
            new([0, 2, 4,], NextStart : 5, RowLineEndingOffset: 1, 4),
            new([5,], NextStart : 6, RowLineEndingOffset: 1, 5),
            new([10, 19], NextStart : 20, RowLineEndingOffset: 1, 6),
            new([24], NextStart : 25, RowLineEndingOffset: 1, 7),
            new([27], NextStart : 30, RowLineEndingOffset: 2, 8),
            new([30, 42, 46, 48], NextStart : 49, RowLineEndingOffset: 1, 10),
            new([51], NextStart : 52, RowLineEndingOffset: 1, 11),
            //new(Array.Empty<int>(), charsEnd, RowLineEndingOffset: 0, 11),
        };
        AssertParserOutput(parser, charsStart: 0, charsEnd, expectedSet);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_Long_SeparatorsOnly(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        var charsEnd = FillChars(";ˉ;ˉ;;ˉ;ˉ;;ˉˉ#ˉˉˉˉˉ;ˉˉˉˉ;ˉˉ;;ˉ;ˉ" + "ˉ;ˉˉˉ;ˉˉ,ˉ;ˉ.ˉ;ˉ;ˉˉˉ;");
        var expectedSet = new Expected[]
        {
            new([0, 2, 4, 5, 7, 9, 10, 19, 24, 27, 28, 30, 33, 37, 42, 46, 48, 52], charsEnd, RowLineEndingOffset: 0, 3),
        };
        AssertParserOutput(parser, charsStart: 0, charsEnd, expectedSet);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_Long_At_ParseStart(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        var charsEnd = FillChars(";ˉ;ˉ\n\rˉ\"ˉ\";ˉˉ#ˉˉˉˉˉ\rˉˉˉˉ\nˉˉ\r\nˉ;ˉ" + "ˉ\"ˉˉˉ\"ˉˉ,ˉ;ˉ.ˉ;ˉ\nˉˉˉ\r");
        var expectedSet = new Expected[]
        {
            new([10, 19], NextStart: 20, RowLineEndingOffset: 1, 4),
            new([24], NextStart: 25, RowLineEndingOffset: 1, 5),
            new([27], NextStart: 30, RowLineEndingOffset: 2, 6),
            new([30, 42, 46, 48], NextStart: 49, RowLineEndingOffset: 1, 7),
            new([52], charsEnd, RowLineEndingOffset: 1, 8),
        };
        AssertParserOutput(parser, charsStart: 7, charsEnd, expectedSet);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_Long_ColEndsAlmostFilled(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        var charsEnd = FillChars(";ˉ;ˉ\n\rˉ" + "\"ˉ\";ˉˉ#ˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉ;ˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉˉ\nˉˉ\r\nˉ;ˉ" + "ˉ\"ˉˉˉ\"ˉˉ,ˉ;ˉ.ˉ;ˉ\nˉˉˉ\r");
        var paddingOffset = (parser.PaddingLength > 0 ? parser.PaddingLength : 1);
        _state._currentRowColCount = _colEndsOrColInfos.Length - paddingOffset;
        var charsStart = 7;
        var ends = new[] { 10, 46 }.Where(i => i < (charsStart + paddingOffset)).ToArray();
        var nextStart = charsStart + paddingOffset;
        var lineEndingOffset = 0;
        var expected = new Expected(ends, nextStart, lineEndingOffset, 3 + lineEndingOffset);
        var expectedSet = new Expected[] { expected };

        var expectedOutput = new ExpectedOutput([
          new(ColEnds: [0, 10, 46, 83], LineNumberTo: 4),
            new(ColEnds: [83, 86], LineNumberTo: 5),
            new(ColEnds: [87, 89, 101, 105, 107], LineNumberTo: 6),
            new(ColEnds: [107, 111], LineNumberTo: 7),
        ], new(ColEnds: [111], LineNumberTo: 7, CharsStartIndex: 112, ColEndsStartIndex: 13, ColCount: 0));

        AssertOutput(parser, charsStart, charsEnd, expectedOutput);
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_NewLinesOnly(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        var charsEnd = _chars.Length - parser.PaddingLength;
        _chars.AsSpan(0, charsEnd).Fill('\n');
        _state._currentRowColCount = 0;
        var parsedRowsLength = _state._parsedRows.Length;

        var rowCount = Math.Min(charsEnd, parsedRowsLength);
        var charsStart = 0;
        var lineNumberOffset = 4;
        var expectedOutput = new ExpectedOutput(
            Enumerable.Range(0, rowCount)
                      .Select(i => new ExpectedParsedRow(ColEnds: [Math.Max(0, i - 1), i], i + lineNumberOffset)).ToArray(),
            new(ColEnds: [19], LineNumberTo: rowCount + lineNumberOffset - 1,
                CharsStartIndex: rowCount, ColEndsStartIndex: rowCount * 2, ColCount: 0));

        AssertOutput(parser, charsStart, charsEnd, expectedOutput);
    }

    int FillChars(string text)
    {
        text.AsSpan().CopyTo(_chars);
        return text.Length;
    }

    [TestMethod]
    [DynamicData(nameof(Parsers))]
    public void SepParserTest_ParseColEnds_DenseSeparatorsAtBlockBoundaries(object parserObject)
    {
        Contract.Assume(parserObject is not null);
        var parser = (ISepParser)parserObject;
        foreach (var separatorCount in new[] { 1, 15, 16, 17, 31, 32, 33, 63, 64, 65 })
        {
            for (var offset = 0; offset < 32; ++offset)
            {
                _chars.AsSpan().Clear();
                _colEndsOrColInfos.AsSpan().Fill(-42);
                var text = new string('a', offset) + new string(';', separatorCount) + "\r\nlast;row\n";
                var state = _state;
                state._charsDataEnd = FillChars(text);
                state._charsParseStart = offset;
                state._parsingRowCharsStartIndex = offset;
                state._parsingRowColEndsOrInfosStartIndex = 0;
                state._parsingRowColCount = 0;
                state._parsingRowQuoteCount = 0;
                state._parsingLineNumber = 3;
                state._parsedRowsCount = 0;
                _colEndsOrColInfos[0] = offset - 1;

                parser.ParseColEnds(state, new SepParserOptions(Sep.Default));

                Assert.AreEqual(2, state._parsedRowsCount);
                Assert.AreEqual(new SepRowInfo(4, separatorCount + 1), state._parsedRows[0]);
                Assert.AreEqual(new SepRowInfo(5, 2), state._parsedRows[1]);
                Assert.AreEqual(offset - 1, _colEndsOrColInfos[0]);
                for (var i = 0; i <= separatorCount; ++i)
                {
                    Assert.AreEqual(offset + i, _colEndsOrColInfos[i + 1]);
                }
                var secondRowStart = offset + separatorCount + 2;
                Assert.AreEqual(secondRowStart - 1, _colEndsOrColInfos[separatorCount + 2]);
                Assert.AreEqual(secondRowStart + 4, _colEndsOrColInfos[separatorCount + 3]);
                Assert.AreEqual(secondRowStart + 8, _colEndsOrColInfos[separatorCount + 4]);
                Assert.AreEqual(0, state._parsingRowColCount);
                Assert.AreEqual((nuint)0, state._parsingRowQuoteCount);
            }
        }
    }

    record struct Expected(int[] ColEnds, int NextStart, int RowLineEndingOffset, int LineNumber);

    record ExpectedParsedRow(int[] ColEnds, int LineNumberTo);
    record ExpectedParsingRow(int[] ColEnds, int LineNumberTo, int CharsStartIndex, int ColEndsStartIndex, int ColCount);
    record ExpectedOutput(ExpectedParsedRow[] ExpectedRows, ExpectedParsingRow ExpectedParsingRow);

    void AssertParserOutput(ISepParser parser, int charsStart, int charsEnd, Expected[] expectedSet)
    {
        var s = _state;
        s._charsParseStart = charsStart;
        s._charsDataEnd = charsEnd;
        s._parsingLineNumber = 3;

        parser.ParseColEnds(s, new SepParserOptions(Sep.Default));

        TraceParseState(s);

        if (expectedSet.Length > 0 && expectedSet[0].RowLineEndingOffset > 0)
        {
            Assert.AreEqual(expectedSet.Length, s._parsedRowsCount, nameof(s._parsedRowsCount));
        }

        var colEndsFrom = 0;
        for (var rowIndex = 0; rowIndex < s._parsedRowsCount; rowIndex++)
        {
            var (expected, expectedNextStart, expectedRowLineEndingOffset, expectedLineNumber) = expectedSet[rowIndex];
            if (expectedRowLineEndingOffset > 0)
            {
                var rowInfo = s._parsedRows[rowIndex];
                Assert.AreEqual(expected.Length, rowInfo.ColCount, nameof(rowInfo.ColCount));
                Assert.AreEqual(expectedLineNumber, rowInfo.LineNumberTo, nameof(rowInfo.LineNumberTo));
                AreEqual(expected, _colEndsOrColInfos, colEndsFrom, colEndsFrom + rowInfo.ColCount);
                colEndsFrom += rowInfo.ColCount + 1;

                var nextStart = _colEndsOrColInfos[colEndsFrom] + expectedRowLineEndingOffset;

                Assert.AreEqual(expectedNextStart, nextStart, "nextStart");
            }
            else
            {
                AreEqual(expected, _colEndsOrColInfos, colEndsFrom, colEndsFrom + s._parsingRowColCount);
            }
        }
    }

    void AssertOutput(ISepParser parser, int charsStart, int charsEnd, ExpectedOutput expectedOutput)
    {
        var s = _state;
        s._charsParseStart = charsStart;
        s._charsDataEnd = charsEnd;
        s._parsingLineNumber = 3;

        parser.ParseColEnds(s, new SepParserOptions(Sep.Default));

        TraceParseState(s);

        Assert.AreEqual(expectedOutput.ExpectedRows.Length, s._parsedRowsCount, nameof(s._parsedRowsCount));
        var colEndsFrom = 0;
        for (var rowIndex = 0; rowIndex < s._parsedRowsCount; rowIndex++)
        {
            var expected = expectedOutput.ExpectedRows[rowIndex];
            var actual = s._parsedRows[rowIndex];
            var actualColEndsCount = actual.ColCount + 1;

            Assert.AreEqual(expected.ColEnds.Length, actualColEndsCount, nameof(actualColEndsCount));
            Assert.AreEqual(expected.LineNumberTo, actual.LineNumberTo, nameof(actual.LineNumberTo));
            AreEqual(expected.ColEnds, _colEndsOrColInfos[colEndsFrom..(colEndsFrom + actualColEndsCount)]);

            colEndsFrom += actualColEndsCount;
        }
        var expectedParsingRow = expectedOutput.ExpectedParsingRow;
        Assert.AreEqual(expectedParsingRow.ColEnds.Length, s._parsingRowColCount + 1, nameof(s._parsingRowColCount));
        Assert.AreEqual(expectedParsingRow.LineNumberTo, s._parsingLineNumber, nameof(s._parsingLineNumber));
        Assert.AreEqual(expectedParsingRow.CharsStartIndex, s._parsingRowCharsStartIndex, nameof(s._parsingRowCharsStartIndex));
        Assert.AreEqual(expectedParsingRow.ColEndsStartIndex, s._parsingRowColEndsOrInfosStartIndex, nameof(s._parsingRowColEndsOrInfosStartIndex));
        Assert.AreEqual(expectedParsingRow.ColCount, s._parsingRowColCount, nameof(s._parsingRowColCount));
    }

    [Conditional("SEPREADERTRACE")]
    void TraceParseState(SepReaderState s)
    {
        var sb = new StringBuilder();
        var indent = "        ";
        sb.AppendLine($"{indent}var expectedOutput = new {nameof(ExpectedOutput)}(new {nameof(ExpectedParsedRow)}[] {{");
        var colEndsFrom = 0;
        for (var rowIndex = 0; rowIndex < s._parsedRowsCount; rowIndex++)
        {
            var rowInfo = s._parsedRows[rowIndex];
            var colEnds = _colEndsOrColInfos.AsSpan().Slice(colEndsFrom, rowInfo.ColCount + 1);
            sb.AppendLine($"{indent}  new({nameof(ExpectedParsedRow.ColEnds)}: new[]{{ {string.Join(", ", colEnds.ToArray())} }}, {nameof(ExpectedParsedRow.LineNumberTo)}: {rowInfo.LineNumberTo}),");
            colEndsFrom += rowInfo.ColCount + 1;
        }
        var colEndsParsing = _colEndsOrColInfos.AsSpan().Slice(colEndsFrom, s._parsingRowColCount + 1);
        sb.AppendLine($"{indent}}}, new({nameof(ExpectedParsingRow.ColEnds)}: new[]{{ {string.Join(", ", colEndsParsing.ToArray())} }}, {nameof(ExpectedParsingRow.LineNumberTo)}: {s._parsingLineNumber}, {nameof(ExpectedParsingRow.CharsStartIndex)}: {s._parsingRowCharsStartIndex}, {nameof(ExpectedParsingRow.ColEndsStartIndex)}: {s._parsingRowColEndsOrInfosStartIndex}, {nameof(ExpectedParsingRow.ColCount)}: {s._parsingRowColCount}));");
        Trace.WriteLine(sb.ToString());
    }

    static void AreEqual(ReadOnlySpan<int> expected, int[] actual, int actualFrom, int actualTo)
    {
        // "+ 1" in since col ends are added one ahead, since [0] reserved for row start/first col start
        AreEqual(expected, actual.AsSpan().Slice(actualFrom + 1, actualTo - actualFrom));
    }

    static void AreEqual(ReadOnlySpan<int> expected, ReadOnlySpan<int> actual)
    {
        Assert.AreEqual(expected.Length, actual.Length, nameof(actual.Length));
        for (var i = 0; i < expected.Length; i++)
        {
            var e = expected[i];
            var a = actual[i];
            Assert.AreEqual(e, a, $"{i:D2}: {e} != {a}");
        }
    }
}
