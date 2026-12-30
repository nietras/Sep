using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace nietras.SeparatedValues.Test;

[TestClass]
public class SepUnescapeTest
{
    // Should always be an even count since all quotes have to be paired
    // First char must always be quote since that is checked outside this scope
    public static IEnumerable<object[]> UnescapeData =>
    [
        ["\"\"", ""],
        ["\"\"\"\"", "\""],
        ["\"\"\"\"\"\"", "\"\""],
        ["\"a\"", "a"],
        ["\"a\"\"a\"", "a\"a"],
        ["\"a\"\"a\"\"a\"", "a\"a\"a"],
        ["\"æ\"\"日本語\"", "æ\"日本語"],
        ["\"a\"a\"a\"", "aa\"a"],
        ["\"\" ", " "],
        ["\"a\" ", "a "],
        ["\"a\"\"\"a", "a\"a"],
        ["\"a\"\"\"a\"", "a\"a\""],
        ["\"\"a\"", "a\""],
        ["\"a\"a\"", "aa\""],
        ["\"\"a\"a\"\"", "a\"a\""],
        ["\"\"\"", "\""],
    ];

    [TestMethod]
    [DynamicData(nameof(UnescapeData))]
    public void SepUnescapeTest_UnescapeInPlace(string chars, string expected)
    {
        Contract.Assume(chars != null);
        // Ensure copies of the original since UnescapeInPlace modifies in place
        var src = new string(chars);
        var dst = new string(chars);

        var unescapedLength = SepUnescape.UnescapeInPlace(
            ref MemoryMarshal.GetReference<char>(dst),
            dst.Length);

        var actual = new string(dst.AsSpan(0, unescapedLength));
        Assert.AreEqual(expected, actual, src);
        Assert.AreEqual(src, chars);
    }

    [TestMethod]
    [DynamicData(nameof(UnescapeData))]
    public void SepUnescapeTest_UnescapeInPlace_Utf8(string chars, string expected)
    {
        var bytes = Encoding.UTF8.GetBytes(chars);
        var length = SepUnescape.UnescapeInPlace(ref bytes[0], bytes.Length);
        Assert.IsTrue(bytes.AsSpan(0, length).SequenceEqual(Encoding.UTF8.GetBytes(expected)), chars);
    }

    [TestMethod]
    public void SepUnescapeTest_TrimUnescapeInPlace_Utf8()
    {
        var bytes = "  \"  æ\"\"日本語  \"  ;next"u8.ToArray();
        var end = bytes.AsSpan().IndexOf((byte)';') - 2;
        var length = SepUnescape.TrimUnescapeInPlace(ref bytes[0], 3, end);
        Assert.IsTrue(bytes.AsSpan(0, length).SequenceEqual("æ\"日本語"u8));
        Assert.IsTrue(bytes.AsSpan(end).SequenceEqual("  ;next"u8));
    }

    [TestMethod]
    public void SepUnescapeTest_UnescapeInPlaceRefs_Empty()
    {
        Assert.AreEqual(0, SepUnescape.UnescapeInPlaceRefs(
            ref MemoryMarshal.GetReference(Span<char>.Empty), 0));
    }

    [TestMethod]
    public void SepUnescapeTest_UnescapeInPlaceRefs_DoesNotOverwriteFollowingChars()
    {
        char[] chars = ['"', '"', 'X', 'Y'];
        var length = SepUnescape.UnescapeInPlaceRefs(ref chars[0], 2);
        Assert.AreEqual(0, length);
        Assert.AreEqual("\"\"XY", new string(chars));
    }
}
