#if NET10_0_OR_GREATER
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace nietras.SeparatedValues.Test;

public partial class SepParseMaskTest
{
    [TestMethod]
    public void SepParseMaskTest_ParseSeparatorsMaskCompressed()
    {
        if (!Avx512Vbmi2.IsSupported)
        {
            Assert.Inconclusive("AVX-512 VBMI2 is required.");
        }

        Span<ushort> separators = stackalloc ushort[32];
        Span<int> colEnds = stackalloc int[35];
        for (uint mask = 1; mask <= ushort.MaxValue; ++mask)
        {
            AssertCompressedMask(mask, separators, colEnds);
            AssertCompressedMask(mask << 16, separators, colEnds);
        }
        for (var count = 17; count <= 32; ++count)
        {
            AssertCompressedMask(uint.MaxValue >> (32 - count), separators, colEnds);
            AssertCompressedMask(uint.MaxValue << (32 - count), separators, colEnds);
        }
        AssertCompressedMask(0xAAAA_AAAA, separators, colEnds);
        AssertCompressedMask(0x5555_5555, separators, colEnds);
        var random = new Random(23768213);
        for (var i = 0; i < 4096; ++i)
        {
            var mask = (uint)random.NextInt64(1, (long)uint.MaxValue + 1);
            AssertCompressedMask(mask, separators, colEnds);
        }
    }

    static void AssertCompressedMask(uint mask, Span<ushort> separators, Span<int> colEnds)
    {
        for (var i = 0; i < separators.Length; ++i)
        {
            separators[i] = (mask & (1u << i)) != 0 ? ushort.MaxValue : (ushort)0;
        }
        colEnds.Fill(-42);
        ref var start = ref colEnds[1];
        ref var end = ref SepParseMask.ParseSeparatorsMaskCompressed(
            Vector512.LoadUnsafe(ref separators[0]), mask, CharsIndexOffset, ref start);
        var count = (int)Unsafe.ByteOffset(ref start, ref end) / sizeof(int);
        Assert.AreEqual(BitOperations.PopCount(mask), count);
        var actualIndex = 2;
        for (var i = 0; i < separators.Length; ++i)
        {
            if ((mask & (1u << i)) != 0)
            {
                Assert.AreEqual(CharsIndexOffset + i, colEnds[actualIndex++]);
            }
        }
        Assert.AreEqual(-42, colEnds[0]);
        Assert.AreEqual(-42, colEnds[1]);
        Assert.AreEqual(-42, colEnds[34]);
    }
}
#endif
