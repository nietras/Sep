using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace nietras.SeparatedValues.Test;

[TestClass]
public class SepToStringTest
{
    [TestMethod]
    public void SepToStringTest_Direct()
    {
        var create = SepToString.Direct;
        using var pool0 = create(null, colCount: 1);
        using var pool1 = create(SepReaderHeader.Empty, colCount: 1);

        var chars = new char[] { 'a' };
        var str0 = pool0.ToString(chars, colIndex: 0);
        var str1 = pool0.ToString(chars, colIndex: 0);

        Assert.AreSame(SepToString.Direct, create);
        Assert.AreSame(pool1, pool0);
        Assert.AreNotSame(str1, str0);
    }

    [TestMethod]
    public void SepToStringTest_OnePool()
    {
        var create = SepToString.OnePool();
        using var pool0 = create(null, colCount: 1);
        using var pool1 = create(SepReaderHeader.Empty, colCount: 1);

        var chars = new char[] { 'a' };
        var str00 = pool0.ToString(chars, colIndex: 0);
        var str01 = pool0.ToString(chars, colIndex: 0);
        var str10 = pool1.ToString(chars, colIndex: 1);

        Assert.AreNotSame(pool1, pool0);
        Assert.AreSame(str01, str00);
        Assert.AreNotSame(str10, str00);
    }

    [TestMethod]
    public void SepToStringTest_PoolPerCol()
    {
        var create = SepToString.PoolPerCol();
        var header = new SepReaderHeader("A", ["A"], StringComparer.Ordinal);
        using var pool0 = create(header, colCount: 1);
        using var pool1 = create(null, colCount: 1);

        var chars = new char[] { 'a' };
        var str00 = pool0.ToString(chars, colIndex: 0);
        var str01 = pool0.ToString(chars, colIndex: 0);
        var str02 = pool0.ToString(chars, colIndex: 1);
        var str10 = pool1.ToString(chars, colIndex: 0);
        var str11 = pool1.ToString(chars, colIndex: 0);

        Assert.AreNotSame(pool1, pool0);
        Assert.AreSame(str01, str00);
        Assert.AreNotSame(str02, str00);
        Assert.AreNotSame(str10, str00);
        Assert.AreSame(str11, str10);
    }

    [TestMethod]
    public void SepToStringTest_PoolPerColThreadSafe()
    {
        var create = SepToString.PoolPerColThreadSafe();
        var header = new SepReaderHeader("A", ["A"], StringComparer.Ordinal);
        using var pool0 = create(header, colCount: 1);
        using var pool1 = create(null, colCount: 1);

        var chars = new char[] { 'a' };
        var str00 = pool0.ToString(chars, colIndex: 0);
        var str01 = pool0.ToString(chars, colIndex: 0);
        var str02 = pool0.ToString(chars, colIndex: 1);
        var str10 = pool1.ToString(chars, colIndex: 0);
        var str11 = pool1.ToString(chars, colIndex: 0);

        Assert.AreNotSame(pool1, pool0);
        Assert.AreSame(str01, str00);
        Assert.AreNotSame(str02, str00);
        Assert.AreNotSame(str10, str00);
        Assert.AreSame(str11, str10);
    }

    [TestMethod]
    public void SepToStringTest_PoolPerColThreadSafeFixedCapacity()
    {
        var create = SepToString.PoolPerColThreadSafeFixedCapacity();
        var header = new SepReaderHeader("A", ["A"], StringComparer.Ordinal);
        using var pool0 = create(header, colCount: 1);
        using var pool1 = create(null, colCount: 1);

        var chars = new char[] { 'a' };
        var str00 = pool0.ToString(chars, colIndex: 0);
        var str01 = pool0.ToString(chars, colIndex: 0);
        var str02 = pool0.ToString(chars, colIndex: 1);
        var str10 = pool1.ToString(chars, colIndex: 0);
        var str11 = pool1.ToString(chars, colIndex: 0);

        Assert.AreNotSame(pool1, pool0);
        Assert.AreSame(str01, str00);
        Assert.AreNotSame(str02, str00);
        Assert.AreNotSame(str10, str00);
        Assert.AreSame(str11, str10);
    }

    public static IEnumerable<TestDataRow<SepCreateToString>> PerColFactories =>
    [
        new(SepToString.PoolPerCol()) { DisplayName = nameof(SepToString.PoolPerCol) },
        new(SepToString.PoolPerColThreadSafe()) { DisplayName = nameof(SepToString.PoolPerColThreadSafe) },
        new(SepToString.PoolPerColThreadSafeFixedCapacity()) { DisplayName = nameof(SepToString.PoolPerColThreadSafeFixedCapacity) },
    ];

    [TestMethod]
    [DynamicData(nameof(PerColFactories))]
    public void SepToStringTest_PoolPerCol_NegativeColIndex(SepCreateToString create)
    {
        ArgumentNullException.ThrowIfNull(create);
        // An empty array makes the unchecked -1 load read zero, not a forged nonzero reference.
        using var pool = create(null, colCount: 0);

        Assert.AreEqual("a", pool.ToString("a", colIndex: -1));
    }
}
