using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
#if NET9_0_OR_GREATER
using System.IO;
#endif
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static nietras.SeparatedValues.SepReader;

namespace nietras.SeparatedValues;

// Cannot be nested due to CS0146: Circular base type dependency
[EditorBrowsable(EditorBrowsableState.Never)]
public class SepReaderState : SepReaderState<char>
{
    // To avoid `call     CORINFO_HELP_GETSHARED_NONGCSTATIC_BASE`,
    // promote cache to member here.
    readonly string[] _singleCharToString = SepStringCache.SingleCharToString;

#pragma warning disable CA2213 // Disposable fields should be disposed
    internal SepToString _toString = null!;
#pragma warning restore CA2213 // Disposable fields should be disposed
    readonly bool _ownsToString = true;
    Func<int, string>? _unsafeToStringDelegate;

    internal SepReaderState(bool colUnquoteUnescape = false, SepTrim trim = SepTrim.None)
        : base(colUnquoteUnescape, trim)
    { }

    internal SepReaderState(SepReader other)
        : base(other)
    {
        // Thread-safe converters are borrowed from the reader, which owns their lifetime.
        _ownsToString = !other._toString.IsThreadSafe;
        _toString = _ownsToString ? other._createToString(_header, _colCountExpected) : other._toString;
    }

    internal Func<int, string> UnsafeToStringDelegate => _unsafeToStringDelegate ??= ToStringDefault;

    internal void SwapParsedRowsTo(SepReaderState other)
    {
        SwapParsedRowsToCore(other);
        (other._toString, _toString) = (_toString, other._toString);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal sealed override void ThrowInvalidDataExceptionColCountMismatch(int colCountExpected)
    {
        var (rowStart, rowEnd) = RowStartEnd();
        AssertState(rowStart, rowEnd);
        var row = new string(_chars, rowStart, rowEnd - rowStart);
        SepThrow.InvalidDataException_ColCountMismatch(_currentRowColCount, _rowIndex, _currentRowLineNumberFrom, _currentRowLineNumberTo, row,
            colCountExpected, _header.ToString());

        [ExcludeFromCodeCoverage]
        void AssertState(int rowStart, int rowEnd)
        {
            A.Assert(0 <= rowStart && rowEnd <= _charsDataEnd, $"Row not within data range 0 <= {rowStart} && {rowEnd} <= {_charsDataEnd}");
            A.Assert(rowEnd >= rowStart, $"Row end before row start {rowEnd} >= {rowStart}");
        }
    }

    #region Col
    internal string ToStringDefault(int index)
    {
        var span = GetColSpan(index);
        var s = TryGetStaticallyCachedString(span);
        if (s is not null)
        {
            return s;
        }
        return _toString.ToString(span, index);
    }

    internal string ToStringDirect(int index)
    {
        var span = GetColSpan(index);
        var s = TryGetStaticallyCachedString(span);
        if (s is not null)
        {
            return s;
        }
        return new(span);
    }

    internal T Parse<T>(int index) where T : ISpanParsable<T>
    {
        // To ensure SepToString and potential string pooling used for generic
        // case, check if type is T and use normal ToString
        if (typeof(T) == typeof(string))
        {
            var s = ToStringDefault(index);
            return Unsafe.As<string, T>(ref s);
        }
        else
        {
            var span = GetColSpan(index);
            if ((typeof(T) == typeof(float) || typeof(T) == typeof(double)) &&
                (TryParseFastFloat(span, _fastFloatDecimalSeparatorOrZero, out T value) ||
                 TryParseFastFloatInfinityAlias(span, _fastFloatInfinityAliasGroupSeparatorOrZero, out value)))
            {
                return value;
            }
            if (_fastFloatGroupSeparatorOrZero != '\0' && (typeof(T) == typeof(float) || typeof(T) == typeof(double)) &&
                TryParseGroupedFastFloat(span, _fastFloatDecimalSeparatorOrZero, _fastFloatGroupSeparatorOrZero, out value))
            {
                return value;
            }
            return T.Parse(span, _cultureInfo);
        }
    }

    internal T? TryParse<T>(int index) where T : struct, ISpanParsable<T> =>
        TryParse<T>(index, out var value) ? value : null;

    internal bool TryParse<T>(int index, out T value) where T : ISpanParsable<T>
    {
        // To ensure SepToString and potential string pooling used for generic
        // case, check if type is T and use normal ToString
        if (typeof(T) == typeof(string))
        {
            var s = ToStringDefault(index);
            value = Unsafe.As<string, T>(ref s);
            return true;
        }
        else
        {
            var span = GetColSpan(index);
            if ((typeof(T) == typeof(float) || typeof(T) == typeof(double)) &&
                (TryParseFastFloat(span, _fastFloatDecimalSeparatorOrZero, out value) ||
                 TryParseFastFloatInfinityAlias(span, _fastFloatInfinityAliasGroupSeparatorOrZero, out value)))
            {
                return true;
            }
            if (_fastFloatGroupSeparatorOrZero != '\0' && (typeof(T) == typeof(float) || typeof(T) == typeof(double)) &&
                TryParseGroupedFastFloat(span, _fastFloatDecimalSeparatorOrZero, _fastFloatGroupSeparatorOrZero, out value))
            {
                return true;
            }
            return T.TryParse(span, _cultureInfo, out value!);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal string? TryGetStaticallyCachedString(ReadOnlySpan<char> span)
    {
        if (span.Length == 0) { return string.Empty; }
        if (span.Length == 1)
        {
            var c = MemoryMarshal.GetReference(span);
            if (c < _singleCharToString.Length)
            {
                return Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(_singleCharToString), c);
            }
        }
        return null;
    }
    #endregion

    #region Cols Indices
    internal string[] ToStringsArray(ReadOnlySpan<int> colIndices)
    {
        var values = new string[colIndices.Length];
        ToStrings(colIndices, values);
        return values;
    }

    internal Span<string> ToStrings(ReadOnlySpan<int> colIndices)
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<string>(colIndices.Length);
        ToStrings(colIndices, span);
        return span;
    }

    internal void ToStrings(ReadOnlySpan<int> colIndices, Span<string> span)
    {
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = ToStringDefault(colIndices[i]);
        }
    }

