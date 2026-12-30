using System;
using System.Diagnostics.CodeAnalysis;
using static System.Runtime.CompilerServices.Unsafe;

namespace nietras.SeparatedValues;

static class SepUnescape
{
    internal static int UnescapeInPlace<TChar>(ref TChar charRef, int length)
        where TChar : unmanaged, IEquatable<TChar> =>
        UnescapeInPlace(ref charRef, 1, length);

    // Read from just past the opening quote, but always write at the original
    // column start so repeated access only needs the cached length.
    internal static int UnescapeInPlace<TChar>(ref TChar charRef, int start, int end)
        where TChar : unmanaged, IEquatable<TChar>
    {
        var quoteChar = SepAscii<TChar>.Quote;
        nint unescapedLength = 0;
        nint quoteCount = 1;
        for (var i = start; i < end; i++)
        {
            var c = Add(ref charRef, i);
            Add(ref charRef, unescapedLength) = c;
            nint quote = c.Equals(quoteChar) ? 1 : 0;
            nint notQuote = quote ^ 1;
            quoteCount += quote;
            nint increment = quoteCount & 1 | notQuote;
            unescapedLength += increment;
        }
        for (var i = unescapedLength; i < end; i++)
        {
            Add(ref charRef, i) = quoteChar;
        }
        return (int)unescapedLength;
    }

    internal static int TrimUnescapeInPlace<TChar>(ref TChar charRef, int start, int end)
        where TChar : unmanaged, IEquatable<TChar>
    {
        var space = SepAscii<TChar>.Space;
        while (start < end && Add(ref charRef, start).Equals(space)) { ++start; }
        var length = UnescapeInPlace(ref charRef, start, end);
        while (length > 0 && Add(ref charRef, length - 1).Equals(space)) { --length; }
        return length;
    }

    [ExcludeFromCodeCoverage] // Trial
    internal static int UnescapeInPlaceRefs(ref char charRef, int length)
    {
        if (length == 0) { return 0; }
        nint quoteCount = 1; // We start just past first quote
        ref var charRefStart = ref charRef;
        ref var charRefEnd = ref Add(ref charRef, length);
        ref var unescapedCharRef = ref charRef;
        charRef = ref Add(ref charRef, 1);
        for (; !AreSame(ref charRef, ref charRefEnd); charRef = ref Add(ref charRef, 1))
        {
            var c = charRef;
            unescapedCharRef = c;
            nint quote = c == SepDefaults.Quote ? 1 : 0;
            nint notQuote = quote ^ 1;
            quoteCount += quote;
            nint increment = quoteCount & 1 | notQuote;
            unescapedCharRef = ref Add(ref unescapedCharRef, increment);
        }
        var unescapedLength = ByteOffset(ref charRefStart, ref unescapedCharRef) / sizeof(char);
        for (var i = unescapedLength; i < length; i++)
        {
            Add(ref charRefStart, i) = SepDefaults.Quote;
        }
        return (int)unescapedLength;
    }

    [ExcludeFromCodeCoverage] // Trial
    internal static int UnescapeInPlaceQuoteCountBoolUNVALIDATED(ref char charRef, int length)
    {
        // After first quote
        var quoteCount = 0;
        var unescapedLength = 0;
        for (var i = 1; i < length; i++)
        {
            var c = Add(ref charRef, i);
            var quoteNumber = c == SepDefaults.Quote ? 1 : 0;
            quoteCount += quoteNumber;
            unescapedLength += (quoteCount & 1) == 0 ? 1 : 0;
            Add(ref charRef, unescapedLength) = c;
        }
        for (var i = unescapedLength; i < length; i++)
        {
            Add(ref charRef, i) = SepDefaults.Quote;
        }
        return unescapedLength;
    }

    [ExcludeFromCodeCoverage] // Trial
    internal static int UnescapeInPlaceEvenBoolUNVALIDATED(ref char charRef, int length)
    {
        // After first quote, so quote 0, hence even
        var evenQuote = false;
        var unescapedLength = 0;
        for (var i = 1; i < length; i++)
        {
            var c = Add(ref charRef, i);
            evenQuote ^= c == SepDefaults.Quote;
            unescapedLength += evenQuote ? 1 : 0;
            Add(ref charRef, unescapedLength) = c;
        }
        for (var i = unescapedLength; i < length; i++)
        {
            Add(ref charRef, i) = SepDefaults.Quote;
        }
        return unescapedLength;
    }
}
