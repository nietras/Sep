using System;
using System.Buffers;
#if NET9_0_OR_GREATER
using System.Collections.Generic;
#endif
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
#if NET9_0_OR_GREATER
#endif

namespace nietras.SeparatedValues;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class SepReader : SepReaderState
#if NET9_0_OR_GREATER
    , IEnumerable<SepReader.Row>
    , IEnumerator<SepReader.Row>
    , IAsyncEnumerable<SepReader.Row>
#endif
{
    internal readonly record struct Info(object Source, Func<Info, string> DebuggerDisplay);
    internal string DebuggerDisplay => _info.DebuggerDisplay(_info);

    const string TraceCondition = "SEPREADERTRACE";
    const string AssertCondition = "SEPREADERASSERT";

    readonly Info _info;
    readonly TextReader _reader;
    internal readonly SepCreateToString _createToString;
    readonly bool _leaveOpen;
    readonly bool _disableQuotesParsing;
    internal readonly bool _continueOnCapturedContext;
    // Scalar storage lets the CLR use existing object padding.
    // Zero means separator detection is pending; configured line endings are non-zero.
    uint _parserOptionsBytes;

    readonly int _charsMinimumFreeLengthBesidesPadding;

    internal SepReader(Info info, in SepReaderOptions options,
        TextReader reader, bool leaveOpen)
        : base(colUnquoteUnescape: options.Unescape, trim: options.Trim)
    {
        _info = info;
        _reader = reader;
        _leaveOpen = leaveOpen;
        _cultureInfo = options.CultureInfo;
        _createToString = options.CreateToString;
        _disableQuotesParsing = options.DisableQuotesParsing;
        _continueOnCapturedContext = options.AsyncContinueOnCapturedContext;
        _arrayPool = new();

        _fastFloatInfinityAliasGroupSeparatorOrZero = options.DisableFastFloat
            ? '\0'
            : GetFastFloatInfinityAliasGroupSeparator(_cultureInfo);
        _fastFloatDecimalSeparatorOrZero = options.DisableFastFloat
            ? '\0'
            : GetFastFloatDecimalSeparator(_cultureInfo);
        if (_fastFloatDecimalSeparatorOrZero != '\0')
        {
            var groupSeparator = _cultureInfo!.NumberFormat.NumberGroupSeparator;
            _fastFloatGroupSeparatorOrZero = groupSeparator.Length == 1 ? groupSeparator[0] : '\0';
        }
        int? maybeReaderLengthEstimate = TryGetTextReaderLength(_reader, out var longReaderLength)
            // TextReader length can be greater than int.MaxValue so have to
            // constrain it to avoid overflow.
            ? (int)Math.Min(longReaderLength, int.MaxValue) : null;

        if (options.Sep.HasValue)
        {
            var sep = options.Sep.Value;
            _parserOptionsBytes = new SepParserOptions(sep, _disableQuotesParsing).Bytes;
        }

        var paddingLength = SepParserFactory.BestPaddingLength;
        var initialBufferLength = Math.Max(options.InitialBufferLength, paddingLength);
        var bufferLength = maybeReaderLengthEstimate.HasValue
            ? ((maybeReaderLengthEstimate.Value < initialBufferLength)
               ? (maybeReaderLengthEstimate.Value + paddingLength) : initialBufferLength)
            : initialBufferLength;

        _chars = ArrayPool<char>.Shared.Rent(bufferLength);
        // Free space excludes padding and needs two chars for reading with CR/LF lookahead.
        _charsMinimumFreeLengthBesidesPadding = Math.Max(_chars.Length / 2 - paddingLength, 2);
        _colEndsOrColInfos = ArrayPool<int>.Shared.Rent(Math.Max(ColEndsInitialLength, paddingLength * 2));
    }

    public bool IsEmpty { get; private set; }
    public SepSpec Spec => new(new(SepParserOptions.GetSeparator(_parserOptionsBytes)), _cultureInfo, _continueOnCapturedContext);
    public bool HasHeader { get => _hasHeader; private set => _hasHeader = value; }
    public bool HasRows { get; private set; }
    public SepReaderHeader Header => _header;

    internal int CharsLength => _chars.Length;

    public Row Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(this);
    }

    public SepReader GetEnumerator() => this;
#if NET9_0_OR_GREATER
    IEnumerator<Row> IEnumerable<Row>.GetEnumerator() => this;
    // Legacy not supported
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => throw new NotSupportedException();
    object System.Collections.IEnumerator.Current => throw new NotSupportedException();
    void System.Collections.IEnumerator.Reset() => throw new NotSupportedException();

    // Async
    IAsyncEnumerator<Row> IAsyncEnumerable<Row>.GetAsyncEnumerator(CancellationToken cancellationToken) =>
        GetAsyncEnumerator(cancellationToken);