    internal T[] ParseToArray<T>(ReadOnlySpan<int> colIndices) where T : ISpanParsable<T>
    {
        var values = new T[colIndices.Length];
        Parse<T>(colIndices, values);
        return values;
    }

    internal Span<T> Parse<T>(ReadOnlySpan<int> colIndices) where T : ISpanParsable<T>
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<T>(colIndices.Length);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = Parse<T>(colIndices[i]);
        }
        return span;
    }

    internal void Parse<T>(ReadOnlySpan<int> colIndices, Span<T> span) where T : ISpanParsable<T>
    {
        SepCheck.CountOrLengthSameAsCols(colIndices.Length, nameof(span), span.Length);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = Parse<T>(colIndices[i]);
        }
    }

    internal Span<T?> TryParse<T>(ReadOnlySpan<int> colIndices) where T : struct, ISpanParsable<T>
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<T?>(colIndices.Length);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = TryParse<T>(colIndices[i]);
        }
        return span;
    }

    internal void TryParse<T>(ReadOnlySpan<int> colIndices, Span<T?> span) where T : struct, ISpanParsable<T>
    {
        SepCheck.CountOrLengthSameAsCols(colIndices.Length, nameof(span), span.Length);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = TryParse<T>(colIndices[i]);
        }
    }

    internal Span<T> ColsSelect<T>(ReadOnlySpan<int> colIndices, ColFunc<T> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        var length = colIndices.Length;
        var span = _arrayPool.RentUniqueArrayAsSpan<T>(length);
        for (var i = 0; i < length; i++)
        {
            span[i] = selector(new(this, colIndices[i]));
        }
        return span;
    }

    internal unsafe Span<T> ColsSelect<T>(ReadOnlySpan<int> colIndices, delegate*<Col, T> selector)
    {
        var length = colIndices.Length;
        var span = _arrayPool.RentUniqueArrayAsSpan<T>(length);
        for (var i = 0; i < length; i++)
        {
            span[i] = selector(new(this, colIndices[i]));
        }
        return span;
    }

    [SkipLocalsInit]
    internal string JoinToString(ReadOnlySpan<int> colIndices, scoped ReadOnlySpan<char> separator)
    {
        var length = colIndices.Length;
        if (length == 0) { return string.Empty; }
        if (length == 1) { return ToStringDefault(colIndices[0]); }
        Span<SepRange> colRanges = length <= StackallocColRangesMaxLength ?
            stackalloc SepRange[length] : _arrayPool.RentUniqueArrayAsSpan<SepRange>(length);
        GetColRanges(colIndices, colRanges);
        return JoinToString(colRanges, separator);
    }

