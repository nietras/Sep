using System;
using System.Runtime.CompilerServices;

namespace nietras.SeparatedValues;

static class SepAscii<TChar> where TChar : unmanaged
{
    internal static TChar Quote => FromByte(SepDefaults.QuoteByte);
    internal static TChar Space => FromByte((byte)SepDefaults.Space);

    // Keep ASCII constants as immediate operands even on older JITs.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static TChar FromByte(byte value)
    {
        if (typeof(TChar) == typeof(byte)) { return Unsafe.BitCast<byte, TChar>(value); }
        if (typeof(TChar) == typeof(char)) { return Unsafe.BitCast<char, TChar>((char)value); }
        throw new NotSupportedException();
    }
}
