using System;
using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace nietras.SeparatedValues;

readonly record struct SepRowInfo(int LineNumberTo, int ColCount);

[EditorBrowsable(EditorBrowsableState.Never)]
public closed class SepReaderState<TChar> : IDisposable
    where TChar : unmanaged, IEquatable<TChar>
{
    // Bound temporary join storage to 8 KiB on the stack; larger selections use the reader's pool.
    internal const int StackallocColRangesMaxLength = 1024;

    internal SepReaderHeader _header = null!;
    internal bool _hasHeader;
    internal CultureInfo? _cultureInfo;
    internal TChar _fastFloatDecimalSeparatorOrZero;
    internal TChar _fastFloatGroupSeparatorOrZero;
    internal TChar _fastFloatInfinityAliasGroupSeparatorOrZero;

    internal TChar[] _chars = Array.Empty<TChar>();
    internal int _charsDataEnd = 0;
    internal int _charsParseStart = 0;

    internal int _parsingLineNumber = 1;
    internal int _parsingRowCharsStartIndex = 0;
    internal int _parsingRowColEndsOrInfosStartIndex = 0;
    internal int _parsingRowColCount = 0;
    internal nuint _parsingRowQuoteCount = 0;

    internal uint _colUnquoteUnescape => _colSpanFlags & UnescapeFlag;
    internal readonly uint _colSpanFlags = 0;
    internal const uint UnescapeFlag = 0b001;
    internal const uint TrimOuterFlag = 0b010;
    internal const uint TrimAfterUnescapeFlag = 0b100;
    internal int _colCountExpected = -1;
#if DEBUG
    internal const int ColEndsInitialLength = 128;
#else
    internal const int ColEndsInitialLength = 8 * 1024;
#endif
    // One entry for the first column end/start and one for the next row start.
    internal const int ColEndsOrInfosExtraEndCount = 2;
    // Entries store previous-end followed by one end/info per column for each
    // parsed row, plus the current partially parsed row.
    internal int[] _colEndsOrColInfos = Array.Empty<int>();

#if DEBUG
    internal const int ParsedRowsLength = 3;
#else
    internal const int ParsedRowsLength = 512;
#endif
    internal SepRowInfo[] _parsedRows = ArrayPool<SepRowInfo>.Shared.Rent(ParsedRowsLength);
    internal int _parsedRowsCount = 0;
    internal int _parsedRowIndex = 0;

    // Intentional no-previous-row sentinel: advancing adds count + 1, so the
    // first offset stays zero and therefore must be minus one before a row.
    internal int _currentRowColCount = -1;
    internal int _currentRowColEndsOrInfosOffset = 0;
    internal int _currentRowLineNumberFrom = 1;
    internal int _currentRowLineNumberTo = 1;

    internal int _rowIndex = -1;

#pragma warning disable CA2213 // Disposable fields should be disposed
    internal SepArrayPoolAccessIndexed _arrayPool = null!;
#pragma warning restore CA2213 // Disposable fields should be disposed
    internal (string colName, int colIndex)[] _colNameCache = [];
    internal int _cacheIndex = 0;

    internal SepReaderState(bool colUnquoteUnescape = false, SepTrim trim = SepTrim.None)
    {
        _colSpanFlags = colUnquoteUnescape ? UnescapeFlag : 0u;
        _colSpanFlags |= ((trim & SepTrim.Outer) != 0u ? TrimOuterFlag : 0u);
        _colSpanFlags |= (colUnquoteUnescape && ((trim & SepTrim.AfterUnescape) != 0u))
                         ? TrimAfterUnescapeFlag : 0u;
    }

    internal SepReaderState(SepReaderState<TChar> other)
    {
        _colSpanFlags = other._colSpanFlags;
        _header = other._header;
        _hasHeader = other._hasHeader;
        _cultureInfo = other._cultureInfo;
        _fastFloatDecimalSeparatorOrZero = other._fastFloatDecimalSeparatorOrZero;
        _fastFloatGroupSeparatorOrZero = other._fastFloatGroupSeparatorOrZero;
        _fastFloatInfinityAliasGroupSeparatorOrZero = other._fastFloatInfinityAliasGroupSeparatorOrZero;

        _colEndsOrColInfos = ArrayPool<int>.Shared.Rent(other._colEndsOrColInfos.Length);
        _colCountExpected = other._colCountExpected;
        _arrayPool = new();
    }

    internal void SwapParsedRowsToCore(SepReaderState<TChar> other)
    {
        A.Assert((_rowIndex == 0 && _hasHeader && _parsedRowIndex == 1) || _parsedRowIndex == 0);
        A.Assert(_parsedRowIndex <= _parsedRowsCount);

        other._rowIndex = _rowIndex;
        other._parsedRowIndex = _parsedRowIndex;
        other._parsedRowsCount = _parsedRowsCount;
        other._currentRowColCount = _currentRowColCount;
        other._currentRowColEndsOrInfosOffset = _currentRowColEndsOrInfosOffset;
        other._currentRowLineNumberFrom = _currentRowLineNumberFrom;
        other._currentRowLineNumberTo = _currentRowLineNumberTo;
        other._parsingLineNumber = _parsingLineNumber;
        other._charsDataEnd = _charsDataEnd;
        other._charsParseStart = _charsParseStart;
        other._parsingRowCharsStartIndex = _parsingRowCharsStartIndex;
        other._parsingRowColEndsOrInfosStartIndex = _parsingRowColEndsOrInfosStartIndex;
        other._parsingRowColCount = _parsingRowColCount;
        other._parsingRowQuoteCount = _parsingRowQuoteCount;

        (other._chars, _chars) = (_chars, other._chars);
        (other._colEndsOrColInfos, _colEndsOrColInfos) = (_colEndsOrColInfos, other._colEndsOrColInfos);
        (other._parsedRows, _parsedRows) = (_parsedRows, other._parsedRows);

        EnsureArrayFromPoolHasMinimumLength(ref _chars, other._chars.Length);
        EnsureArrayFromPoolHasMinimumLength(ref _colEndsOrColInfos, other._colEndsOrColInfos.Length);
        EnsureArrayFromPoolHasMinimumLength(ref _parsedRows, other._parsedRows.Length);

        Array.Copy(other._chars, _parsingRowCharsStartIndex, _chars, _parsingRowCharsStartIndex,
            _charsDataEnd - _parsingRowCharsStartIndex);
        var intsPerColInfo = GetIntegersPerColInfo();
        var colInfosStart = _parsingRowColEndsOrInfosStartIndex * intsPerColInfo;
        var colInfosCount = (_parsingRowColCount + 1) * intsPerColInfo;
        Array.Copy(other._colEndsOrColInfos, colInfosStart, _colEndsOrColInfos, colInfosStart, colInfosCount);

        _rowIndex += _parsedRowsCount - _parsedRowIndex;
        _parsedRowIndex = 0;
        _parsedRowsCount = 0;
    }

    internal static void EnsureArrayFromPoolHasMinimumLength<T>(ref T[] array, int minimumLength)
    {
        if (minimumLength > array.Length)
        {
            var newArray = ArrayPool<T>.Shared.Rent(minimumLength);
            if (array.Length > 0) { ArrayPool<T>.Shared.Return(array); }
            array = newArray;
        }
#if DEBUG
        Array.Clear(array);
#endif
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool HasParsedRows() => _parsedRowIndex < _parsedRowsCount;

    internal void MovePartialRowToStart(int paddingLength)
    {
        if (_parsingRowCharsStartIndex > 0)
        {
            var offset = _chars.MoveDataToStart(ref _parsingRowCharsStartIndex, ref _charsDataEnd, paddingLength);

            // Adjust parse start
            A.Assert(_charsParseStart >= offset);
            _charsParseStart -= offset;

            A.Assert((_parsingRowColEndsOrInfosStartIndex + _parsingRowColCount + 1) * GetIntegersPerColInfo() <= _colEndsOrColInfos.Length);

            // Adjust found current row col infos, note includes col count since +1
            if (_colUnquoteUnescape == 0)
            {
                ref var colEndsRef = ref GetColsRefAs<int>();
                for (var i = 0; i <= _parsingRowColCount; i++)
                {
                    ref var colEnd = ref Unsafe.Add(ref colEndsRef, i + _parsingRowColEndsOrInfosStartIndex);
                    colEnd -= offset;
                }
            }
            else
            {
                ref var colInfosRef = ref GetColsRefAs<SepColInfo>();
                for (var i = 0; i <= _parsingRowColCount; i++)
                {
                    ref var colInfo = ref Unsafe.Add(ref colInfosRef, i + _parsingRowColEndsOrInfosStartIndex);
                    colInfo.ColEnd -= offset;
                }
            }
        }
        if (_parsingRowColEndsOrInfosStartIndex > 0)
        {
            var intsPerColInfo = GetIntegersPerColInfo();
            var colInfosSpan = _colEndsOrColInfos.AsSpan();
            var length = (_parsingRowColCount + 1) * intsPerColInfo;
            var source = colInfosSpan.Slice(_parsingRowColEndsOrInfosStartIndex * intsPerColInfo, length);
            var destination = colInfosSpan.Slice(0, length);
            source.CopyTo(destination);
            _parsingRowColEndsOrInfosStartIndex = 0;
        }

        // Ensure start conditions
        _colEndsOrColInfos[0] = -1;
        if (_colUnquoteUnescape != 0)
        {
            // QuoteCount initialize hack
            _colEndsOrColInfos[1] = 0;
        }

        // Reset
#if DEBUG
        _colEndsOrColInfos.AsSpan().Slice((_parsingRowColEndsOrInfosStartIndex + _parsingRowColCount) * GetIntegersPerColInfo() + GetIntegersPerColInfo()).Fill(-42);
#endif
    }

    internal void FinishLastRow()
    {
        ++_parsingRowColCount;
        var colInfoIndex = _parsingRowColEndsOrInfosStartIndex + _parsingRowColCount;
        if (_colUnquoteUnescape == 0)
        {
            _colEndsOrColInfos[colInfoIndex] = _charsDataEnd;
        }
        else
        {
            var quoteCount = (int)_parsingRowQuoteCount;
            Unsafe.Add(ref GetColsRefAs<SepColInfo>(), colInfoIndex) =
                new(_charsDataEnd, quoteCount);
        }
        ++_parsingLineNumber;
        _parsedRows[_parsedRowsCount] = new(_parsingLineNumber, _parsingRowColCount);
        ++_parsedRowsCount;

        _parsingRowColCount = 0;
        _parsingRowColEndsOrInfosStartIndex = colInfoIndex + 1;
        _parsingRowCharsStartIndex = _charsDataEnd;
    }

    internal void CheckColInfosCapacityMaybeDouble(int paddingLength)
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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool MoveNextAlreadyParsed()
    {
        if (_parsedRowIndex < _parsedRowsCount)
        {
            _cacheIndex = 0;
            _arrayPool.Reset();
            ++_rowIndex;

            ref readonly var info = ref _parsedRows[_parsedRowIndex];
            var colCount = info.ColCount;
            _currentRowColEndsOrInfosOffset += _currentRowColCount + 1;
            _currentRowColCount = colCount;
            _currentRowLineNumberFrom = _currentRowLineNumberTo;
            _currentRowLineNumberTo = info.LineNumberTo;

            ++_parsedRowIndex;
            if (_colCountExpected >= 0 && colCount != _colCountExpected)
            {
                ThrowInvalidDataExceptionColCountMismatch(_colCountExpected);
            }
            return true;
        }
        return false;
    }

    internal abstract void ThrowInvalidDataExceptionColCountMismatch(int colCountExpected);

    internal (int start, int end) RowStartEnd()
    {
        if (_currentRowColCount > 0)
        {
            if (_colUnquoteUnescape == 0)
            {
                var colEnds = _colEndsOrColInfos;
                var start = colEnds[_currentRowColEndsOrInfosOffset] + 1;
                var end = colEnds[_currentRowColEndsOrInfosOffset + _currentRowColCount];
                return new(start, end);
            }
            else
            {
                ref var colInfos = ref Unsafe.As<int, SepColInfo>(ref MemoryMarshal.GetArrayDataReference(_colEndsOrColInfos));
                colInfos = ref Unsafe.Add(ref colInfos, _currentRowColEndsOrInfosOffset);
                var start = colInfos.ColEnd + 1;
                var end = Unsafe.Add(ref colInfos, _currentRowColCount).ColEnd;
                return new(start, end);
            }
        }
        return default;
    }

    internal ReadOnlySpan<TChar> RowSpan()
    {
        var (start, end) = RowStartEnd();
        return new(_chars, start, end - start);
    }

    internal int GetCachedColIndex(string colName)
    {
        if (!TryGetCachedColIndex(colName, out var colIndex))
        { SepThrow.KeyNotFoundException_ColNameNotFound(colName); }
        return colIndex;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool TryGetCachedColIndex(string colName, out int colIndex)
    {
        var colNameCache = _colNameCache;
        var currentCacheIndex = _cacheIndex;
        if ((uint)currentCacheIndex < (uint)colNameCache.Length)
        {
            ref var cached = ref Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(colNameCache), currentCacheIndex);
            if (ReferenceEquals(colName, cached.colName))
            {
                ++_cacheIndex;
                colIndex = cached.colIndex;
                return colIndex >= 0;
            }
        }
        return TryGetCachedColIndexSlow(colName, out colIndex);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    bool TryGetCachedColIndexSlow(string colName, out int colIndex)
    {
        var found = _header.TryIndexOf(colName, out var cacheColumnIndex);
        cacheColumnIndex = found ? cacheColumnIndex : -1;
        var colNameCache = _colNameCache;
        if (colNameCache.Length == 0 && _header.ColCount > 0)
        {
            colNameCache = ArrayPool<(string colName, int colIndex)>.Shared.Rent(_header.ColCount);
            Array.Clear(colNameCache);
            _colNameCache = colNameCache;
        }
        var currentCacheIndex = _cacheIndex;
        if ((uint)currentCacheIndex < (uint)colNameCache.Length)
        {
            Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(colNameCache), currentCacheIndex) = (colName, cacheColumnIndex);
            ++_cacheIndex;
        }
        colIndex = cacheColumnIndex;
        return found;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal ReadOnlySpan<TChar> GetColSpan(int index)
    {
        if ((uint)index >= (uint)_currentRowColCount) { SepThrow.IndexOutOfRangeException(); }
        A.Assert(_currentRowColEndsOrInfosOffset >= 0);
        index += _currentRowColEndsOrInfosOffset;
        if (_colSpanFlags == 0)
        {
            var colEnds = _colEndsOrColInfos;
            var colStart = colEnds[index] + 1;
            var colEnd = colEnds[index + 1];

            A.Assert(colStart >= 0);
            A.Assert(colEnd < _chars.Length);
            A.Assert(colEnd >= colStart);

            ref var colRef = ref Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(_chars), colStart);
            return MemoryMarshal.CreateReadOnlySpan(ref colRef, colEnd - colStart);
        }
        return GetColSpanProcessed(index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    ReadOnlySpan<TChar> GetColSpanProcessed(int index)
    {
        if (_colSpanFlags != UnescapeFlag) { return GetColSpanTrimmed(index); }

        ref var colInfos = ref GetColsRefAs<SepColInfo>();
        var colStart = Unsafe.Add(ref colInfos, index).ColEnd + 1;
        ref var colInfo = ref Unsafe.Add(ref colInfos, index + 1);
        var (colEnd, quoteCount) = colInfo;
        A.Assert(colStart >= 0 && colStart <= colEnd && colEnd < _chars.Length);

        var length = colEnd - colStart;
        ref var col = ref Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(_chars), colStart);
        var quote = SepAscii<TChar>.Quote;
        if (quoteCount == 0 || (quoteCount > 0 && !col.Equals(quote)))
        {
            return MemoryMarshal.CreateReadOnlySpan(ref col, length);
        }
        if (quoteCount == 2 && Unsafe.Add(ref col, length - 1).Equals(quote))
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref col, 1), length - 2);
        }
        if (quoteCount < 0)
        {
            return MemoryMarshal.CreateReadOnlySpan(ref col, ~quoteCount);
        }
        length = SepUnescape.UnescapeInPlace(ref col, length);
        colInfo.QuoteCount = ~length;
        return MemoryMarshal.CreateReadOnlySpan(ref col, length);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    ReadOnlySpan<TChar> GetColSpanTrimmed(int index)
    {
        if (_colSpanFlags == TrimOuterFlag)
        {
            var colEnds = _colEndsOrColInfos;
            var start = colEnds[index] + 1;
            var end = colEnds[index + 1];
            A.Assert(start >= 0 && start <= end && end < _chars.Length);

            ref var chars = ref MemoryMarshal.GetArrayDataReference(_chars);
            TrimSpace(ref chars, ref start, ref end);
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref chars, start), end - start);
        }

        A.Assert((_colSpanFlags & UnescapeFlag) != 0);
        ref var colInfos = ref GetColsRefAs<SepColInfo>();
        var colStart = Unsafe.Add(ref colInfos, index).ColEnd + 1;
        ref var colInfo = ref Unsafe.Add(ref colInfos, index + 1);
        var (colEnd, quoteCount) = colInfo;
        A.Assert(colStart >= 0 && colStart <= colEnd && colEnd < _chars.Length);

        ref var col = ref Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(_chars), colStart);
        if (quoteCount < 0)
        {
            return MemoryMarshal.CreateReadOnlySpan(ref col, ~quoteCount);
        }

        var from = 0;
        var to = colEnd - colStart;
        if ((_colSpanFlags & TrimOuterFlag) != 0)
        {
            TrimSpace(ref col, ref from, ref to);
        }
        var trimAfter = (_colSpanFlags & TrimAfterUnescapeFlag) != 0;
        var quote = SepAscii<TChar>.Quote;
        if (from < to && Unsafe.Add(ref col, from).Equals(quote))
        {
            ++from;
            if (quoteCount == 2 && Unsafe.Add(ref col, to - 1).Equals(quote))
            {
                --to;
            }
            else
            {
                var length = trimAfter
                    ? SepUnescape.TrimUnescapeInPlace(ref col, from, to)
                    : SepUnescape.UnescapeInPlace(ref col, from, to);
                colInfo.QuoteCount = ~length;
                return MemoryMarshal.CreateReadOnlySpan(ref col, length);
            }
        }
        if (trimAfter) { TrimSpace(ref col, ref from, ref to); }
        return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref col, from), to - from);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void TrimSpace(ref TChar chars, ref int start, ref int end)
    {
        var space = SepAscii<TChar>.Space;
        while (start < end && Unsafe.Add(ref chars, start).Equals(space)) { ++start; }
        while (end > start && Unsafe.Add(ref chars, end - 1).Equals(space)) { --end; }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal SepRange GetColRange(int index)
    {
        if ((uint)index >= (uint)_currentRowColCount) { SepThrow.IndexOutOfRangeException(); }
        A.Assert(_currentRowColEndsOrInfosOffset >= 0);
        if (_colSpanFlags == 0)
        {
            index += _currentRowColEndsOrInfosOffset;
            var colEnds = _colEndsOrColInfos;
            var colStart = colEnds[index] + 1;
            var colEnd = colEnds[index + 1];
            A.Assert(colStart >= 0);
            A.Assert(colEnd < _chars.Length);
            A.Assert(colEnd >= colStart);
            return new(colStart, colEnd - colStart);
        }
        return GetColSpanRange(index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal SepRange GetColSpanRange(int index)
    {
        var colSpan = GetColSpan(index);
        var byteOffset = Unsafe.ByteOffset(ref MemoryMarshal.GetArrayDataReference(_chars),
                                           ref MemoryMarshal.GetReference(colSpan));
        // Keep the explicit char shift: division has produced inferior JIT code here.
        var colStart = typeof(TChar) == typeof(char) ? (int)(byteOffset >> 1) : (int)byteOffset;
        return new(colStart, colSpan.Length);
    }

    #region Join
    [SkipLocalsInit]
    internal ReadOnlySpan<TChar> Join(ReadOnlySpan<int> colIndices, scoped ReadOnlySpan<TChar> separator)
    {
        var length = colIndices.Length;
        if (length == 0) { return []; }
        if (length == 1) { return GetColSpan(colIndices[0]); }
        Span<SepRange> colRanges = length <= StackallocColRangesMaxLength ?
            stackalloc SepRange[length] : _arrayPool.RentUniqueArrayAsSpan<SepRange>(length);
        GetColRanges(colIndices, colRanges);
        return Join(colRanges, separator);
    }

    internal void GetColRanges(ReadOnlySpan<int> colIndices, Span<SepRange> colRanges)
    {
        A.Assert(colIndices.Length == colRanges.Length);
        for (var i = 0; i < colIndices.Length; i++)
        {
            colRanges[i] = GetColRange(colIndices[i]);
        }
    }

    [SkipLocalsInit]
    internal ReadOnlySpan<TChar> Join(int colStart, int colCount, scoped ReadOnlySpan<TChar> separator)
    {
        if (colCount == 0) { return []; }
        if (colCount == 1) { return GetColSpan(colStart); }
        Span<SepRange> colRanges = colCount <= StackallocColRangesMaxLength ?
            stackalloc SepRange[colCount] : _arrayPool.RentUniqueArrayAsSpan<SepRange>(colCount);
        GetColRanges(colStart, colRanges);
        return Join(colRanges, separator);
    }

    internal void GetColRanges(int colStart, Span<SepRange> colRanges)
    {
        for (var i = 0; i < colRanges.Length; i++)
        {
            colRanges[i] = GetColRange(colStart + i);
        }
    }

    ReadOnlySpan<TChar> Join(scoped Span<SepRange> colRanges, scoped ReadOnlySpan<TChar> separator)
    {
        var totalLength = JoinTotalLength(colRanges, separator.Length);
        var join = _arrayPool.RentUniqueArrayAsSpan<TChar>(totalLength);
        Join(_chars.AsSpan(), colRanges, separator, join);
        return join;
    }

    internal static void Join(ReadOnlySpan<TChar> chars,
        ReadOnlySpan<SepRange> colRanges, ReadOnlySpan<TChar> separator,
        Span<TChar> join)
    {
        var separatorLength = separator.Length;
        var spanIndex = 0;
        for (var i = 0; i < colRanges.Length; i++)
        {
            var colRange = colRanges[i];
            var colSpan = chars.Slice(colRange.Start, colRange.Length);
            colSpan.CopyTo(join.Slice(spanIndex));
            spanIndex += colSpan.Length;
            if (i < colRanges.Length - 1)
            {
                separator.CopyTo(join.Slice(spanIndex));
                spanIndex += separatorLength;
            }
        }
        A.Assert(spanIndex == join.Length);
    }

    internal static int JoinTotalLength(ReadOnlySpan<SepRange> colRanges, int separatorLength)
    {
        var totalLength = 0;
        for (var i = 0; i < colRanges.Length; i++)
        {
            totalLength += colRanges[i].Length;
        }
        totalLength += separatorLength * (colRanges.Length - 1);
        return totalLength;
    }
    #endregion

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryParseFastFloat<T>(ReadOnlySpan<TChar> span, TChar decimalSeparator,
        out T value)
    {
        var decimalSeparatorChar = ToChar(decimalSeparator);
        if (decimalSeparatorChar != '\0')
        {
            if (typeof(T) == typeof(float) &&
                SepFastFloat.TryParseSingle<TChar>(span, out var f, decimalSeparatorChar,
                    allowSpecial: false, allowLeadingWhitespace: true, allowInfinityAlias: false))
            {
                value = Unsafe.As<float, T>(ref f);
                return true;
            }
            if (typeof(T) == typeof(double) &&
                SepFastFloat.TryParseDouble<TChar>(span, out var d, decimalSeparatorChar,
                    allowSpecial: false, allowLeadingWhitespace: true, allowInfinityAlias: false))
            {
                value = Unsafe.As<double, T>(ref d);
                return true;
            }
        }
        value = default!;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryParseFastFloatInfinityAlias<T>(ReadOnlySpan<TChar> span,
        TChar infinityAliasGroupSeparator, out T value)
    {
        if ((uint)(span.Length - 3) <= 1 &&
            ToChar(infinityAliasGroupSeparator) != '\0' && !span.Contains(infinityAliasGroupSeparator))
        {
            if (typeof(T) == typeof(float) &&
                SepFastFloat.TryParseInfinityAlias<TChar, float>(span, out var f))
            {
                value = Unsafe.As<float, T>(ref f);
                return true;
            }
            if (typeof(T) == typeof(double) &&
                SepFastFloat.TryParseInfinityAlias<TChar, double>(span, out var d))
            {
                value = Unsafe.As<double, T>(ref d);
                return true;
            }
        }
        value = default!;
        return false;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool TryParseGroupedFastFloat<T>(ReadOnlySpan<TChar> span,
        TChar decimalSeparator, TChar groupSeparator, out T value)
    {
        var decimalSeparatorChar = ToChar(decimalSeparator);
        var groupSeparatorChar = ToChar(groupSeparator);
        if (typeof(T) == typeof(float) &&
            SepFastFloat.TryParseGrouped<TChar, float>(span, decimalSeparatorChar, groupSeparatorChar, out var f))
        {
            value = Unsafe.As<float, T>(ref f);
            return true;
        }
        if (typeof(T) == typeof(double) &&
            SepFastFloat.TryParseGrouped<TChar, double>(span, decimalSeparatorChar, groupSeparatorChar, out var d))
        {
            value = Unsafe.As<double, T>(ref d);
            return true;
        }
        value = default!;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static char ToChar(TChar value) =>
        Unsafe.SizeOf<TChar>() == sizeof(byte)
            ? (char)Unsafe.As<TChar, byte>(ref value)
            : Unsafe.As<TChar, char>(ref value);

    [ExcludeFromCodeCoverage]
    internal Span<T> GetColsEntireSpanAs<T>() where T : unmanaged =>
        MemoryMarshal.CreateSpan(ref GetColsRefAs<T>(), GetColInfosLength<T>());
    [ExcludeFromCodeCoverage]
    internal int GetColInfosLength<T>() where T : unmanaged =>
        _colEndsOrColInfos.Length / (Unsafe.SizeOf<T>() / sizeof(int));

    internal int GetColInfosLength() =>
        _colEndsOrColInfos.Length / GetIntegersPerColInfo();

    internal int GetIntegersPerColInfo() =>
        _colUnquoteUnescape == 0 ? 1 : Unsafe.SizeOf<SepColInfo>() / sizeof(int);

    internal ref T GetColsRefAs<T>() where T : unmanaged
    {
        A.Assert(Unsafe.SizeOf<T>() % sizeof(int) == 0);
        ref var colEndsOrColInfosRef = ref MemoryMarshal.GetArrayDataReference(_colEndsOrColInfos);
        return ref Unsafe.As<int, T>(ref colEndsOrColInfosRef);
    }

    internal virtual void DisposeManaged()
    {
        ArrayPool<TChar>.Shared.Return(_chars);
        ArrayPool<int>.Shared.Return(_colEndsOrColInfos);
        ArrayPool<SepRowInfo>.Shared.Return(_parsedRows);
        if (_colNameCache.Length > 0)
        {
            var colNameCache = _colNameCache;
            _colNameCache = [];
            _cacheIndex = 0;
            ArrayPool<(string colName, int colIndex)>.Shared.Return(colNameCache, clearArray: true);
        }
        _arrayPool.Dispose();
    }

    bool _disposed;
#pragma warning disable CA1063
    void Dispose(bool disposing)
#pragma warning restore CA1063
    {
        if (!_disposed)
        {
            if (disposing) { DisposeManaged(); }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