#if NET9_0_OR_GREATER
    [SkipLocalsInit]
    internal string JoinPathsToString(ReadOnlySpan<int> colIndices)
    {
        var length = colIndices.Length;
        if (length == 0) { return string.Empty; }
        if (length == 1) { return ToStringDefault(colIndices[0]); }
        if (length <= 4)
        {
            Span<SepRange> colRanges = stackalloc SepRange[colIndices.Length];
            GetColRanges(colIndices, colRanges);
            return JoinPathsToString(colRanges);
        }
        else
        {
            var paths = ToStrings(colIndices);
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
            return Path.Join(paths);
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
        }
    }

    internal string CombinePathsToString(ReadOnlySpan<int> colIndices)
    {
        var length = colIndices.Length;
        if (length == 0) { return string.Empty; }
        if (length == 1) { return ToStringDefault(colIndices[0]); }
        var paths = ToStrings(colIndices);
        return Path.Combine(paths);
    }
#endif
    #endregion

    #region Cols Range
    internal string[] ToStringsArray(int colStart, int colCount)
    {
        var values = new string[colCount];
        ToStrings(colStart, values);
        return values;
    }

    internal Span<string> ToStrings(int colStart, int colCount)
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<string>(colCount);
        ToStrings(colStart, span);
        return span;
    }

    internal void ToStrings(int colStart, Span<string> span)
    {
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = ToStringDefault(i + colStart);
        }
    }

    internal T[] ParseToArray<T>(int colStart, int colCount) where T : ISpanParsable<T>
    {
        var values = new T[colCount];
        Parse<T>(colStart, colCount, values);
        return values;
    }

    internal Span<T> Parse<T>(int colStart, int colCount) where T : ISpanParsable<T>
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<T>(colCount);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = Parse<T>(i + colStart);
        }
        return span;
    }

    internal void Parse<T>(int colStart, int colCount, Span<T> span) where T : ISpanParsable<T>
    {
        SepCheck.CountOrLengthSameAsCols(colCount, nameof(span), span.Length);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = Parse<T>(i + colStart);
        }
    }

    internal Span<T?> TryParse<T>(int colStart, int colCount) where T : struct, ISpanParsable<T>
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<T?>(colCount);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = TryParse<T>(i + colStart);
        }
        return span;
    }

    internal void TryParse<T>(int colStart, int colCount, Span<T?> span) where T : struct, ISpanParsable<T>
    {
        SepCheck.CountOrLengthSameAsCols(colCount, nameof(span), span.Length);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = TryParse<T>(i + colStart);
        }
    }

    internal Span<T> ColsSelect<T>(int colStart, int colCount, ColFunc<T> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        var span = _arrayPool.RentUniqueArrayAsSpan<T>(colCount);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = selector(new(this, i + colStart));
        }
        return span;
    }

    internal unsafe Span<T> ColsSelect<T>(int colStart, int colCount, delegate*<Col, T> selector)
    {
        var span = _arrayPool.RentUniqueArrayAsSpan<T>(colCount);
        for (var i = 0; i < span.Length; i++)
        {
            span[i] = selector(new(this, i + colStart));
        }
        return span;
    }

    [SkipLocalsInit]
    internal string JoinToString(int colStart, int colCount, scoped ReadOnlySpan<char> separator)
    {
        if (colCount == 0) { return string.Empty; }
        if (colCount == 1) { return ToStringDefault(colStart); }
        Span<SepRange> colRanges = colCount <= StackallocColRangesMaxLength ?
            stackalloc SepRange[colCount] : _arrayPool.RentUniqueArrayAsSpan<SepRange>(colCount);
        GetColRanges(colStart, colRanges);
        return JoinToString(colRanges, separator);
    }


