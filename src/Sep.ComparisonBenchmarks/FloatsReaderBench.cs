using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using CsvHelper;
using Sylvan.Data.Csv;
using T = nietras.SeparatedValues.ComparisonBenchmarks.FloatsTestData;

namespace nietras.SeparatedValues.ComparisonBenchmarks;

[HideColumns("InvocationCount")]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory, BenchmarkLogicalGroupRule.ByParams)]
public abstract class FloatsReaderBench
{
    const int FloatsCount = 20;
    readonly ReaderSpec[] _readers;

    protected FloatsReaderBench(string scope, int lineCount)
    {
        Scope = scope;
        Rows = lineCount;
        _readers =
        [
            ReaderSpec.FromString("String", new(() => T.GenerateText(Rows, FloatsCount))),
            //ReaderSpec.FromBytes("Stream", new(() => T.GenerateBytes(Rows, FloatsCount))),
        ];
        Reader = _readers.First();
    }

    [ParamsSource(nameof(ScopeParams))] // Attributes for params is challenging 👇
    public string Scope { get; set; }
    public IEnumerable<string> ScopeParams() => [Scope];

    [ParamsSource(nameof(Readers))]
    public ReaderSpec Reader { get; set; }
    public IEnumerable<ReaderSpec> Readers() => _readers;

    [ParamsSource(nameof(RowsParams))] // Attributes for params is challenging 👇
    public int Rows { get; set; }
    public IEnumerable<int> RowsParams() => [Rows];

    protected static CsvReaderOptions CsvHelperOptions(bool hasHeader) => new()
    {
        HasHeader = hasHeader,
        Separator = Sep.Default.Separator,
        FormatProvider = CultureInfo.InvariantCulture,
#if USE_STRING_POOLING
        // Row and Cols enable pooling; Floats uses the default.
        PoolStrings = !hasHeader,
#endif
    };

    [GlobalSetup]
    public void ValidateInput()
    {
        using var sepReader = Sep.Reader(o => o with { HasHeader = false }).From(Reader.CreateReader());
        using var csvReader = CsvReader.Create(Reader.CreateReader(), CsvHelperOptions(hasHeader: false));
        var rowCount = 0;
        while (sepReader.MoveNext())
        {
            if (!csvReader.Read())
            {
                throw new InvalidOperationException($"CsvHelper ended before Sep at row {rowCount}.");
            }
            var row = sepReader.Current;
            if (row.ColCount != FloatsCount * 2 || csvReader.FieldCount != row.ColCount)
            {
                throw new InvalidOperationException(
                    $"Incorrect field count at row {rowCount}: Sep={row.ColCount}, CsvHelper={csvReader.FieldCount}, expected={FloatsCount * 2}.");
            }
            if (rowCount < 2)
            {
                for (var i = 0; i < row.ColCount; i++)
                {
                    if (!row[i].Span.SequenceEqual(csvReader.GetString(i).AsSpan()))
                    {
                        throw new InvalidOperationException($"Field mismatch at row {rowCount}, column {i}.");
                    }
                }
            }
            ++rowCount;
        }
        if (csvReader.Read())
        {
            throw new InvalidOperationException($"CsvHelper has additional rows after {rowCount}.");
        }
        // The writer emits a header only when there is at least one data row.
        var expectedRowCount = Rows > 0 ? Rows + 1 : 0;
        if (rowCount != expectedRowCount)
        {
            throw new InvalidOperationException($"Incorrect row count: expected {expectedRowCount}, got {rowCount}.");
        }
    }
}

[BenchmarkCategory("0_Row")]
public class RowFloatsReaderBench : FloatsReaderBench
{
#if DEBUG
    const int DefaultLineCount = 10_000;
#else
    const int DefaultLineCount = 25_000;
#endif

    public RowFloatsReaderBench() : base("Row", DefaultLineCount) { }

    delegate string SpanToString(ReadOnlySpan<char> chars);

    [Benchmark(Baseline = true)]
    public void Sep______()
    {
        using var reader = Sep.Reader(o => o with { HasHeader = false })
                              .From(Reader.CreateReader());
        foreach (var row in reader)
        { }
    }

#if !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public void Sylvan___()
    {
        using var reader = Reader.CreateReader();
        var options = new CsvDataReaderOptions
        {
            HasHeaders = false,
        };
        var buffer = ArrayPool<char>.Shared.Rent(32 * 1024);
        try
        {
            using var csvReader = Sylvan.Data.Csv.CsvDataReader.Create(reader, buffer, options);
            while (csvReader.Read())
            {
            }
        }
        finally { ArrayPool<char>.Shared.Return(buffer); }
    }

#if SEPBENCHSLOWONES && !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public void ReadLine_()
    {
        using var reader = Reader.CreateReader();
        var separator = Sep.Default.Separator;
        string? line = null;
        while ((line = reader.ReadLine()) != null)
        {
            var cols = line.Split(separator);
        }
    }

#if SEPBENCHSLOWONES && !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public void CsvHelper()
    {
        using var reader = Reader.CreateReader();

        var config = CsvHelperOptions(hasHeader: false);
        using var csvParser = CsvReader.Create(reader, config);
        while (csvParser.Read())
        {
        }
    }
}