#endif
    public AsyncEnumerator GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
        new(this, cancellationToken);

    public readonly struct AsyncEnumerator
#if NET9_0_OR_GREATER
        // Interface requires .NET 9 for allows ref struct
        : IAsyncEnumerator<Row>
#endif
    {
        readonly SepReader _reader;
        readonly CancellationToken _cancellationToken;

        internal AsyncEnumerator(SepReader reader, CancellationToken cancellationToken)
        {
            _reader = reader;
            _cancellationToken = cancellationToken;
        }

        public Row Current => _reader.Current;

        public ValueTask<bool> MoveNextAsync() => _reader.MoveNextAsync(_cancellationToken);

        public ValueTask DisposeAsync()
        {
            // No Async dispose since TextReader has none
            _reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }

    public string ToString(int index) => ToStringDefault(index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool HasParsedRows() => _parsedRowIndex < _parsedRowsCount;

    void CheckColInfosCapacityMaybeDouble(int paddingLength)
    {
        // Potential end is current parsing end plus maximum col infos for next parse loop
        var parsingRowColInfosEnd = _parsingRowColEndsOrInfosStartIndex + _parsingRowColCount;
        var colInfosPotentialEnd = parsingRowColInfosEnd + paddingLength + ColEndsOrInfosExtraEndCount;
        var colInfosLength = GetColInfosLength();
        if (colInfosLength < colInfosPotentialEnd)
        {
            DoubleColInfosCapacityCopyState();
        }
    }

    void DoubleColInfosCapacityCopyState()
    {
        var previousColEnds = _colEndsOrColInfos;
        _colEndsOrColInfos = ArrayPool<int>.Shared.Rent(_colEndsOrColInfos.Length * 2);

        var factor = GetIntegersPerColInfo();
        A.Assert(factor > 0);
        // + 1 since one more for start col
        var lengthInIntegers = (_parsingRowColEndsOrInfosStartIndex + _parsingRowColCount + 1) * factor;

        var previousColEndsSpan = previousColEnds.AsSpan().Slice(0, lengthInIntegers);
        var newColEndsSpan = _colEndsOrColInfos.AsSpan().Slice(0, lengthInIntegers);
        previousColEndsSpan.CopyTo(newColEndsSpan);
        ArrayPool<int>.Shared.Return(previousColEnds);
    }

    static bool TryGetTextReaderLength(TextReader reader, out long length)
    {
        // utf8 bytes can only get shorter when converted to characters so
        // if we can determine an underlying stream length, then we can
        // allocate a smaller buffer.
        if (reader is StreamReader sr && sr.CurrentEncoding.CodePage == Encoding.UTF8.CodePage)
        {
            var s = sr.BaseStream;
            if (s.CanSeek)
            {
                length = s.Length;
                return true;
            }
        }
        length = default;
        return false;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    void TryDetectSeparatorInitializeParser(bool nothingLeftToRead)
    {
        // Detect separator if parser options are not initialized.
        var validChars = _chars.AsSpan(0, _charsDataEnd);
        var maybeSep = SepReaderExtensions.DetectSep(validChars, nothingLeftToRead, _disableQuotesParsing);
        if (maybeSep.HasValue)
        {
            var sep = maybeSep.Value;
            _parserOptionsBytes = new SepParserOptions(sep, _disableQuotesParsing).Bytes;
        }
    }

    static char GetFastFloatDecimalSeparator(CultureInfo? culture)
    {
        // A null or mutable provider can change after the reader is created.
        if (culture is null || culture.GetType() != typeof(CultureInfo) || !culture.IsReadOnly)
        {
            return '\0';
        }
        var format = culture.NumberFormat;
        var decimalSeparator = format.NumberDecimalSeparator;
        var groupSeparator = format.NumberGroupSeparator;
        if (!format.IsReadOnly || format.PositiveSign != "+" || format.NegativeSign != "-" ||
            decimalSeparator.Length != 1 || groupSeparator.Length > 1)
        {
            return '\0';
        }
        var separator = decimalSeparator[0];
        if (separator == '\0' || char.IsWhiteSpace(separator) || IsFastFloatSyntax(separator) ||
            (groupSeparator.Length == 1 && (groupSeparator[0] == separator || IsFastFloatSyntax(groupSeparator[0]))))
        {
            return '\0';
        }
        return separator;
    }
    static char GetFastFloatInfinityAliasGroupSeparator(CultureInfo? culture)
    {
        var format = culture?.NumberFormat ?? CultureInfo.InvariantCulture.NumberFormat;
        var decimalSeparator = format.NumberDecimalSeparator;
        var groupSeparator = format.NumberGroupSeparator;
        if (decimalSeparator.Length != 1 || decimalSeparator[0] == '\0' ||
            groupSeparator.Length != 1 || groupSeparator[0] == '\0')
        {
            return '\0';
        }

        // The former Sep/csFastFloat caller skipped fast parsing when the token contained the group separator.
        return groupSeparator[0];
    }
    static bool IsFastFloatSyntax(char c) => (uint)(c - '0') <= 9 || c is '+' or '-' or 'e' or 'E';

    [ExcludeFromCodeCoverage]
    [Conditional(TraceCondition), Conditional(AssertCondition)]
    void CheckPoint(string name, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0)
    {
        TraceState(name, filePath, lineNumber);
        AssertState(name, filePath, lineNumber);
    }

    [ExcludeFromCodeCoverage]
    [Conditional(TraceCondition)]
    void TraceState(string name, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0)
    {
        T.WriteLine($"{filePath}({lineNumber}): {name}");
        T.WriteLine($"{nameof(_chars),-10}:{_chars.Length,5} [{0,4},{_charsDataEnd,4}] ({_charsParseStart,2}) '{FormatValidChars()}'");
        if (_colUnquoteUnescape == 0)
        {
            var colEnds = GetColsEntireSpanAs<int>();
            T.WriteLine($"{nameof(colEnds),-10}:{colEnds.Length,5} [{0,4},{_currentRowColCount,4}] {string.Join(',', colEnds[0..Math.Min(_currentRowColCount, colEnds.Length)].ToArray())}");
        }
        else
        {
            var colInfos = GetColsEntireSpanAs<SepColInfo>();
            T.WriteLine($"{nameof(colInfos),-10}:{colInfos.Length,5} [{0,4},{_currentRowColCount,4}] {string.Join(',', colInfos[0..Math.Min(_currentRowColCount, colInfos.Length)].ToArray())}");
        }

        [ExcludeFromCodeCoverage]
        Span<char> FormatValidChars()
        {
            return _charsDataEnd > 0 && _charsDataEnd < _chars.Length
                ? _chars.AsSpan(0, _charsDataEnd)
                : default;
        }
    }

    [ExcludeFromCodeCoverage]
    [Conditional(AssertCondition)]
    void AssertState(string name, [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0)
    {
        A.Assert(_chars.Length > 0, $"{name}", filePath, lineNumber);
        A.Assert(0 <= _charsDataEnd && _charsDataEnd <= _chars.Length, $"{name}", filePath, lineNumber);
        A.Assert(0 <= _parsingRowCharsStartIndex && _parsingRowCharsStartIndex <= _charsDataEnd, $"{name}", filePath, lineNumber);
        A.Assert((_parsingRowColEndsOrInfosStartIndex + _parsingRowColCount + 1) * GetIntegersPerColInfo() <= _colEndsOrColInfos.Length);

        if (_colUnquoteUnescape == 0)
        {
            var colEnds = GetColsEntireSpanAs<int>();
            A.Assert(colEnds.Length > 0, $"{name}", filePath, lineNumber);
            A.Assert(-1 <= _currentRowColCount && _currentRowColCount <= colEnds.Length, $"{name}", filePath, lineNumber);
            for (var i = 0; i < _currentRowColCount; i++)
            {
                var colEnd = colEnds[i];
                // colEnds are one before, so first may be before data starts
                colEnd += i == 0 ? 1 : 0;
                A.Assert(_parsingRowCharsStartIndex <= colEnd && colEnd < _charsDataEnd, $"{name}", filePath, lineNumber);
            }
        }
        else
        {
            var colInfos = GetColsEntireSpanAs<SepColInfo>();
            A.Assert(colInfos.Length > 0, $"{name}", filePath, lineNumber);
            A.Assert(-1 <= _currentRowColCount && _currentRowColCount <= colInfos.Length, $"{name}", filePath, lineNumber);
            for (var i = 0; i < _currentRowColCount; i++)
            {
                var (colEnd, _) = colInfos[i];
                // colEnds are one before, so first may be before data starts
                colEnd += i == 0 ? 1 : 0;
                A.Assert(_parsingRowCharsStartIndex <= colEnd && colEnd < _charsDataEnd, $"{name}", filePath, lineNumber);
                if (i > 0)
                {
                    var colStart = colInfos[i - 1].ColEnd + 1;
                    var colLength = colEnd - colStart;
                    A.Assert(0 <= colLength && colLength < 1024 * 1024, $"ColIndex {i} Start {colStart} End {colEnd} Length {colLength}");
                }
            }
        }
        if (_colNameCache != null)
        {
            A.Assert(_colNameCache.Length >= 0, $"{name}", filePath, lineNumber);
            A.Assert(0 <= _cacheIndex && _cacheIndex <= _colNameCache.Length, $"{name}", filePath, lineNumber);
        }
    }

    internal override void DisposeManaged()
    {
        if (!_leaveOpen) { _reader.Dispose(); }
        base.DisposeManaged();
    }
}