#if NET9_0_OR_GREATER
    [SkipLocalsInit]
    internal string JoinPathsToString(int colStart, int colCount)
    {
        if (colCount == 0) { return string.Empty; }
        if (colCount == 1) { return ToStringDefault(colStart); }
        if (colCount <= 4)
        {
            Span<SepRange> colRanges = stackalloc SepRange[colCount];
            GetColRanges(colStart, colRanges);
            return JoinPathsToString(colRanges);
        }
        else
        {
            var paths = ToStrings(colStart, colCount);
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
            return Path.Join(paths);
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
        }
    }
    internal string CombinePathsToString(int colStart, int colCount)
    {
        if (colCount == 0) { return string.Empty; }
        if (colCount == 1) { return ToStringDefault(colStart); }
        var paths = ToStrings(colStart, colCount);
        return Path.Combine(paths);
    }
#endif
    #endregion

    #region Join
    readonly ref struct JoinToStringState(ReadOnlySpan<SepRange> colRanges, ReadOnlySpan<char> separator)
    {
        public ReadOnlySpan<SepRange> ColRanges { get; } = colRanges;
        public ReadOnlySpan<char> Separator { get; } = separator;
    }

    string JoinToString(scoped ReadOnlySpan<SepRange> colRanges, scoped ReadOnlySpan<char> separator)
    {
        var totalLength = JoinTotalLength(colRanges, separator.Length);
#if NET9_0_OR_GREATER
        var state = new JoinToStringState(colRanges, separator);
        return string.Create(totalLength, state, (join, state) =>
        {
            Join(_chars.AsSpan(), state.ColRanges, state.Separator, join);
        });
#else
        // Intentional .NET 8 construction-only string mutation: string.Create
        // cannot accept the ref-struct state (no `allows ref struct`) before
        // .NET 9, so create uninitialized string, and get mutable span for that
        // and join into that. The writable span must not escape, and Join must
        // neither publish the string nor invoke user code. For zero length this
        // performs no writes to string.Empty. Review violations of these
        // invariants, not construction-only mutation itself.
        var s = new string('\0', totalLength);
        var join = MemoryMarshal.CreateSpan(ref MemoryMarshal.GetReference<char>(s), s.Length);
        Join(_chars.AsSpan(), colRanges, separator, join);
        return s;
#endif
    }

#if NET9_0_OR_GREATER
    string JoinPathsToString(scoped ReadOnlySpan<SepRange> colRanges)
    {
        var length = colRanges.Length;
        A.Assert(1 < length && length <= 4);

        var chars = _chars.AsSpan();
        var colSpan0 = GetSpan(chars, colRanges[0]);
        var colSpan1 = GetSpan(chars, colRanges[1]);
        if (length == 2) { return Path.Join(colSpan0, colSpan1); }
        var colSpan2 = GetSpan(chars, colRanges[2]);
        if (length == 3) { return Path.Join(colSpan0, colSpan1, colSpan2); }
        var colSpan3 = GetSpan(chars, colRanges[3]);
        return Path.Join(colSpan0, colSpan1, colSpan2, colSpan3);

        static ReadOnlySpan<char> GetSpan(ReadOnlySpan<char> chars, SepRange range) =>
            chars.Slice(range.Start, range.Length);
    }
#endif
    #endregion

    internal override void DisposeManaged()
    {
        base.DisposeManaged();
        if (_ownsToString) { _toString?.Dispose(); }
    }
}