[BenchmarkCategory("1_Cols")]
public class ColsFloatsReaderBench : FloatsReaderBench
{
#if DEBUG
    const int DefaultLineCount = 10_000;
#else
    const int DefaultLineCount = 25_000;
#endif

    public ColsFloatsReaderBench() : base("Cols", DefaultLineCount) { }

    delegate string SpanToString(ReadOnlySpan<char> chars);

    [Benchmark(Baseline = true)]
    public void Sep______()
    {
        using var reader = Sep.Reader(o => o with { HasHeader = false })
                              .From(Reader.CreateReader());
        foreach (var row in reader)
        {
            for (var i = 0; i < row.ColCount; i++)
            {
                var span = row[i].Span;
            }
        }
    }

#if !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public void Sylvan___()
    {
        using var reader = Reader.CreateReader();
        var options = new CsvDataReaderOptions
        {
            HasHeaders = false,
        };
        var buffer = ArrayPool<char>.Shared.Rent(32 * 1024);
        try
        {
            using var csvReader = Sylvan.Data.Csv.CsvDataReader.Create(reader, buffer, options);
            while (csvReader.Read())
            {
                for (var i = 0; i < csvReader.FieldCount; i++)
                {
                    var span = csvReader.GetFieldSpan(i);
                }
            }
        }
        finally { ArrayPool<char>.Shared.Return(buffer); }
    }

#if SEPBENCHSLOWONES && !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public void ReadLine_()
    {
        using var reader = Reader.CreateReader();
        var separator = Sep.Default.Separator;
        string? line = null;
        while ((line = reader.ReadLine()) != null)
        {
            var cols = line.Split(separator);
            for (var i = 0; i < cols.Length; i++)
            {
                var s = cols[i].AsSpan();
            }
        }
    }

#if SEPBENCHSLOWONES && !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public void CsvHelper()
    {
        using var reader = Reader.CreateReader();

        var config = CsvHelperOptions(hasHeader: false);
        using var csvParser = CsvReader.Create(reader, config);
        while (csvParser.Read())
        {
            for (var i = 0; i < csvParser.FieldCount; i++)
            {
                var s = csvParser[i].Span;
            }
        }
    }
}

[BenchmarkCategory("2_Floats")]
public class FloatsFloatsReaderBench : FloatsReaderBench
{
#if DEBUG
    const int DefaultLineCount = 1_000;
#else
    const int DefaultLineCount = 25_000;
#endif

    public FloatsFloatsReaderBench() : base("Floats", DefaultLineCount) { }

    delegate string SpanToString(ReadOnlySpan<char> chars);

    [Benchmark(Baseline = true)]
    public double Sep______()
    {
        using var reader = Sep.Reader().From(Reader.CreateReader());

        var groundTruthColNames = reader.Header.NamesStartingWith(T.GroundTruthColNamePrefix);
        var resultColNames = groundTruthColNames.Select(n =>
            n.Replace(T.GroundTruthColNamePrefix, T.ResultColNamePrefix, StringComparison.Ordinal))
            .ToArray();

        var sum = 0.0;
        var count = 0;
        foreach (var row in reader)
        {
            var gts = row[groundTruthColNames].Parse<float>();
            var res = row[resultColNames].Parse<float>();

            sum += MeanSquaredError(gts, res);
            ++count;
        }
        return sum / count;
    }

    [Benchmark()]
    public double Sep_MT___()
    {
        using var reader = Sep.Reader().From(Reader.CreateReader());

        var groundTruthColNames = reader.Header.NamesStartingWith(T.GroundTruthColNamePrefix);
        var resultColNames = groundTruthColNames.Select(n =>
            n.Replace(T.GroundTruthColNamePrefix, T.ResultColNamePrefix, StringComparison.Ordinal))
            .ToArray();

        return reader.ParallelEnumerate(r => MeanSquaredError(
                        r[groundTruthColNames].Parse<float>(), r[resultColNames].Parse<float>()))
                     .Average();
    }

#if !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public double Sylvan___()
    {
        using var reader = Reader.CreateReader();

        var buffer = ArrayPool<char>.Shared.Rent(32 * 1024);
        try
        {
            using var csvReader = Sylvan.Data.Csv.CsvDataReader.Create(reader, buffer);

            var groundTruthColNames = new List<string>();
            for (var i = 0; i < csvReader.FieldCount; i++)
            {
                var colName = csvReader.GetName(i);
                if (colName.StartsWith(T.GroundTruthColNamePrefix, StringComparison.Ordinal))
                {
                    groundTruthColNames.Add(colName);
                }
            }
            var resultColNames = groundTruthColNames.Select(n =>
                n.Replace(T.GroundTruthColNamePrefix, T.ResultColNamePrefix, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            var sum = 0.0;
            var count = 0;

            Span<float> gts = stackalloc float[groundTruthColNames.Count];
            Span<float> res = stackalloc float[resultColNames.Length];

            while (csvReader.Read())
            {
                for (var i = 0; i < groundTruthColNames.Count; i++)
                {
                    var colIndex = csvReader.GetOrdinal(groundTruthColNames[i]);
                    var value = csvReader.GetFloat(colIndex);
                    gts[i] = value;
                }
                for (var i = 0; i < resultColNames.Length; i++)
                {
                    var colIndex = csvReader.GetOrdinal(resultColNames[i]);
                    var value = csvReader.GetFloat(colIndex);
                    res[i] = value;
                }

                sum += MeanSquaredError(gts, res);
                ++count;
            }
            return sum / count;
        }
        finally { ArrayPool<char>.Shared.Return(buffer); }
    }

#if SEPBENCHSLOWONES && !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public double ReadLine_()
    {
        using var reader = Reader.CreateReader();
        var separator = Sep.Default.Separator;

        var line = reader.ReadLine();
        var headerCols = line!.Split(separator);
        var colNameToIndex = Enumerable.Range(0, headerCols.Length).ToDictionary(i => headerCols[i], i => i);

        var groundTruthColNames = new List<string>();
        for (var i = 0; i < headerCols.Length; i++)
        {
            var colName = headerCols[i];
            if (colName.StartsWith(T.GroundTruthColNamePrefix, StringComparison.Ordinal))
            {
                groundTruthColNames.Add(colName);
            }
        }
        var resultColNames = groundTruthColNames.Select(n =>
            n.Replace(T.GroundTruthColNamePrefix, T.ResultColNamePrefix, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var sum = 0.0;
        var count = 0;

        Span<float> gts = stackalloc float[groundTruthColNames.Count];
        Span<float> res = stackalloc float[resultColNames.Length];

        while ((line = reader.ReadLine()) != null)
        {
            var cols = line.Split(separator);
            for (var i = 0; i < groundTruthColNames.Count; i++)
            {
                var colIndex = colNameToIndex[groundTruthColNames[i]];
                var value = float.Parse(cols[colIndex]);
                gts[i] = value;
            }
            for (var i = 0; i < resultColNames.Length; i++)
            {
                var colIndex = colNameToIndex[resultColNames[i]];
                var value = float.Parse(cols[colIndex]);
                res[i] = value;
            }

            sum += MeanSquaredError(gts, res);
            ++count;
        }
        return sum / count;
    }

#if SEPBENCHSLOWONES && !SEPBENCHSEPONLY
    [Benchmark]
#endif
    public double CsvHelper()
    {
        using var reader = Reader.CreateReader();
        var configuration = CsvHelperOptions(hasHeader: true);
        using var csvParser = CsvReader.Create(reader, configuration);

        // Read header
        csvParser.ReadHeader();

        var colNameToIndex = Enumerable.Range(0, csvParser.Headers.Count).ToDictionary(i => csvParser.Headers[i], i => i);

        var groundTruthColNames = new List<string>();
        for (var i = 0; i < csvParser.Headers.Count; i++)
        {
            var colName = csvParser.Headers[i];
            if (colName.StartsWith(T.GroundTruthColNamePrefix, StringComparison.Ordinal))
            {
                groundTruthColNames.Add(colName);
            }
        }
        var resultColNames = groundTruthColNames.Select(n =>
            n.Replace(T.GroundTruthColNamePrefix, T.ResultColNamePrefix, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var sum = 0.0;
        var count = 0;

        Span<float> gts = stackalloc float[groundTruthColNames.Count];
        Span<float> res = stackalloc float[resultColNames.Length];

        while (csvParser.Read())
        {
            for (var i = 0; i < groundTruthColNames.Count; i++)
            {
                var value = csvParser[groundTruthColNames[i]].Parse<float>();
                gts[i] = value;
            }
            for (var i = 0; i < resultColNames.Length; i++)
            {
                var value = csvParser[resultColNames[i]].Parse<float>();
                res[i] = value;
            }

            sum += MeanSquaredError(gts, res);
            ++count;
        }
        return sum / count;
    }

    static float MeanSquaredError(Span<float> gts, Span<float> res)
    {
        var sumSquaredError = 0f;
        for (var i = 0; i < gts.Length; i++)
        {
            var diff = res[i] - gts[i];
            sumSquaredError += diff * diff;
        }
        return sumSquaredError / gts.Length; // Assume > 0
    }
}
