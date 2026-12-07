# Sep - *one of* the World's Fastest .NET CSV Parser

![.NET](https://img.shields.io/badge/net8.0%20net9.0%20net10.0%20net11.0-5C2D91?logo=.NET&labelColor=gray)
![C#](https://img.shields.io/badge/C%23-15.0-239120?labelColor=gray)
[![Build Status](https://github.com/nietras/Sep/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/nietras/Sep/actions/workflows/dotnet.yml)
[![Super-Linter](https://github.com/nietras/Sep/actions/workflows/super-linter.yml/badge.svg)](https://github.com/marketplace/actions/super-linter)
[![codecov](https://codecov.io/gh/nietras/Sep/branch/main/graph/badge.svg?token=WN56CR3X0D)](https://codecov.io/gh/nietras/Sep)
[![CodeQL](https://github.com/nietras/Sep/workflows/CodeQL/badge.svg)](https://github.com/nietras/Sep/actions?query=workflow%3ACodeQL)
[![Nuget](https://img.shields.io/nuget/v/Sep?color=purple)](https://www.nuget.org/packages/Sep/)
[![Release](https://img.shields.io/github/v/release/nietras/Sep)](https://github.com/nietras/Sep/releases/)
[![downloads](https://img.shields.io/nuget/dt/Sep)](https://www.nuget.org/packages/Sep)
![Size](https://img.shields.io/github/repo-size/nietras/Sep.svg)
[![License](https://img.shields.io/github/license/nietras/Sep)](https://github.com/nietras/Sep/blob/main/LICENSE)
[![Blog](https://img.shields.io/badge/blog-nietras.com-4993DD)](https://nietras.com)
![GitHub Repo stars](https://img.shields.io/github/stars/nietras/Sep?style=flat)

<img src="https://raw.githubusercontent.com/nietras/Sep/icon-v2/Icon.png"
     alt="Icon" align="right" width="128" hspace="2" vspace="2" />

Modern, minimal, fast, zero allocation, reading and writing of separated values
(`csv`, `tsv` etc.). Cross-platform, trimmable and AOT/NativeAOT compatible.
Featuring an opinionated API design and pragmatic implementation targeted at
machine learning use cases.

⭐ Please star this project if you like it. ⭐

**🌃  Modern** - utilizes features such as
[`Span<T>`](https://learn.microsoft.com/en-us/archive/msdn-magazine/2018/january/csharp-all-about-span-exploring-a-new-net-mainstay),
[Generic Math](https://devblogs.microsoft.com/dotnet/dotnet-7-generic-math/)
([`ISpanParsable<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.ispanparsable-1)/
[`ISpanFormattable`](https://learn.microsoft.com/en-us/dotnet/api/system.ispanformattable)),
[`ref struct`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct),
[`ArrayPool<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.arraypool-1)
and similar from [.NET 7+ and C#
11+](https://nietras.com/2022/11/26/dotnet-and-csharp-versions/) for a modern
and highly efficient implementation.

**🔎 Minimal** - a succinct yet expressive API with few options and no hidden
changes to input or output. What you read/write is what you get. E.g. by default
there is no "automatic" escaping/unescaping of quotes or trimming of spaces. To
enable this see [SepReaderOptions](#sepreaderoptions) and
[Unescaping](#unescaping) and [Trimming](#trimming). See
[SepWriterOptions](#sepwriteroptions) for [Escaping](#escaping).

**🚀 Fast** - blazing fast with both architecture specific and cross-platform
SIMD vectorized parsing incl. 64/128/256/512-bit paths e.g. AVX2, AVX-512 (.NET
8.0+), NEON. Uses a built-in fast floating point parser derived from
[fast_float](https://github.com/fastfloat/fast_float) and
[csFastFloat](https://github.com/CarlVerret/csFastFloat), with .NET fallbacks.
See [detailed benchmarks](#comparison-benchmarks) for cross-platform results.

**🌪️ Multi-threaded** - highly efficient parallel CSV
parsing, see [ParallelEnumerate](#parallelenumerate-and-enumerate) and
[benchmarks](#comparison-benchmarks).

**🌀 Async support** - efficient `ValueTask` based `async/await` support.
Requires C# 13.0+ and for .NET 9.0+ includes `SepReader` implementing
`IAsyncEnumerable<>`. From .NET 11 and C# 15.0 built with
[runtime-async=on](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/runtime#runtime-async).
See [Async Support](#async-support) for details.

**🗑️ Zero allocation** - intelligent and efficient memory management allowing
for zero allocations after warmup incl. supporting use cases of reading or
writing arrays of values (e.g. features) easily without repeated allocations.

**✅ Thorough tests** - great code coverage and focus on edge case testing incl.
randomized [fuzz testing](https://en.wikipedia.org/wiki/Fuzzing).

**🌐 Cross-platform** - works on any platform, any architecture supported by
NET. 100% managed and written in beautiful modern C#.

**✂️ Trimmable and AOT/NativeAOT compatible** - no problematic reflection or
dynamic code generation. Hence, fully
[trimmable](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/prepare-libraries-for-trimming)
and
[Ahead-of-Time](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/)
compatible. With a simple console tester program executable possible in just a
few MBs. 💾

**🗣️ Opinionated and pragmatic** - conforms to the essentials of
[RFC-4180](https://www.ietf.org/rfc/rfc4180.txt), but takes an opinionated and
pragmatic approach towards this especially with regards to quoting and line
ends. See section [RFC-4180](#rfc-4180).

[Example](#example) | [Naming and Terminology](#naming-and-terminology) | [API](#application-programming-interface-api) | [Limitations and Constraints](#limitations-and-constraints) | [Comparison Benchmarks](#comparison-benchmarks) | [Example Catalogue](#example-catalogue) | [RFC-4180](#rfc-4180) | [FAQ](#frequently-asked-questions-faq)  | [Public API Reference](#public-api-reference)

## Example
```csharp
var text = """
           A;B;C;D;E;F
           Sep;🚀;1;1.2;0.1;0.5
           CSV;✅;2;2.2;0.2;1.5
           """;

using var reader = Sep.Reader().FromText(text);   // Infers separator 'Sep' (`;`) from header
using var writer = reader.Spec.Writer().ToText(); // Writer defined from reader 'Spec'
                                                  // Use .FromFile(...)/ToFile(...) for files
var idx = reader.Header.IndexOf("B");
var nms = new[] { "E", "F" };

foreach (var readRow in reader)           // Read one row at a time
{
    var a = readRow["A"].Span;            // Column as ReadOnlySpan<char>
    var b = readRow[idx].ToString();      // Column to string (might be pooled)
    var c = readRow["C"].Parse<int>();    // Parse any T : ISpanParsable<T>
    var d = readRow["D"].Parse<float>();  // Parse float/double fast
    var s = readRow[nms].Parse<double>(); // Parse multiple columns as Span<T>
                                          // - Sep handles array allocation and reuse
    foreach (ref var v in s) { v *= 10; }

    using var writeRow = writer.NewRow(); // Start new row. Row written on Dispose.
    writeRow["A"].Set(a);                 // Set by ReadOnlySpan<char>
    writeRow["B"].Set(b);                 // Set by string
    writeRow["C"].Set($"{c * 2}");        // Set via InterpolatedStringHandler, no allocs
    writeRow["D"].Format(d / 2);          // Format any T : ISpanFormattable
    writeRow[nms].Format(s);              // Format multiple columns directly
    // Columns are added on first access as ordered, header written when first row written
}

var expected = """
               A;B;C;D;E;F
               Sep;🚀;2;0.6;1;5
               CSV;✅;4;1.1;2;15
               
               """;                       // Empty line at end is for line ending,
                                          // which is always written.
Assert.AreEqual(expected, writer.ToString());

// Above example code is for demonstration purposes only.
// Short names and repeated constants are only for demonstration.
```

For more examples, incl. how to write and read objects (e.g. `record`s) with
escape/unescape support, see [Example Catalogue](#example-catalogue).

## Naming and Terminology
Sep uses naming and terminology that is not based on [RFC-4180](#rfc-4180), but
is more tailored to usage in machine learning or similar. Additionally, Sep
takes a pragmatic approach towards names by using short names and abbreviations
where it makes sense and there should be no ambiguity given the context. That
is, using `Sep` for `Separator` and `Col` for `Column` to keep code succinct.

|Term | Description |
|-----|-------------|
|`Sep` | Short for separator, also called *delimiter*. E.g. comma (`,`) is the separator for the separated values in a `csv`-file. |
|`Header` | Optional first row defining names of columns. |
|`Row` | A row is a collection of col(umn)s, which may span multiple lines. Also called *record*. |
|`Col` | Short for column, also called *field*. |
|`Line` | Horizontal set of characters until a line ending; `\r\n`, `\r`, `\n`. |
|`Index` | 0-based that is `RowIndex` will be 0 for first row (or the header if present). |
|`Number` | 1-based that is `LineNumber` will be 1 for the first line (as in `notepad`). Given a row may span multiple lines a row can have a *From* line number and a *ToExcl* line number matching the C# range indexing syntax `[LineNumberFrom..LineNumberToExcl]`. |

## Application Programming Interface (API)
Besides being the succinct name of the library, `Sep` is both the main entry
point to using the library and the container for a validated separator. That is,
`Sep` is basically defined as:
```csharp
public readonly record struct Sep(char Separator);
```
The separator `char` is validated upon construction and is guaranteed to be
within a limited range and not being a `char` like `"` (quote) or similar. This
can be seen in [src/Sep/Sep.cs](src/Sep/Sep.cs). The separator is constrained
also for internal optimizations, so you cannot use any `char` as a separator.

⚠ Note that all types are within the namespace `nietras.SeparatedValues` and not
`Sep` since it is problematic to have a type and a namespace with the same name.

To get started you can use `Sep` as the static entry point to building either a
reader or writer. That is, for `SepReader`:
```csharp
using var reader = Sep.Reader().FromFile("titanic.csv");
```
where `.Reader()` is a convenience method corresponding to:
```csharp
using var reader = Sep.Auto.Reader().FromFile("titanic.csv");
```
where `Sep? Auto => null;` is a static property that returns `null` for a
nullable `Sep` to signify that the separator should be inferred from the first
row, which might be a header. If the first row does not contain any of the by
default supported separators or there are no rows, the default separator will be
used.

⚠ Note Sep uses `;` as the default separator, since this is what was used in an
internal proprietary library which Sep was built to replace. This is also to
avoid issues with comma `,` being used as a decimal separator in some locales.
Without having to resort to quoting.

If you want to specify the separator you can write:
```csharp
using var reader = Sep.New(',').Reader().FromFile("titanic.csv");
```
or
```csharp
var sep = new Sep(',');
using var reader = sep.Reader().FromFile("titanic.csv");
```
Similarly, for `SepWriter`:
```csharp
using var writer = Sep.Writer().ToFile("titanic.csv");
```
or
```csharp
using var writer = Sep.New(',').Writer().ToFile("titanic.csv");
```
where you have to specify a valid separator, since it cannot be inferred. To
facilitate easy flow of the separator and `CultureInfo` both `SepReader` and
`SepWriter` expose a `Spec` property of type [`SepSpec`](src/Sep/SepSpec.cs) that simply defines those
two. This means you can write:
```csharp
using var reader = Sep.Reader().FromFile("titanic.csv");
using var writer = reader.Spec.Writer().ToFile("titanic-survivors.csv");
```
where the `writer` then will use the separator inferred by the reader, for
example.

### API Pattern
In general, both reading and writing follow a similar pattern:
```text
Sep/Spec => SepReaderOptions => SepReader => Row => Col(s) => Span/ToString/Parse
Sep/Spec => SepWriterOptions => SepWriter => Row => Col(s) => Set/Format
```
where each continuation flows fluently from the preceding type. For example,
`Reader()` is an extension method to `Sep` or `SepSpec` that returns a
`SepReaderOptions`. Similarly, `Writer()` is an extension method to `Sep` or
`SepSpec` that returns a `SepWriterOptions`.

[`SepReaderOptions`](src/Sep/SepReaderOptions.cs)  and
[`SepWriterOptions`](src/Sep/SepWriterOptions.cs) are optionally configurable.
That and the APIs for reader and writer is covered in the following sections.

For a complete example, see the [example](#example) above or the
[ReadMeTest.cs](src/Sep.XyzTest/ReadMeTest.cs).

⚠ Note that it is important to understand that Sep `Row`/`Col`/`Cols` are [`ref
struct`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct)s
(please follow the `ref struct` link and understand how this limits the usage of
those). This is due to these types being simple *facades* or indirections to the
underlying reader or writer. That means you cannot use LINQ or create an array
of all rows like `reader.ToArray()`. While for .NET9+ the reader is now
`IEnumerable<>` since `ref struct`s can now be used in interfaces that have
[`where T: allows ref
struct`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-13.0/ref-struct-interfaces)
this still does not mean it is LINQ compatible. Hence, if you need store per row
state or similar you need to parse or copy to different types instead. The same
applies to `Col`/`Cols` which point to internal state that is also reused. This
is to avoid repeated allocations for each row and get the best possible
performance, while still defining a well structured and straightforward API that
guides users to relevant functionality. See [Why SepReader Was Not IEnumerable
Until .NET 9 and Is Not LINQ
Compatible](#why-sepreader-was-not-ienumerable-until-net-9-and-is-not-linq-compatible)
for more.

⚠ For a full overview of public types and methods see [Public API
Reference](#public-api-reference).

### SepReader API
`SepReader` API has the following structure (in pseudo-C# code):
```csharp
using var reader = Sep.Reader(o => o).FromFile/FromText/From...;
var header = reader.Header;
var _ = header.IndexOf/IndicesOf/NamesStartingWith...;
foreach (var row in reader)
{
    var _ = row[colName/colNames].Span/ToString/Parse<T>...;
    var _ = row[colIndex/colIndices].Span/ToString/Parse<T>...;
}
```
That is, to use `SepReader` follow the points below:

 1. Optionally define `Sep` or use default automatically inferred separator.
 1. Specify reader with optional configuration of `SepReaderOptions`. For
    example, if a csv-file does not have a header this can be configured via:
    ```csharp
    Sep.Reader(o => o with { HasHeader = false })
    ```
    For all options see [SepReaderOptions](#sepreaderoptions).
 1. Specify source e.g. file, text (`string`), `TextWriter`, etc. via `From`
    extension methods.
 1. Optionally access the header. For example, to get all columns starting with
    `GT_` use:
    ```csharp
    var colNames = header.NamesStartingWith("GT_");
    var colIndices = header.IndicesOf(colNames);
    ```
 1. Enumerate rows. One row at a time.
 1. Access a column by name or index. Or access multiple columns with names and
    indices. `Sep` internally handles pooled allocation and reuse of arrays for
    multiple columns.
 1. Use `Span` to access the column directly as a `ReadOnlySpan<char>`. Or use
    `ToString` to convert to a `string`. Or use `Parse<T>` where `T :
    ISpanParsable<T>` to parse the column `char`s to a specific type.

#### SepReaderOptions
The following options are available:
```csharp
/// <summary>
/// Specifies the separator used, if `null` then automatic detection 
/// is used based on first row in source.
/// </summary>
public Sep? Sep { get; init; } = null;
/// <summary>
/// Specifies initial internal `char` buffer length.
/// </summary>
/// <remarks>
/// The length will likely be rounded up to the nearest power of 2. A
/// smaller buffer may end up being used if the underlying source for <see
/// cref="System.IO.TextReader"/> is known to be smaller. Prefer to keep the
/// default length as that has been tuned for performance and cache sizes.
/// Avoid making this unnecessarily large as that will likely not improve
/// performance and may waste memory.
/// </remarks>
public int InitialBufferLength { get; init; } = SepDefaults.InitialBufferLength;
/// <summary>
/// Specifies the culture used for parsing. 
/// May be `null` for default culture.
/// </summary>
public CultureInfo? CultureInfo { get; init; } = SepDefaults.CultureInfo;
/// <summary>
/// Indicates whether the first row is a header row.
/// </summary>
public bool HasHeader { get; init; } = true;
/// <summary>
/// Specifies <see cref="IEqualityComparer{T}" /> to use 
/// for comparing header column names and looking up index.
/// </summary>
public IEqualityComparer<string> ColNameComparer { get; init; } = SepDefaults.ColNameComparer;
/// <summary>
/// Specifies the method factory used to convert a column span 
/// of `char`s to a `string`.
/// </summary>
public SepCreateToString CreateToString { get; init; } = SepToString.Direct;
/// <summary>
/// Disables the built-in fast parser for `float` and `double`.
/// Unsupported input or cultures are always parsed by .NET.
/// </summary>
public bool DisableFastFloat { get; init; } = false;
/// <summary>
/// Disables checking if column count is the same for all rows.
/// </summary>
public bool DisableColCountCheck { get; init; } = false;
/// <summary>
/// Disables detecting and parsing quotes.
/// </summary>
public bool DisableQuotesParsing { get; init; } = false;
/// <summary>
/// Unescape quotes on column access.
/// </summary>
/// <remarks>
/// When true, if a column starts with a quote then the two outermost quotes
/// are removed and every second inner quote is removed. Note that
/// unquote/unescape happens in-place, which means the <see
/// cref="SepReader.Row.Span" /> (<b>row</b> span) will be modified and
/// contain "garbage" state after unescaped cols before next col. This is
/// for efficiency to avoid allocating secondary memory for unescaped
/// columns. That is, the column span <see cref="SepReader.Col.Span" /> will
/// be correct with unescaped text, but the row span <see
/// cref="SepReader.Row.Span" /> may have "garbage" state between columns if
/// any column had quotes removed. Header columns/names will also be
/// unescaped. Requires <see cref="DisableQuotesParsing"/> to be false.
/// </remarks>
public bool Unescape { get; init; } = false;
/// <summary>
/// Option for trimming spaces (` ` - ASCII 32) on column access.
/// </summary>
/// <remarks>
/// By default no trimming is done. See <see cref="SepTrim"/> for options.
/// Note that trimming may happen in-place e.g. if also unescaping, which
/// means the <see cref="SepReader.Row.Span" /> will be modified and contain
/// "garbage" state for trimmed/unescaped cols. This is for efficiency to
/// avoid allocating secondary memory for trimmed/unescaped columns. That
/// is, the column span <see cref="SepReader.Col.Span" /> will be correct
/// with trimmed text, but the row span <see cref="SepReader.Row.Span" />
/// may have "garbage" state between columns if any column had spaces
/// removed. Header columns/names will also be trimmed. Note that only the
/// space ` ` (ASCII 32) character is trimmed, not any whitespace character.
/// </remarks>
public SepTrim Trim { get; init; } = SepTrim.None;
/// <summary>
/// Forwarded to <see
/// cref="System.Threading.Tasks.ValueTask.ConfigureAwait(bool)"/> or
/// similar when async methods are called.
/// </summary>
public bool AsyncContinueOnCapturedContext { get; init; } = false;
```

For `float` and `double`, Sep uses a built-in fast parser for supported inputs
and otherwise falls back to .NET parsing. If a group separator is also the CSV
separator, quote the field and enable [Unescape](#unescaping).

#### Unescaping
While great care has been taken to ensure Sep unescaping of quotes is both
correct and fast, there is always the question of how does one respond to
invalid input.

The below table tries to summarize the behavior of Sep vs CsvHelper and Sylvan.
Note that all do the same for valid input. There are differences for how invalid
input is handled. For Sep the design choice has been based on not wanting to
throw exceptions and to use a principle that is both reasonably fast and simple.

| Input | Valid | CsvHelper | CsvHelper¹ | Sylvan | Sep² |
|-|-|-|-|-|-|
| `a` | True | `a` | `a` | `a` | `a` |
| `""` | True | | | | |
| `""""` | True | `"` | `"` | `"` | `"` |
| `""""""` | True | `""` | `""` | `""` | `""` |
| `"a"` | True | `a` | `a` | `a` | `a` |
| `"a""a"` | True | `a"a` | `a"a` | `a"a` | `a"a` |
| `"a""a""a"` | True | `a"a"a` | `a"a"a` | `a"a"a` | `a"a"a` |
| `a""a` | False | EXCEPTION | `a""a` | `a""a` | `a""a` |
| `a"a"a` | False | EXCEPTION | `a"a"a` | `a"a"a` | `a"a"a` |
| `·""·` | False | EXCEPTION | `·""·` | `·""·` | `·""·` |
| `·"a"·` | False | EXCEPTION | `·"a"·` | `·"a"·` | `·"a"·` |
| `·""` | False | EXCEPTION | `·""` | `·""` | `·""` |
| `·"a"` | False | EXCEPTION | `·"a"` | `·"a"` | `·"a"` |
| `a"""a` | False | EXCEPTION | `a"""a` | `a"""a` | `a"""a` |
| `"a"a"a"` | False | EXCEPTION | `aa"a"` | EXCEPTION | `aa"a` |
| `""·` | False | EXCEPTION | `·` | EXCEPTION | `·` |
| `"a"·` | False | EXCEPTION | `a·` | EXCEPTION | `a·` |
| `"a"""a` | False | EXCEPTION | `a"a` | EXCEPTION | `a"a` |
| `"a"""a"` | False | EXCEPTION | `a"a"` | EXCEPTION | `a"a"` |
| `""a"` | False | EXCEPTION | `a"` | EXCEPTION | `a"` |
| `"a"a"` | False | EXCEPTION | `aa"` | EXCEPTION | `aa"` |
| `""a"a""` | False | EXCEPTION | `a"a""` | EXCEPTION | `a"a"` |
| `"""` | False | EXCEPTION | `"` | EXCEPTION | `"` |
| `"""""` | False | EXCEPTION | `""` | EXCEPTION | `""` |

`·` (middle dot) is whitespace to make this visible

¹ CsvHelper with `MalformedData = CsvMalformedDataHandling.Recover`

² Sep with `Unescape = true` in `SepReaderOptions`

#### Trimming
Sep supports trimming by the [`SepTrim`](src/Sep/SepTrim.cs) flags enum, which
has two options as documented there. Below the result of both trimming and
unescaping is shown in comparison to CsvHelper. Note unescaping is enabled for
all results shown. It is possible to trim without unescaping too, of course.

As can be seen Sep supports a simple principle of trimming *before* and *after*
unescaping with trimming before unescaping being important for unescaping if
there is a starting quote after spaces.

| Input | CsvHelper Trim | CsvHelper InsideQuotes | CsvHelper All¹ | Sep Outer | Sep AfterUnescape | Sep All² |
|-|-|-|-|-|-|-|
| `a` | `a` | `a` | `a` | `a` | `a` | `a` |
| `·a` | `a` | `·a` | `a` | `a` | `a` | `a` |
| `a·` | `a` | `a·` | `a` | `a` | `a` | `a` |
| `·a·` | `a` | `·a·` | `a` | `a` | `a` | `a` |
| `·a·a·` | `a·a` | `·a·a·` | `a·a` | `a·a` | `a·a` | `a·a` |
| `"a"` | `a` | `a` | `a` | `a` | `a` | `a` |
| `"·a"` | `·a` | `a` | `a` | `·a` | `a` | `a` |
| `"a·"` | `a·` | `a` | `a` | `a·` | `a` | `a` |
| `"·a·"` | `·a·` | `a` | `a` | `·a·` | `a` | `a` |
| `"·a·a·"` | `·a·a·` | `a·a` | `a·a` | `·a·a·` | `a·a` | `a·a` |
| `·"a"·` | `a` | `·"a"·` | `a` | `a` | `"a"` | `a` |
| `·"·a"·` | `·a` | `·"·a"·` | `a` | `·a` | `"·a"` | `a` |
| `·"a·"·` | `a·` | `·"a·"·` | `a` | `a·` | `"a·"` | `a` |
| `·"·a·"·` | `·a·` | `·"·a·"·` | `a` | `·a·` | `"·a·"` | `a` |
| `·"·a·a·"·` | `·a·a·` | `·"·a·a·"·` | `a·a` | `·a·a·` | `"·a·a·"` | `a·a` |

`·` (middle dot) is whitespace to make this visible

¹ CsvHelper with `TrimWhitespace = true, TrimInsideQuotes = true`

² Sep with `SepTrim.All = SepTrim.Outer | SepTrim.AfterUnescape` in
`SepReaderOptions`

#### SepReader Debuggability
Debuggability is an important part of any library and in Sep. `SepReader` has a
unique feature when looking at it and its rows or cols in a debug context. Given
the following example code:
```csharp
var text = """
           Key;Value
           A;"1
           2
           3"
           B;"Apple
           Banana
           Orange
           Pear"
           """;
using var reader = Sep.Reader().FromText(text);
foreach (var row in reader)
{
    // Hover over reader, row or col when breaking here
    var col = row[1];
    if (Debugger.IsAttached && row.RowIndex == 2) { Debugger.Break(); }
    Debug.WriteLine(col.ToString());
}
```
and you are hovering over `reader` when the break is triggered then this will
show something like:
```text
String Length=55
```
That is, it will show information of the source for the reader, in this case a
string of length 55.

##### SepReader.Row Debuggability
If you are hovering over `row` then this will show something like:
```text
  2:[5..9] = "B;\"Apple\r\nBanana\r\nOrange\r\nPear\""
```
This has the format shown below.
```text
<ROWINDEX>:[<LINENUMBERRANGE>] = "<ROW>"
```
Note how this shows line number range `[FromIncl..ToExcl]`, as in C# [range
expression](https://learn.microsoft.com/en-us/dotnet/csharp/tutorials/ranges-indexes),
so that one can easily find the row in question in `notepad` or similar. This
means Sep has to track line endings inside quotes and is an example of a feature
that makes Sep a bit slower but which is a price considered worth paying.

> GitHub doesn't show line numbers in code blocks so consider copying the
> example text to notepad or similar to see the effect.

Additionally, if you expand the `row` in the debugger (e.g. via the small
triangle) you will see each column of the row similar to below.
```text
00:'Key'   = "B"
01:'Value' = "\"Apple\r\nBanana\r\nOrange\r\nPear\""
```

##### SepReader.Col Debuggability
If you hover over `col` you should see:
```text
"\"Apple\r\nBanana\r\nOrange\r\nPear\""
```

#### Why SepReader Was Not IEnumerable Until .NET 9 and Is Not LINQ Compatible
As mentioned earlier Sep only allows enumeration and access to one row at a time
and `SepReader.Row` is just a simple *facade* or indirection to the underlying
reader. This is why it is defined as a `ref struct`. In fact, the following
code:
```csharp
using var reader = Sep.Reader().FromText(text);
foreach (var row in reader)
{ }
```
can also be rewritten as:
```csharp
using var reader = Sep.Reader().FromText(text);
while (reader.MoveNext())
{
    var row = reader.Current;
}
```
where `row` is just a *facade* for exposing row specific functionality. That is,
`row` is still basically the `reader` underneath. Hence, let's look at using
LINQ with `SepReader` implementing `IEnumerable<SepReader.Row>` and the `Row`
*not* being a `ref struct`. Then, you would be able to write something like below:
```csharp
using var reader = Sep.Reader().FromText(text);
SepReader.Row[] rows = reader.ToArray();
```
Given `Row` is just a facade for the reader, this would be equivalent to
writing:
```csharp
using var reader = Sep.Reader().FromText(text);
SepReader[] rows = reader.ToArray();
```
which hopefully makes it clear why this is not a good thing. The array would
effectively be the reader repeated several times. If this would have to be
supported one would have to allocate memory for each row always, which would
basically be no different than a `ReadLine` approach as benchmarked in
[Comparison Benchmarks](#comparison-benchmarks).

This is perhaps also the reason why no other efficient .NET CSV parser (known to
author) implements an API pattern like Sep, but instead let the reader define
all functionality directly and hence only lets you access the current row and
cols on that. This API, however, is in this author's opinion not ideal and can be
a bit confusing, which is why Sep is designed like it is. The downside is the
above caveat.

The main culprit above is that for example `ToArray()` would store a `ref
struct` in a heap allocated array, the actual enumeration is not a problem and
hence implementing `IEnumerable<SepReader.Row>` is not the problem as such. The
problem was that prior to .NET 9 it was not possible to implement this interface
with `T` being a `ref struct`, but with C# 13 `allows ref struct` and .NET 9
having annotated such interfaces it is now possible and you can assign
`SepReader` to `IEnumerable`, but most if not all of LINQ will still not work as
shown below.
```csharp
var text = """
           Key;Value
           A;1.1
           B;2.2
           """;
using var reader = Sep.Reader().FromText(text);
IEnumerable<SepReader.Row> enumerable = reader;
// Currently, most LINQ methods do not work for ref types. See below.
//
// The type 'SepReader.Row' may not be a ref struct or a type parameter
// allowing ref structs in order to use it as parameter 'TSource' in the
// generic type or method 'Enumerable.Select<TSource,
// TResult>(IEnumerable<TSource>, Func<TSource, TResult>)'
//
// enumerable.Select(row => row["Key"].ToString()).ToArray();
```
Calling `Select` should in principle be possible if this was annotated with `allows ref struct`, but it isn't currently.

If you want to use LINQ or similar you have to first parse or transform the rows
into some other type and enumerate it. This is easy to do and instead of
counting lines you should focus on how such enumeration can be easily expressed
using C# iterators (aka `yield return`). With local functions this can be done
inside a method like:
```csharp
var text = """
           Key;Value
           A;1.1
           B;2.2
           """;
var expected = new (string Key, double Value)[] {
    ("A", 1.1),
    ("B", 2.2),
};

using var reader = Sep.Reader().FromText(text);
var actual = Enumerate(reader).ToArray();

CollectionAssert.AreEqual(expected, actual);

static IEnumerable<(string Key, double Value)> Enumerate(SepReader reader)
{
    foreach (var row in reader)
    {
        yield return (row["Key"].ToString(), row["Value"].Parse<double>());
    }
}
```
Now if instead refactoring this to something LINQ-compatible by defining a
common `Enumerate` or similar method it could be:
```csharp
var text = """
           Key;Value
           A;1.1
           B;2.2
           """;
var expected = new (string Key, double Value)[] {
    ("A", 1.1),
    ("B", 2.2),
};

using var reader = Sep.Reader().FromText(text);
var actual = Enumerate(reader,
    row => (row["Key"].ToString(), row["Value"].Parse<double>()))
    .ToArray();

CollectionAssert.AreEqual(expected, actual);

static IEnumerable<T> Enumerate<T>(SepReader reader, SepReader.RowFunc<T> select)
{
    foreach (var row in reader)
    {
        yield return select(row);
    }
}
```

In fact, Sep provides such a convenience extension method. And, discounting the
`Enumerate` method, this does have less boilerplate, but not really more
effective lines of code. The issue here is that this tends to favor factoring
code in a way that can become very inefficient quickly. Consider if one wanted
to only enumerate rows matching a predicate on `Key` which meant only 1% of rows
were to be enumerated e.g.:
```csharp
var text = """
           Key;Value
           A;1.1
           B;2.2
           """;
var expected = new (string Key, double Value)[] {
    ("B", 2.2),
};

using var reader = Sep.Reader().FromText(text);
var actual = reader.Enumerate(
    row => (row["Key"].ToString(), row["Value"].Parse<double>()))
    .Where(kv => kv.Item1.StartsWith('B'))
    .ToArray();

CollectionAssert.AreEqual(expected, actual);
```
This means you are still parsing the double (which is magnitudes slower than
getting just the key) for all rows. Imagine if this was an array of floating
points or similar. Not only would you then be parsing a lot of values you would
also be allocated 99x arrays that aren't used after filtering with `Where`.

Instead, you should focus on how to express the enumeration in a way that is
both efficient and easy to read. For example, the above could be rewritten as:
```csharp
var text = """
           Key;Value
           A;1.1
           B;2.2
           """;
var expected = new (string Key, double Value)[] {
    ("B", 2.2),
};

using var reader = Sep.Reader().FromText(text);
var actual = Enumerate(reader).ToArray();

CollectionAssert.AreEqual(expected, actual);

static IEnumerable<(string Key, double Value)> Enumerate(SepReader reader)
{
    foreach (var row in reader)
    {
        var keyCol = row["Key"];
        if (keyCol.Span.StartsWith("B"))
        {
            yield return (keyCol.ToString(), row["Value"].Parse<double>());
        }
    }
}
```

To accommodate this Sep provides an overload for `Enumerate` that is similar to:
```csharp
static IEnumerable<T> Enumerate<T>(this SepReader reader, SepReader.RowTryFunc<T> trySelect)
{
    foreach (var row in reader)
    {
        if (trySelect(row, out var value))
        {
            yield return value;
        }
    }
}
```
With this the above custom `Enumerate` can be replaced with:
```csharp
var text = """
           Key;Value
           A;1.1
           B;2.2
           """;
var expected = new (string Key, double Value)[] {
    ("B", 2.2),
};

using var reader = Sep.Reader().FromText(text);
var actual = reader.Enumerate((SepReader.Row row, out (string Key, double Value) kv) =>
{
    var keyCol = row["Key"];
    if (keyCol.Span.StartsWith("B"))
    {
        kv = (keyCol.ToString(), row["Value"].Parse<double>());
        return true;
    }
    kv = default;
    return false;
}).ToArray();

CollectionAssert.AreEqual(expected, actual);
```

Note how this is pretty much the same length as the previous custom `Enumerate`.
Also worse due to how C# requires specifying types for `out` parameters which
then requires all parameter types for the lambda to be specified. Hence, in this
case the custom `Enumerate` does not take significantly longer to write and is a
lot more efficient than using LINQ `.Where` (also avoids allocating a string for
key for each row) and is easier to debug and perhaps even read. All examples
above can be seen in [ReadMeTest.cs](src/Sep.XyzTest/ReadMeTest.cs).

There is a strong case for having an enumerate API though and that is for
parallelized enumeration, which will be discussed next.

#### ParallelEnumerate and Enumerate
As discussed in the previous section Sep provides `Enumerate` convenience
extension methods, that should be used carefully. Alongside these there are
`ParallelEnumerate` extension methods that provide very efficient multi-threaded
enumeration. See [benchmarks](#comparison-benchmarks) for numbers and [Public
API Reference](#public-api-reference).

`ParallelEnumerate` is built on top of LINQ `AsParallel().AsOrdered()` and will
return exactly the same as `Enumerate` but with enumeration parallelized. This
will use more memory during execution and as many threads as possible via the
.NET thread pool. When using `ParallelEnumerate` one should, therefore (as
always), be certain the provided delegate does not refer to or change any
mutable state.

`ParallelEnumerate` comes with a lot of overhead compared to single-threaded
`foreach` or `Enumerate` and should be used carefully based on measuring any
potential benefit. Sep goes a long way to make this very efficient by using
pooled arrays and parsing multiple rows in batches, but if the source only has a
few rows then any benefit is unlikely.

Due to `ParallelEnumerate` being based on batches of rows it is also important
not to "abuse" it in-place of LINQ `AsParallel`. The idea is to use it for
*parsing* rows, not for doing expensive per row operations like loading an image
or similar. In that case, you are better off using `AsParallel()` after
`ParallelEnumerate` or `Enumerate` similarly to:

```csharp
using var reader = Sep.Reader().FromFile("very-long.csv");
var results = reader.ParallelEnumerate(ParseRow)
                    .AsParallel().AsOrdered()
                    .Select(LoadData) // Expensive load
                    .ToList();
```

As a rule of thumb if the time per row exceeds 1 millisecond consider moving the
expensive work to after `ParallelEnumerate`/`Enumerate`,

### SepWriter API
`SepWriter` API has the following structure (in pseudo-C# code):
```csharp
using var writer = Sep.Writer(o => o).ToFile/ToText/To...;
foreach (var data in EnumerateData())
{
    using var row = writer.NewRow();
    var _ = row[colName/colNames].Set/Format<T>...;
    var _ = row[colIndex/colIndices].Set/Format<T>...;
}
```
That is, to use `SepWriter` follow the points below:

 1. Optionally define `Sep` or use default automatically inferred separator.
 1. Specify writer with optional configuration of `SepWriterOptions`.
    For all options see [SepWriterOptions](#sepwriteroptions).
 1. Specify destination e.g. file, text (`string` via `StringWriter`),
    `TextWriter`, etc. via `To` extension methods.
 1. `SepWriter` does allow you to define the header up front via
    `SepWriter.Header.Add(...)`. However, header is usually defined by the order
    in which column names are accessed/created when defining the row.
 1. Define new rows with `NewRow`. ⚠ Be sure to dispose any new rows before
    starting the next! For convenience Sep provides an overload for `NewRow` that
    takes a `SepReader.Row` and copies the columns from that row to the new row:
    ```csharp
    using var reader = Sep.Reader().FromText(text);
    using var writer = reader.Spec.Writer().ToText();
    foreach (var readRow in reader)
    {   using var writeRow = writer.NewRow(readRow); }
    ```
 1. Create a column by selecting by name or index. Or multiple columns via
    indices and names. `Sep` internally handles pooled allocation and reuse of
    arrays for multiple columns.
 1. Use `Set` to set the column value either as a `ReadOnlySpan<char>`, `string`
    or via an interpolated string. Or use `Format<T>` where `T : IFormattable`
    to format `T` to the column value.
 1. Row is written when `Dispose` is called on the row.
    > Note this is to allow a row to be defined flexibly with both column
    > removal, moves and renames in the future. This is not yet supported.

#### SepWriterOptions
The following options are available:
```csharp
/// <summary>
/// Specifies the separator used.
/// </summary>
public Sep Sep { get; init; }
/// <summary>
/// Specifies the culture used for formatting. 
/// May be `null` for default culture.
/// </summary>
public CultureInfo? CultureInfo { get; init; }
/// <summary>
/// Specifies whether to write a header row 
/// before data rows. Requires all columns 
/// to have a name. Otherwise, columns can be
/// added by indexing alone.
/// </summary>
public bool WriteHeader { get; init; } = true;
/// <summary>
/// Disables checking if column count is the 
/// same for all rows.
/// </summary>
/// <remarks>
/// When true, the <see cref="ColNotSetOption"/>
/// will define how columns that are not set
/// are handled. For example, whether to skip
/// or write an empty column if a column has
/// not been set for a given row.
/// <para>
/// If any columns are skipped, then columns of
/// a row may, therefore, be out of sync with
/// column names if <see cref="WriteHeader"/>
/// is true.
/// </para>
/// As such, any number of columns can be
/// written as long as done sequentially.
/// </remarks>
public bool DisableColCountCheck { get; init; } = false;
/// <summary>
/// Specifies how to handle columns that are 
/// not set.
/// </summary>
public SepColNotSetOption ColNotSetOption { get; init; } = SepColNotSetOption.Throw;
/// <summary>
/// Specifies whether to escape column names 
/// and values when writing.
/// </summary>
/// <remarks>
/// When true, if a column contains a separator 
/// (e.g. `;`), carriage return (`\r`), line 
/// feed (`\n`) or quote (`"`) then the column 
/// is prefixed and suffixed with quotes `"` 
/// and any quote in the column is escaped by
/// adding an extra quote so it becomes `""`.
/// Note that escape applies to column names 
/// too, but only the written name.
/// </remarks>
public bool Escape { get; init; } = false;
/// <summary>
/// Forwarded to <see
/// cref="System.Threading.Tasks.ValueTask.ConfigureAwait(bool)"/> or
/// similar when async methods are called.
/// </summary>
public bool AsyncContinueOnCapturedContext { get; init; } = false;
```

#### Escaping
Escaping is not enabled by default in Sep, but when it is it gives the same
results as other popular CSV libraries as shown below. CsvHelper 34 quotes empty
fields but does not quote spaces by default.

| Input | CsvHelper | Sylvan | Sep¹ |
|-|-|-|-|
| `` | `""` | | |
| `·` | `·` | `·` | `·` |
| `a` | `a` | `a` | `a` |
| `;` | `";"` | `";"` | `";"` |
| `,` | `,` | `,` | `,` |
| `"` | `""""` | `""""` | `""""` |
| `\r` | `"\r"` | `"\r"` | `"\r"` |
| `\n` | `"\n"` | `"\n"` | `"\n"` |
| `a"aa"aaa` | `"a""aa""aaa"` | `"a""aa""aaa"` | `"a""aa""aaa"` |
| `a;aa;aaa` | `"a;aa;aaa"` | `"a;aa;aaa"` | `"a;aa;aaa"` |

Separator/delimiter is set to semi-colon `;` (default for Sep)

`·` (middle dot) is whitespace to make this visible

`\r`, `\n` are carriage return and line feed special characters to make these visible

¹ Sep with `Escape = true` in `SepWriterOptions`

## Async Support
Sep supports efficient `ValueTask` based asynchronous reading and writing.

However, given both `SepReader.Row` and `SepWriter.Row` are `ref struct`s, as
they point to internal state and should only be used one at a time,
`async/await` usage is only supported on C# 13.0+ as this has support for **"ref
and unsafe in iterators and async methods"** as covered in [What's new in C#
13](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-13). Please
consult details in that for limitations and constraints due to this.

Similarly, `SepReader` only implements `IAsyncEnumerable<SepReader.Row>` (and
`IEnumerable<SepReader.Row>`) for .NET 9.0+/C# 13.0+ since then the interfaces
have been annotated with `allows ref struct` for `T`.

Async support is provided on the existing `SepReader` and `SepWriter` types
similar to how `TextReader` and `TextWriter` support both sync and async usage.
This means you as a developer are responsible for calling async methods and
using `await` when necessary. See below for a simple example and consult tests
on GitHub for more examples.

```csharp
var text = """
           A;B;C;D;E;F
           Sep;🚀;1;1.2;0.1;0.5
           CSV;✅;2;2.2;0.2;1.5
           
           """; // Empty line at end is for line ending

using var reader = await Sep.Reader().FromTextAsync(text);
await using var writer = reader.Spec.Writer().ToText();
await foreach (var readRow in reader)
{
    await using var writeRow = writer.NewRow(readRow);
}
Assert.AreEqual(text, writer.ToString());
```

Note how for `SepReader` the `FromTextAsync` is suffixed with `Async` to
indicate async creation, this is due to the reader having to read the first row
of the source at creation to determine both separator and, if file has a header,
column names of the header. The `From*Async` call then has to be `await`ed.
After that rows can be enumerated asynchronously simply by putting `await`
before `foreach`. If one forgets to do that the rows will be enumerated
synchronously.

For `SepWriter` the usage is kind of reversed. `To*` methods have no `Async`
variants, since creation is synchronous. That is, `StreamWriter` is created by a
simple constructor call. Nothing is written until a header or row is defined and
`Dispose`/`DisposeAsync` is called on the row.

For reader nothing needs to be asynchronously disposed, so `using` does not
require `await`. However, for `SepWriter` dispose may have to write/flush data
to underlying `TextWriter` and hence it should be using `DisposeAsync`, so you
must use `await using`.

To support cancellation many methods have overloads that accept a
`CancellationToken` like the `From*Async` methods for creating a `SepReader` or
for example `NewRow` for `SepWriter`. Consult [Public API
Reference](#public-api-reference) for full set of available methods.

Additionally, both [SepReaderOptions](#sepreaderoptions) and
[SepWriterOptions](#sepwriteroptions) feature the `bool
AsyncContinueOnCapturedContext` option that is forwarded to internal
`ConfigureAwait` calls, see the [ConfigureAwait
FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/) for details on
that.

## Limitations and Constraints
Sep is designed to be minimal and fast. As such, it has some limitations and
constraints:

* Comments `#` are not directly supported. You can skip a row by:
   ```csharp
   foreach (var row in reader)
   {
        // Skip row if starts with #
        if (!row.Span.StartsWith("#"))
        {
             // ...
        }
   }
   ```
   This does not allow skipping lines before a header row starting with `#`
   though. In [Example Catalogue](#example-catalogue) a full example is given
   detailing how to skip lines before header.

## Comparison Benchmarks
To investigate the performance of Sep it is compared to:

* [CsvHelper](https://github.com/JoshClose/csvhelper) - *the* most commonly used
   CSV library with a staggering
   ![downloads](https://img.shields.io/nuget/dt/csvhelper) downloads on NuGet.
   Fully featured, battle tested and since v34 very fast.
* [Sylvan](https://github.com/MarkPflug/Sylvan) - is well-known and has
   previously been shown to be [the fastest CSV libraries for
   parsing](https://www.joelverhagen.com/blog/2020/12/fastest-net-csv-parsers).
* `ReadLine`/`WriteLine` - basic naive implementations that read line by line
   and split on separator. While writing columns, separators and line endings
   directly. Does not handle quotes or similar correctly. Going forward not
   always included in benchmarks as it is slow to run.

All benchmarks are run from/to memory either with:

* `StringReader` or `StreamReader + MemoryStream`
* `StringWriter` or `StreamWriter + MemoryStream`

This to avoid confounding factors from reading from or writing to disk.

When using `StringReader`/`StringWriter` each `char` counts as 2 bytes, when
measuring throughput e.g. `MB/s`. When using `StreamReader`/`StreamWriter`
content is UTF-8 encoded and each `char` typically counts as 1 byte, as content
usually limited to 1 byte per char in UTF-8.  Note that in .NET for `TextReader`
and `TextWriter` data is converted to/from `char`, but for reading such
conversion can often be just as fast as `Memmove`.

By default only `StringReader`/`StringWriter` results are shown, if a result is
based on `StreamReader`/`StreamWriter` it will be called out. Usually, results
for `StreamReader`/`StreamWriter` are in line with `StringReader`/`StringWriter`
but with half the throughput due to 1 byte vs 2 bytes. For brevity they are not
shown here.

For all benchmark results, Sep has been defined as the `Baseline` in
[BenchmarkDotNet](https://benchmarkdotnet.org/). This means `Ratio` will be 1.00
for Sep. For the others `Ratio` will then show how many *times* faster Sep is
than that. Or how many *times* more bytes are allocated in `Alloc Ratio`.

> Disclaimer: Any comparison made is based on a number of preconditions and
> assumptions. Sep is a new library written from the ground up to use the latest
> and greatest features in .NET. CsvHelper has a long history and has to take
> into account backwards compatibility and still supporting older runtimes. Same
> goes for Sylvan. Additionally, Sep has a different feature set compared to the
> two. Performance is a feature, but not the only feature. Keep that in mind
> when evaluating results.

### Runtime and Platforms

NOTE: [Garbage Collection
DATAS](https://maoni0.medium.com/dynamically-adapting-to-application-sizes-2d72fcb6f1ea)
mode is disabled since this severely impacts (e.g. [1.7x
slower](https://github.com/dotnet/runtime/issues/109047)) performance for some
benchmarks due to the bursty accumulated allocations. That is,
`GarbageCollectionAdaptationMode` is set to `0`.

See [./benchmarks/](./benchmarks/) directory for detailed tables with benchmark
results including platform details like runtime, OS, CPU, etc.

### Reader Comparison Benchmarks
The following reader scenarios are benchmarked:

* [NCsvPerf](https://github.com/joelverhagen/NCsvPerf) from [The fastest CSV
   parser in
   .NET](https://www.joelverhagen.com/blog/2020/12/fastest-net-csv-parsers)
* [**Floats**](#floats-reader-comparison-benchmarks) as for example in machine learning.

Details for each can be found in the following. However, for each of these 3
different scopes are benchmarked to better ascertain the low-level performance
of each library and approach and what parts of the parsing consume the most
time:

* **Row** - for this scope only the row is enumerated. That is, for Sep all
   that is done is:
   ```csharp
   foreach (var row in reader) { }
   ```
   this should capture parsing both row and columns but without accessing these.
   Note that some libraries (like Sylvan) will defer work for columns to when
   these are accessed.
* **Cols** - for this scope all rows and all columns are enumerated. If
   possible columns are accessed as spans, if not as strings, which then might
   mean a string has to be allocated. That is, for Sep this is:
   ```csharp
   foreach (var row in reader)
   {
       for (var i = 0; i < row.ColCount; i++)
       {
           var span = row[i].Span;
       }
   }
   ```
* **XYZ** - finally the full scope is performed which is specific to each of
   the scenarios.

Additionally, as Sep supports multi-threaded parsing via `ParallelEnumerate`
benchmarks results with `_MT` in the method name are multi-threaded. These show
Sep provides unparalleled performance compared to any other CSV parser.

The overhead of Sep async support is also benchmarked and can be seen with
`_Async` in the method name. Note that this is the absolute best case for async
given there is no real IO involved and hence no actual asynchronous work or
continuations (thus no `Task` allocations) since benchmarks run from memory
only. This is fine as the main purpose of the benchmark is to gauge the overhead
of the async code path.

#### NCsvPerf PackageAssets Reader Comparison Benchmarks
[NCsvPerf](https://github.com/joelverhagen/NCsvPerf) from [The fastest CSV
   parser in
   .NET](https://www.joelverhagen.com/blog/2020/12/fastest-net-csv-parsers) is a
   benchmark which in [Joel Verhagen](https://twitter.com/joelverhagen)'s own
   words was defined with:

> My goal was to find the fastest low-level CSV parser. Essentially, all I
> wanted was a library that gave me a string[] for each line where each field in
> the line was an element in the array.

What is great about this work is it tests a whole of 35 different libraries and
approaches to this. Providing a great overview of those and their performance on
this specific scenario. Given Sylvan is the fastest of those it is used as the
one to beat here, while CsvHelper is used to compare to the most commonly used
library.

The source used for this benchmark [PackageAssetsBench.cs](src/Sep.ComparisonBenchmarks/PackageAssetsBench.cs) is a
[PackageAssets.csv](https://raw.githubusercontent.com/joelverhagen/NCsvPerf/main/NCsvPerf/TestData/PackageAssets.csv)
with NuGet package information in 25 columns with rows like:
```text
75fcf875-017d-4579-bfd9-791d3e6767f0,2020-11-28T01:50:41.2449947+00:00,Akinzekeel.BlazorGrid,0.9.1-preview,2020-11-27T22:42:54.3100000+00:00,AvailableAssets,RuntimeAssemblies,,,net5.0,,,,,,lib/net5.0/BlazorGrid.dll,BlazorGrid.dll,.dll,lib,net5.0,.NETCoreApp,5.0.0.0,,,0.0.0.0
75fcf875-017d-4579-bfd9-791d3e6767f0,2020-11-28T01:50:41.2449947+00:00,Akinzekeel.BlazorGrid,0.9.1-preview,2020-11-27T22:42:54.3100000+00:00,AvailableAssets,CompileLibAssemblies,,,net5.0,,,,,,lib/net5.0/BlazorGrid.dll,BlazorGrid.dll,.dll,lib,net5.0,.NETCoreApp,5.0.0.0,,,0.0.0.0
75fcf875-017d-4579-bfd9-791d3e6767f0,2020-11-28T01:50:41.2449947+00:00,Akinzekeel.BlazorGrid,0.9.1-preview,2020-11-27T22:42:54.3100000+00:00,AvailableAssets,ResourceAssemblies,,,net5.0,,,,,,lib/net5.0/de/BlazorGrid.resources.dll,BlazorGrid.resources.dll,.dll,lib,net5.0,.NETCoreApp,5.0.0.0,,,0.0.0.0
75fcf875-017d-4579-bfd9-791d3e6767f0,2020-11-28T01:50:41.2449947+00:00,Akinzekeel.BlazorGrid,0.9.1-preview,2020-11-27T22:42:54.3100000+00:00,AvailableAssets,MSBuildFiles,,,any,,,,,,build/Microsoft.AspNetCore.StaticWebAssets.props,Microsoft.AspNetCore.StaticWebAssets.props,.props,build,any,Any,0.0.0.0,,,0.0.0.0
75fcf875-017d-4579-bfd9-791d3e6767f0,2020-11-28T01:50:41.2449947+00:00,Akinzekeel.BlazorGrid,0.9.1-preview,2020-11-27T22:42:54.3100000+00:00,AvailableAssets,MSBuildFiles,,,any,,,,,,build/Akinzekeel.BlazorGrid.props,Akinzekeel.BlazorGrid.props,.props,build,any,Any,0.0.0.0,,,0.0.0.0
```
For `Scope = Asset` the columns are parsed into a
[`PackageAsset`](src/Sep.ComparisonBenchmarks/PackageAsset.cs) class, which
consists of 25 properties of which 22 are `string`s. Each asset is accumulated
into a `List<PackageAsset>`. Each column is accessed as a `string` regardless.

This means this benchmark is dominated by turning columns into `string`s for the
decently fast parsers. Hence, the fastest libraries in this test employ string
pooling. That is, basically a custom dictionary from `ReadOnlySpan<char>` to
`string`, which avoids allocating a new `string` for repeated values. And as can
be seen in the csv-file there are a lot of repeated values. Both Sylvan and
CsvHelper do this in the benchmark. So does Sep and as with Sep this is an
optional configuration that has to be explicitly enable. For Sep this means the
reader is created with something like:
```csharp
using var reader = Sep.Reader(o => o with
{
    HasHeader = false,
    CreateToString = SepToString.PoolPerCol(maximumStringLength: 128),
})
.From(CreateReader());
```
What is unique for Sep is that it allows defining a pool per column e.g. via
`SepToString.PoolPerCol(...)`. This is based on the fact
that often each column has its own set of values or strings that may be repeated
without any overlap to other columns. This also allows one to define per column
specific handling of `ToString` behavior. Whether to pool or not. Or even to use
a statically defined pool.

Sep supports unescaping via an option, see [SepReaderOptions](#sepreaderoptions)
and [Unescaping](#unescaping). Therefore, Sep has two methods being tested. The
default `Sep` without unescaping and `Sep_Unescape` where unescaping is enabled.
Note that only if there are quotes will there be any unescaping, but to support
unescape one has to track extra state during parsing which means there is a
slight cost no matter what, most notably for the `Cols` scope.

##### PackageAssets Benchmark Results
For pure parsing Sep minimizes allocations through extensive use of pooling and
the `ArrayPool<T>`.

This is in many aspects due to Sep having extremely optimized string pooling and
optimized hashing of `ReadOnlySpan<char>`, and thus not really due to the
csv-parsing itself, since that is not a big part of the time consumed. At least
not for a decently fast csv-parser.

###### AMD.EPYC.7763 - PackageAssets Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     4.035 ms |  1.00 |  29 | 7232.4 |   80.7 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     4.099 ms |  1.02 |  29 | 7119.7 |   82.0 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     4.367 ms |  1.08 |  29 | 6682.0 |   87.3 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |     5.057 ms |  1.26 |  29 | 5770.7 |  101.1 |      8659 B |       30.07 |
| CsvHelper    | Row   | 50000   |     6.221 ms |  1.54 |  29 | 4690.9 |  124.4 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     5.083 ms |  1.00 |  29 | 5741.0 |  101.7 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     5.907 ms |  1.16 |  29 | 4940.0 |  118.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |     8.309 ms |  1.64 |  29 | 3511.9 |  166.2 |      8660 B |       30.07 |
| CsvHelper    | Cols  | 50000   |    24.215 ms |  4.76 |  29 | 1205.1 |  484.3 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    42.552 ms |  1.00 |  29 |  685.8 |  851.0 |  14133917 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    28.246 ms |  0.66 |  29 | 1033.1 |  564.9 |  14220810 B |        1.01 |
| Sylvan___    | Asset | 50000   |    50.678 ms |  1.19 |  29 |  575.8 | 1013.6 |  14297074 B |        1.01 |
| CsvHelper    | Asset | 50000   |    47.163 ms |  1.11 |  29 |  618.7 |  943.3 |  15112520 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   922.401 ms |  1.00 | 583 |  632.9 |  922.4 | 273067296 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   539.278 ms |  0.58 | 583 | 1082.5 |  539.3 | 283816640 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,087.523 ms |  1.18 | 583 |  536.8 | 1087.5 | 273228840 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,029.218 ms |  1.12 | 583 |  567.2 | 1029.2 | 274048008 B |        1.00 |

###### AMD.EPYC.9V45 - PackageAssets Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   1.985 ms |  1.00 |  29 | 14649.3 |   39.7 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.119 ms |  1.07 |  29 | 13725.6 |   42.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   2.433 ms |  1.23 |  29 | 11956.0 |   48.7 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   3.026 ms |  1.53 |  29 |  9612.7 |   60.5 |      8658 B |       30.06 |
| CsvHelper    | Row   | 50000   |   3.033 ms |  1.53 |  29 |  9591.4 |   60.7 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   2.812 ms |  1.00 |  29 | 10343.5 |   56.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   4.026 ms |  1.43 |  29 |  7224.7 |   80.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   4.676 ms |  1.66 |  29 |  6219.6 |   93.5 |      8659 B |       30.07 |
| CsvHelper    | Cols  | 50000   |  13.112 ms |  4.66 |  29 |  2218.3 |  262.2 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  31.380 ms |  1.00 |  29 |   926.9 |  627.6 |  14132914 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  18.372 ms |  0.59 |  29 |  1583.1 |  367.4 |  14221870 B |        1.01 |
| Sylvan___    | Asset | 50000   |  34.927 ms |  1.11 |  29 |   832.8 |  698.5 |  14297251 B |        1.01 |
| CsvHelper    | Asset | 50000   |  30.390 ms |  0.97 |  29 |   957.1 |  607.8 |  15112540 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 558.010 ms |  1.00 | 581 |  1042.8 |  558.0 | 273067392 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 362.623 ms |  0.65 | 581 |  1604.6 |  362.6 | 285115688 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 696.792 ms |  1.25 | 581 |   835.1 |  696.8 | 273228728 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 599.730 ms |  1.07 | 581 |   970.2 |  599.7 | 274048040 B |        1.00 |

###### AMD.Ryzen.9.9950X3D2 - PackageAssets Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   1.062 ms |  1.00 |  29 | 27489.5 |   21.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   1.088 ms |  1.02 |  29 | 26828.9 |   21.8 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   1.323 ms |  1.25 |  29 | 22063.8 |   26.5 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |   1.828 ms |  1.72 |  29 | 15967.0 |   36.6 |      8657 B |       30.06 |
| CsvHelper    | Row   | 50000   |   1.671 ms |  1.57 |  29 | 17465.6 |   33.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   1.611 ms |  1.00 |  29 | 18119.1 |   32.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   2.253 ms |  1.40 |  29 | 12951.3 |   45.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |   3.152 ms |  1.96 |  29 |  9257.2 |   63.0 |      8658 B |       30.06 |
| CsvHelper    | Cols  | 50000   |  10.041 ms |  6.23 |  29 |  2906.3 |  200.8 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  19.662 ms |  1.00 |  29 |  1484.1 |  393.2 |  14132415 B |        1.00 |
| Sep_MT___    | Asset | 50000   |   8.240 ms |  0.42 |  29 |  3541.6 |  164.8 |  14304020 B |        1.01 |
| Sylvan___    | Asset | 50000   |  25.686 ms |  1.31 |  29 |  1136.1 |  513.7 |  14296780 B |        1.01 |
| CsvHelper    | Asset | 50000   |  23.284 ms |  1.18 |  29 |  1253.3 |  465.7 |  15111684 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 396.801 ms |  1.00 | 583 |  1471.2 |  396.8 | 273063080 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 170.291 ms |  0.43 | 583 |  3428.1 |  170.3 | 275398348 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 476.617 ms |  1.20 | 583 |  1224.8 |  476.6 | 273226592 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 448.415 ms |  1.13 | 583 |  1301.9 |  448.4 | 274041960 B |        1.00 |

###### Apple.M1.(Virtual) - PackageAssets Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     3.553 ms |  1.00 |  29 | 8185.2 |   71.1 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.923 ms |  1.11 |  29 | 7414.3 |   78.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.348 ms |  0.95 |  29 | 8688.0 |   67.0 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    22.464 ms |  6.35 |  29 | 1294.8 |  449.3 |      7476 B |       25.96 |
| CsvHelper    | Row   | 50000   |     7.370 ms |  2.08 |  29 | 3946.7 |  147.4 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     4.443 ms |  1.00 |  29 | 6546.2 |   88.9 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     4.865 ms |  1.10 |  29 | 5978.9 |   97.3 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    22.809 ms |  5.14 |  29 | 1275.2 |  456.2 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    17.435 ms |  3.93 |  29 | 1668.3 |  348.7 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    40.746 ms |  1.00 |  29 |  713.8 |  814.9 |  14133814 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    35.974 ms |  0.88 |  29 |  808.5 |  719.5 |  14253008 B |        1.01 |
| Sylvan___    | Asset | 50000   |    64.134 ms |  1.58 |  29 |  453.5 | 1282.7 |  14296201 B |        1.01 |
| CsvHelper    | Asset | 50000   |    45.561 ms |  1.12 |  29 |  638.4 |  911.2 |  15112555 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   711.334 ms |  1.00 | 581 |  818.0 |  711.3 | 273069464 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   459.259 ms |  0.65 | 581 | 1267.0 |  459.3 | 284202344 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,152.363 ms |  1.62 | 581 |  504.9 | 1152.4 | 273228688 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   752.526 ms |  1.06 | 581 |  773.2 |  752.5 | 274047160 B |        1.00 |

###### Apple.M2.Pro.(Virtual) - PackageAssets Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     3.011 ms |  1.00 |  29 | 9661.4 |   60.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     3.057 ms |  1.02 |  29 | 9513.5 |   61.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     3.054 ms |  1.01 |  29 | 9523.3 |   61.1 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    18.353 ms |  6.10 |  29 | 1584.8 |  367.1 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |     6.899 ms |  2.29 |  29 | 4215.9 |  138.0 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     4.266 ms |  1.00 |  29 | 6817.4 |   85.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     4.885 ms |  1.15 |  29 | 5954.3 |   97.7 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    21.860 ms |  5.13 |  29 | 1330.6 |  437.2 |      7477 B |       25.96 |
| CsvHelper    | Cols  | 50000   |    18.161 ms |  4.26 |  29 | 1601.6 |  363.2 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    40.105 ms |  1.00 |  29 |  725.2 |  802.1 |  14133184 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    33.864 ms |  0.85 |  29 |  858.9 |  677.3 |  14270578 B |        1.01 |
| Sylvan___    | Asset | 50000   |    61.812 ms |  1.55 |  29 |  470.6 | 1236.2 |  14296227 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.298 ms |  1.09 |  29 |  671.8 |  866.0 |  15112562 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   721.960 ms |  1.00 | 581 |  806.0 |  722.0 | 273069384 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   425.894 ms |  0.59 | 581 | 1366.2 |  425.9 | 284521584 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,148.618 ms |  1.59 | 581 |  506.6 | 1148.6 | 273228680 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   727.604 ms |  1.01 | 581 |  799.7 |  727.6 | 274047120 B |        1.00 |

###### Cobalt.100 - PackageAssets Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.392 ms |  1.00 |  29 | 5412.3 |  107.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.376 ms |  1.00 |  29 | 5428.3 |  107.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.274 ms |  0.98 |  29 | 5532.9 |  105.5 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.812 ms |  3.68 |  29 | 1472.9 |  396.2 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.738 ms |  2.36 |  29 | 2290.9 |  254.8 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.560 ms |  1.00 |  29 | 4448.1 |  131.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.533 ms |  1.15 |  29 | 3873.7 |  150.7 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.355 ms |  3.56 |  29 | 1249.5 |  467.1 |      7477 B |       25.96 |
| CsvHelper    | Cols  | 50000   |    27.982 ms |  4.27 |  29 | 1042.8 |  559.6 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    48.563 ms |  1.00 |  29 |  600.9 |  971.3 |  14134146 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    30.675 ms |  0.63 |  29 |  951.3 |  613.5 |  14228546 B |        1.01 |
| Sylvan___    | Asset | 50000   |    64.322 ms |  1.33 |  29 |  453.7 | 1286.4 |  14296200 B |        1.01 |
| CsvHelper    | Asset | 50000   |    51.946 ms |  1.07 |  29 |  561.8 | 1038.9 |  15112567 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   898.151 ms |  1.00 | 583 |  650.0 |  898.2 | 273069368 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   445.859 ms |  0.50 | 583 | 1309.3 |  445.9 | 282658112 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,313.035 ms |  1.46 | 583 |  444.6 | 1313.0 | 273228912 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,065.094 ms |  1.19 | 583 |  548.1 | 1065.1 | 274047376 B |        1.00 |

###### Neoverse-N2 - PackageAssets Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.332 ms |  1.00 |  29 | 5454.8 |  106.6 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.538 ms |  1.04 |  29 | 5252.2 |  110.8 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     5.485 ms |  1.03 |  29 | 5302.5 |  109.7 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    19.775 ms |  3.71 |  29 | 1470.8 |  395.5 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    12.725 ms |  2.39 |  29 | 2285.7 |  254.5 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.973 ms |  1.00 |  29 | 4171.0 |  139.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     7.812 ms |  1.12 |  29 | 3723.1 |  156.2 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.448 ms |  3.36 |  29 | 1240.4 |  469.0 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    27.887 ms |  4.00 |  29 | 1043.0 |  557.7 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    35.034 ms |  1.00 |  29 |  830.2 |  700.7 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    18.954 ms |  0.54 |  29 | 1534.5 |  379.1 |  14191654 B |        1.00 |
| Sylvan___    | Asset | 50000   |    57.058 ms |  1.63 |  29 |  509.8 | 1141.2 |  14295531 B |        1.01 |
| CsvHelper    | Asset | 50000   |    43.245 ms |  1.23 |  29 |  672.6 |  864.9 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   787.253 ms |  1.00 | 581 |  739.1 |  787.3 | 273063112 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   381.896 ms |  0.49 | 581 | 1523.7 |  381.9 | 282522704 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,229.113 ms |  1.56 | 581 |  473.4 | 1229.1 | 273225624 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   964.597 ms |  1.23 | 581 |  603.2 |  964.6 | 274042080 B |        1.00 |

###### Neoverse-V3 - PackageAssets Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   4.909 ms |  1.00 |  29 | 5924.9 |   98.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   4.796 ms |  0.98 |  29 | 6064.1 |   95.9 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   4.543 ms |  0.93 |  29 | 6402.5 |   90.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |  14.055 ms |  2.86 |  29 | 2069.5 |  281.1 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |  10.221 ms |  2.08 |  29 | 2845.8 |  204.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   5.409 ms |  1.00 |  29 | 5377.0 |  108.2 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   6.073 ms |  1.12 |  29 | 4789.7 |  121.5 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |  16.307 ms |  3.02 |  29 | 1783.7 |  326.1 |      7470 B |       25.94 |
| CsvHelper    | Cols  | 50000   |  23.220 ms |  4.29 |  29 | 1252.6 |  464.4 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  33.132 ms |  1.00 |  29 |  877.9 |  662.6 |  14132382 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  15.230 ms |  0.46 |  29 | 1909.7 |  304.6 |  14200852 B |        1.00 |
| Sylvan___    | Asset | 50000   |  45.906 ms |  1.39 |  29 |  633.6 |  918.1 |  14295541 B |        1.01 |
| CsvHelper    | Asset | 50000   |  38.973 ms |  1.18 |  29 |  746.3 |  779.5 |  15111568 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 607.872 ms |  1.00 | 581 |  957.2 |  607.9 | 273063040 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 304.787 ms |  0.50 | 581 | 1909.1 |  304.8 | 283358912 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 928.533 ms |  1.53 | 581 |  626.7 |  928.5 | 273225448 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 787.891 ms |  1.30 | 581 |  738.5 |  787.9 | 274042104 B |        1.00 |


##### PackageAssets Benchmark Results (SERVER GC)
The package assets benchmark (Scope `Asset`) has a very high base load in the
form of the accumulated instances of `PackageAsset` and since Sep is so fast the
GC becomes a significant bottleneck for the benchmark, especially for
multi-threaded parsing. Switching to [SERVER
GC](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/workstation-server-gc)
can, therefore, provide significant speedup as can be seen below.

###### AMD.EPYC.7763 - PackageAssets Benchmark Results (SERVER GC) (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  34.16 ms |  1.00 |  29 |  854.2 |  683.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  16.98 ms |  0.50 |  29 | 1718.6 |  339.6 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  42.33 ms |  1.24 |  29 |  689.3 |  846.7 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  41.52 ms |  1.22 |  29 |  702.7 |  830.5 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 672.42 ms |  1.00 | 583 |  868.2 |  672.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 344.74 ms |  0.51 | 583 | 1693.4 |  344.7 | 269.58 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 860.44 ms |  1.28 | 583 |  678.5 |  860.4 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 803.56 ms |  1.20 | 583 |  726.5 |  803.6 | 261.35 MB |        1.00 |

###### AMD.EPYC.9V45 - PackageAssets Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  21.12 ms |  1.00 |  29 | 1377.2 |  422.4 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  10.11 ms |  0.48 |  29 | 2877.7 |  202.1 |  13.56 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  26.62 ms |  1.26 |  29 | 1092.5 |  532.5 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  22.13 ms |  1.05 |  29 | 1314.4 |  442.6 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 391.45 ms |  1.00 | 581 | 1486.5 |  391.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 189.34 ms |  0.48 | 581 | 3073.3 |  189.3 | 270.15 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 561.92 ms |  1.44 | 581 | 1035.5 |  561.9 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 444.61 ms |  1.14 | 581 | 1308.7 |  444.6 | 261.35 MB |        1.00 |

###### AMD.Ryzen.9.9950X3D2 - PackageAssets Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|--------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  13.797 ms |  1.00 |  29 |  2115.0 |  275.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   2.898 ms |  0.21 |  29 | 10068.4 |   58.0 |  13.64 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  18.663 ms |  1.35 |  29 |  1563.6 |  373.3 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  16.366 ms |  1.19 |  29 |  1783.0 |  327.3 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |         |        |           |             |
| Sep______ | Asset | 1000000 | 279.547 ms |  1.00 | 583 |  2088.3 |  279.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |  49.284 ms |  0.18 | 583 | 11845.3 |   49.3 | 261.58 MB |        1.00 |
| Sylvan___ | Asset | 1000000 | 376.290 ms |  1.35 | 583 |  1551.4 |  376.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 328.993 ms |  1.18 | 583 |  1774.5 |  329.0 | 261.35 MB |        1.00 |

###### Apple.M1.(Virtual) - PackageAssets Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    26.09 ms |  1.00 |  29 | 1114.7 |  521.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    16.33 ms |  0.63 |  29 | 1781.5 |  326.5 |  13.58 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    52.00 ms |  2.00 |  29 |  559.3 | 1040.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    37.44 ms |  1.44 |  29 |  776.9 |  748.7 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   716.48 ms |  1.00 | 581 |  812.1 |  716.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   317.34 ms |  0.45 | 581 | 1833.6 |  317.3 | 274.95 MB |        1.06 |
| Sylvan___ | Asset | 1000000 | 1,121.53 ms |  1.60 | 581 |  518.8 | 1121.5 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   615.28 ms |  0.88 | 581 |  945.7 |  615.3 | 261.35 MB |        1.00 |

###### Apple.M2.Pro.(Virtual) - PackageAssets Benchmark Results (SERVER GC) (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    25.65 ms |  1.00 |  29 | 1134.0 |  513.0 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    10.23 ms |  0.40 |  29 | 2842.2 |  204.7 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.09 ms |  2.11 |  29 |  537.7 | 1081.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    30.12 ms |  1.17 |  29 |  965.7 |  602.4 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   522.54 ms |  1.00 | 581 | 1113.6 |  522.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   129.54 ms |  0.25 | 581 | 4491.9 |  129.5 | 267.01 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,057.15 ms |  2.03 | 581 |  550.4 | 1057.1 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   536.69 ms |  1.03 | 581 | 1084.2 |  536.7 | 261.35 MB |        1.00 |

###### Cobalt.100 - PackageAssets Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    33.13 ms |  1.00 |  29 |  880.7 |  662.7 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    11.36 ms |  0.34 |  29 | 2569.4 |  227.1 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.29 ms |  1.64 |  29 |  537.5 | 1085.9 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    42.83 ms |  1.29 |  29 |  681.3 |  856.7 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   683.24 ms |  1.00 | 583 |  854.4 |  683.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   202.05 ms |  0.30 | 583 | 2889.3 |  202.0 | 268.02 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,098.33 ms |  1.61 | 583 |  531.5 | 1098.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   854.49 ms |  1.25 | 583 |  683.2 |  854.5 | 261.35 MB |        1.00 |

###### Neoverse-N2 - PackageAssets Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    32.82 ms |  1.00 |  29 |  886.3 |  656.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.33 ms |  0.38 |  29 | 2358.4 |  246.7 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    54.24 ms |  1.65 |  29 |  536.3 | 1084.7 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    41.81 ms |  1.27 |  29 |  695.7 |  836.2 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   660.52 ms |  1.00 | 581 |  880.9 |  660.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   217.70 ms |  0.33 | 581 | 2672.8 |  217.7 | 267.76 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 1,086.32 ms |  1.64 | 581 |  535.6 | 1086.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   828.87 ms |  1.25 | 581 |  702.0 |  828.9 | 261.35 MB |        1.00 |

###### Neoverse-V3 - PackageAssets Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  23.159 ms |  1.00 |  29 | 1255.9 |  463.2 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   9.102 ms |  0.39 |  29 | 3195.6 |  182.0 |  13.54 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  39.239 ms |  1.69 |  29 |  741.2 |  784.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  32.021 ms |  1.38 |  29 |  908.3 |  640.4 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 489.361 ms |  1.00 | 581 | 1189.1 |  489.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 162.918 ms |  0.33 | 581 | 3571.6 |  162.9 | 267.55 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 809.692 ms |  1.65 | 581 |  718.6 |  809.7 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 656.415 ms |  1.34 | 581 |  886.4 |  656.4 | 261.35 MB |        1.00 |


##### PackageAssets with Quotes Benchmark Results
`NCsvPerf` does not examine performance in the face of quotes in the csv. This
is relevant since some libraries like Sylvan will revert to a slower (not SIMD
vectorized) parsing code path if it encounters quotes. Sep was designed to
always use SIMD vectorization no matter what.

Since there are two extra `char`s to handle per column, it does have a
significant impact on performance, no matter what though. This is expected when
looking at the numbers. For each row of 25 columns, there are 24 separators
(here `,`) and one set of line endings (here `\r\n`). That's 26 characters.
Adding quotes around each of the 25 columns will add 50 characters or almost
triple the total to 76.

###### AMD.EPYC.7763 - PackageAssets with Quotes Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.451 ms |  1.00 |  33 | 4479.5 |  149.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.622 ms |  1.02 |  33 | 4378.8 |  152.4 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     8.094 ms |  1.09 |  33 | 4123.7 |  161.9 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    24.471 ms |  3.28 |  33 | 1363.9 |  489.4 |      8670 B |       30.10 |
| CsvHelper    | Row   | 50000   |    10.351 ms |  1.39 |  33 | 3224.7 |  207.0 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     8.772 ms |  1.00 |  33 | 3804.8 |  175.4 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    11.313 ms |  1.29 |  33 | 2950.4 |  226.3 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    29.036 ms |  3.31 |  33 | 1149.5 |  580.7 |      8673 B |       30.11 |
| CsvHelper    | Cols  | 50000   |    31.281 ms |  3.57 |  33 | 1067.0 |  625.6 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    50.097 ms |  1.00 |  33 |  666.3 | 1001.9 |  14132847 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    32.717 ms |  0.65 |  33 | 1020.2 |  654.3 |  14195552 B |        1.00 |
| Sylvan___    | Asset | 50000   |    70.420 ms |  1.41 |  33 |  474.0 | 1408.4 |  14297022 B |        1.01 |
| CsvHelper    | Asset | 50000   |    58.020 ms |  1.16 |  33 |  575.3 | 1160.4 |  15112661 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 1,016.106 ms |  1.00 | 667 |  657.1 | 1016.1 | 273067216 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   604.291 ms |  0.59 | 667 | 1104.9 |  604.3 | 283225024 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,482.327 ms |  1.46 | 667 |  450.4 | 1482.3 | 273228872 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,173.731 ms |  1.16 | 667 |  568.9 | 1173.7 | 274045528 B |        1.00 |

###### AMD.EPYC.9V45 - PackageAssets with Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   3.542 ms |  1.00 |  33 | 9396.6 |   70.8 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   3.631 ms |  1.03 |  33 | 9165.0 |   72.6 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   4.031 ms |  1.14 |  33 | 8257.0 |   80.6 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |  14.086 ms |  3.98 |  33 | 2362.7 |  281.7 |      8662 B |       30.08 |
| CsvHelper    | Row   | 50000   |   4.344 ms |  1.23 |  33 | 7661.9 |   86.9 |      1272 B |        4.42 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |   4.282 ms |  1.00 |  33 | 7772.5 |   85.6 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   5.746 ms |  1.34 |  33 | 5792.3 |  114.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |  16.982 ms |  3.97 |  33 | 1959.9 |  339.6 |      8662 B |       30.08 |
| CsvHelper    | Cols  | 50000   |  15.935 ms |  3.72 |  33 | 2088.6 |  318.7 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |  31.831 ms |  1.00 |  33 | 1045.6 |  636.6 |  14132908 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  19.570 ms |  0.62 |  33 | 1700.6 |  391.4 |  14222202 B |        1.01 |
| Sylvan___    | Asset | 50000   |  45.724 ms |  1.44 |  33 |  727.9 |  914.5 |  14297097 B |        1.01 |
| CsvHelper    | Asset | 50000   |  33.986 ms |  1.07 |  33 |  979.3 |  679.7 |  15112718 B |        1.07 |
|              |       |         |            |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 | 620.509 ms |  1.00 | 665 | 1073.0 |  620.5 | 273067192 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 399.421 ms |  0.64 | 665 | 1666.9 |  399.4 | 282635568 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 916.133 ms |  1.48 | 665 |  726.7 |  916.1 | 273228680 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 669.510 ms |  1.08 | 665 |  994.5 |  669.5 | 274045760 B |        1.00 |

###### AMD.Ryzen.9.9950X3D2 - PackageAssets with Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean       | Ratio | MB  | MB/s    | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-----------:|------:|----:|--------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |   2.228 ms |  1.00 |  33 | 14977.9 |   44.6 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |   2.253 ms |  1.01 |  33 | 14816.7 |   45.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |   2.660 ms |  1.19 |  33 | 12549.0 |   53.2 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |  10.671 ms |  4.79 |  33 |  3127.7 |  213.4 |      8660 B |       30.07 |
| CsvHelper    | Row   | 50000   |   2.822 ms |  1.27 |  33 | 11827.8 |   56.4 |      1272 B |        4.42 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Cols  | 50000   |   2.770 ms |  1.00 |  33 | 12050.2 |   55.4 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |   3.897 ms |  1.41 |  33 |  8564.0 |   77.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |  12.538 ms |  4.53 |  33 |  2662.1 |  250.8 |      8662 B |       30.08 |
| CsvHelper    | Cols  | 50000   |  12.758 ms |  4.61 |  33 |  2616.1 |  255.2 |   1262632 B |    4,384.14 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 50000   |  21.489 ms |  1.00 |  33 |  1553.2 |  429.8 |  14132389 B |        1.00 |
| Sep_MT___    | Asset | 50000   |  10.212 ms |  0.48 |  33 |  3268.5 |  204.2 |  14302910 B |        1.01 |
| Sylvan___    | Asset | 50000   |  33.161 ms |  1.54 |  33 |  1006.5 |  663.2 |  14296726 B |        1.01 |
| CsvHelper    | Asset | 50000   |  25.804 ms |  1.20 |  33 |  1293.5 |  516.1 |  15111672 B |        1.07 |
|              |       |         |            |       |     |         |        |             |             |
| Sep______    | Asset | 1000000 | 436.083 ms |  1.00 | 667 |  1531.1 |  436.1 | 273063040 B |        1.00 |
| Sep_MT___    | Asset | 1000000 | 204.385 ms |  0.47 | 667 |  3266.9 |  204.4 | 275968428 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 657.610 ms |  1.51 | 667 |  1015.4 |  657.6 | 273226808 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 511.984 ms |  1.18 | 667 |  1304.2 |  512.0 | 274042120 B |        1.00 |

###### Apple.M1.(Virtual) - PackageAssets with Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.350 ms |  1.00 |  33 | 6220.6 |  107.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.407 ms |  1.01 |  33 | 6155.2 |  108.1 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     7.169 ms |  1.34 |  33 | 4642.7 |  143.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    20.811 ms |  3.89 |  33 | 1599.2 |  416.2 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    10.993 ms |  2.05 |  33 | 3027.7 |  219.9 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.616 ms |  1.00 |  33 | 5030.3 |  132.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     9.302 ms |  1.41 |  33 | 3577.9 |  186.0 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.768 ms |  3.59 |  33 | 1400.3 |  475.4 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    26.162 ms |  3.96 |  33 | 1272.2 |  523.2 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    43.642 ms |  1.00 |  33 |  762.6 |  872.8 |  14133169 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    33.684 ms |  0.77 |  33 |  988.1 |  673.7 |  14309051 B |        1.01 |
| Sylvan___    | Asset | 50000   |    62.644 ms |  1.44 |  33 |  531.3 | 1252.9 |  14296219 B |        1.01 |
| CsvHelper    | Asset | 50000   |    53.541 ms |  1.23 |  33 |  621.6 | 1070.8 |  15112460 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   777.393 ms |  1.00 | 665 |  856.5 |  777.4 | 273069168 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   494.332 ms |  0.64 | 665 | 1346.9 |  494.3 | 284027648 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,232.204 ms |  1.59 | 665 |  540.3 | 1232.2 | 273228584 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   904.741 ms |  1.16 | 665 |  735.9 |  904.7 | 274047152 B |        1.00 |

###### Apple.M2.Pro.(Virtual) - PackageAssets with Quotes Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     5.408 ms |  1.00 |  33 | 6154.4 |  108.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     5.395 ms |  1.00 |  33 | 6168.8 |  107.9 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     7.379 ms |  1.36 |  33 | 4510.6 |  147.6 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.198 ms |  3.92 |  33 | 1570.0 |  424.0 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    11.246 ms |  2.08 |  33 | 2959.4 |  224.9 |      1264 B |        4.39 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     6.727 ms |  1.00 |  33 | 4947.4 |  134.5 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |     9.266 ms |  1.38 |  33 | 3592.0 |  185.3 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    23.624 ms |  3.52 |  33 | 1408.8 |  472.5 |      7478 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    26.937 ms |  4.01 |  33 | 1235.5 |  538.7 |   1262624 B |    4,384.11 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    44.260 ms |  1.00 |  33 |  752.0 |  885.2 |  14133151 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    35.951 ms |  0.81 |  33 |  925.8 |  719.0 |  14248068 B |        1.01 |
| Sylvan___    | Asset | 50000   |    61.259 ms |  1.39 |  33 |  543.3 | 1225.2 |  14296224 B |        1.01 |
| CsvHelper    | Asset | 50000   |    50.410 ms |  1.14 |  33 |  660.2 | 1008.2 |  15112468 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   799.532 ms |  1.00 | 665 |  832.7 |  799.5 | 273069304 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   460.625 ms |  0.58 | 665 | 1445.4 |  460.6 | 282657704 B |        1.04 |
| Sylvan___    | Asset | 1000000 | 1,204.471 ms |  1.51 | 665 |  552.8 | 1204.5 | 273228544 B |        1.00 |
| CsvHelper    | Asset | 1000000 |   968.121 ms |  1.21 | 665 |  687.7 |  968.1 | 274047248 B |        1.00 |

###### Cobalt.100 - PackageAssets with Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.269 ms |  1.00 |  33 | 4592.0 |  145.4 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.866 ms |  1.08 |  33 | 4243.3 |  157.3 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     9.468 ms |  1.30 |  33 | 3525.4 |  189.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.917 ms |  3.02 |  33 | 1522.9 |  438.3 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    19.681 ms |  2.71 |  33 | 1695.9 |  393.6 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     9.251 ms |  1.00 |  33 | 3607.9 |  185.0 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    12.294 ms |  1.33 |  33 | 2714.9 |  245.9 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    26.018 ms |  2.81 |  33 | 1282.9 |  520.4 |      7480 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.548 ms |  4.71 |  33 |  766.4 |  871.0 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    50.571 ms |  1.00 |  33 |  660.0 | 1011.4 |  14133151 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    30.912 ms |  0.61 |  33 | 1079.7 |  618.2 |  14226393 B |        1.01 |
| Sylvan___    | Asset | 50000   |    66.225 ms |  1.31 |  33 |  504.0 | 1324.5 |  14296160 B |        1.01 |
| CsvHelper    | Asset | 50000   |    66.799 ms |  1.32 |  33 |  499.7 | 1336.0 |  15112440 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   993.338 ms |  1.00 | 667 |  672.2 |  993.3 | 273069496 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   473.945 ms |  0.48 | 667 | 1408.8 |  473.9 | 281087472 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,352.791 ms |  1.36 | 667 |  493.6 | 1352.8 | 273228632 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,390.613 ms |  1.40 | 667 |  480.2 | 1390.6 | 274047416 B |        1.00 |

###### Neoverse-N2 - PackageAssets with Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     7.251 ms |  1.00 |  33 | 4589.8 |  145.0 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     7.395 ms |  1.02 |  33 | 4500.8 |  147.9 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     9.099 ms |  1.26 |  33 | 3657.9 |  182.0 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    21.214 ms |  2.93 |  33 | 1568.9 |  424.3 |      7477 B |       25.96 |
| CsvHelper    | Row   | 50000   |    18.592 ms |  2.57 |  33 | 1790.1 |  371.8 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     8.316 ms |  1.00 |  33 | 4002.0 |  166.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    11.499 ms |  1.38 |  33 | 2894.4 |  230.0 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    25.549 ms |  3.07 |  33 | 1302.7 |  511.0 |      7479 B |       25.97 |
| CsvHelper    | Cols  | 50000   |    43.157 ms |  5.19 |  33 |  771.2 |  863.1 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    39.321 ms |  1.00 |  33 |  846.4 |  786.4 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    21.349 ms |  0.54 |  33 | 1559.0 |  427.0 |  14189866 B |        1.00 |
| Sylvan___    | Asset | 50000   |    58.446 ms |  1.49 |  33 |  569.4 | 1168.9 |  14295507 B |        1.01 |
| CsvHelper    | Asset | 50000   |    60.212 ms |  1.53 |  33 |  552.7 | 1204.2 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   882.616 ms |  1.00 | 665 |  754.3 |  882.6 | 273063016 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   380.689 ms |  0.43 | 665 | 1748.9 |  380.7 | 276429232 B |        1.01 |
| Sylvan___    | Asset | 1000000 | 1,271.178 ms |  1.44 | 665 |  523.8 | 1271.2 | 273225536 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,283.297 ms |  1.45 | 665 |  518.8 | 1283.3 | 274042032 B |        1.00 |

###### Neoverse-V3 - PackageAssets with Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method       | Scope | Rows    | Mean         | Ratio | MB  | MB/s   | ns/row | Allocated   | Alloc Ratio |
|------------- |------ |-------- |-------------:|------:|----:|-------:|-------:|------------:|------------:|
| Sep______    | Row   | 50000   |     6.109 ms |  1.00 |  33 | 5448.5 |  122.2 |       288 B |        1.00 |
| Sep_Async    | Row   | 50000   |     6.324 ms |  1.04 |  33 | 5263.1 |  126.5 |       288 B |        1.00 |
| Sep_Unescape | Row   | 50000   |     8.622 ms |  1.41 |  33 | 3860.2 |  172.4 |       288 B |        1.00 |
| Sylvan___    | Row   | 50000   |    16.490 ms |  2.70 |  33 | 2018.3 |  329.8 |      7470 B |       25.94 |
| CsvHelper    | Row   | 50000   |    16.552 ms |  2.71 |  33 | 2010.8 |  331.0 |      1272 B |        4.42 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Cols  | 50000   |     7.615 ms |  1.00 |  33 | 4370.8 |  152.3 |       288 B |        1.00 |
| Sep_Unescape | Cols  | 50000   |    11.007 ms |  1.45 |  33 | 3023.8 |  220.1 |       288 B |        1.00 |
| Sylvan___    | Cols  | 50000   |    20.412 ms |  2.68 |  33 | 1630.5 |  408.2 |      7470 B |       25.94 |
| CsvHelper    | Cols  | 50000   |    34.989 ms |  4.60 |  33 |  951.2 |  699.8 |   1262632 B |    4,384.14 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 50000   |    32.054 ms |  1.00 |  33 | 1038.3 |  641.1 |  14132256 B |        1.00 |
| Sep_MT___    | Asset | 50000   |    19.355 ms |  0.60 |  33 | 1719.6 |  387.1 |  14184618 B |        1.00 |
| Sylvan___    | Asset | 50000   |    50.161 ms |  1.56 |  33 |  663.5 | 1003.2 |  14295524 B |        1.01 |
| CsvHelper    | Asset | 50000   |    48.046 ms |  1.50 |  33 |  692.7 |  960.9 |  15111568 B |        1.07 |
|              |       |         |              |       |     |        |        |             |             |
| Sep______    | Asset | 1000000 |   707.167 ms |  1.00 | 665 |  941.5 |  707.2 | 273063080 B |        1.00 |
| Sep_MT___    | Asset | 1000000 |   355.228 ms |  0.50 | 665 | 1874.3 |  355.2 | 281579400 B |        1.03 |
| Sylvan___    | Asset | 1000000 | 1,004.619 ms |  1.42 | 665 |  662.7 | 1004.6 | 273225440 B |        1.00 |
| CsvHelper    | Asset | 1000000 | 1,021.006 ms |  1.44 | 665 |  652.1 | 1021.0 | 274042184 B |        1.00 |


##### PackageAssets with Quotes Benchmark Results (SERVER GC)
Here again are benchmark results with server garbage collection, which provides
significant speedup over workstation garbage collection.

###### AMD.EPYC.7763 - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    38.69 ms |  1.00 |  33 |  862.7 |  773.8 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    19.66 ms |  0.51 |  33 | 1697.7 |  393.2 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    61.44 ms |  1.59 |  33 |  543.2 | 1228.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    47.35 ms |  1.23 |  33 |  704.9 |  947.0 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   785.66 ms |  1.00 | 667 |  849.9 |  785.7 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   395.36 ms |  0.50 | 667 | 1688.9 |  395.4 | 266.83 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,274.77 ms |  1.62 | 667 |  523.8 | 1274.8 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   992.33 ms |  1.26 | 667 |  672.9 |  992.3 | 261.35 MB |        1.00 |

###### AMD.EPYC.9V45 - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  22.47 ms |  1.00 |  33 | 1481.5 |  449.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  11.43 ms |  0.51 |  33 | 2912.3 |  228.6 |  13.57 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  39.16 ms |  1.75 |  33 |  850.0 |  783.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  26.31 ms |  1.18 |  33 | 1264.9 |  526.2 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 443.60 ms |  1.00 | 665 | 1500.9 |  443.6 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 243.80 ms |  0.55 | 665 | 2730.9 |  243.8 | 267.18 MB |        1.03 |
| Sylvan___ | Asset | 1000000 | 772.22 ms |  1.74 | 665 |  862.2 |  772.2 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 508.35 ms |  1.15 | 665 | 1309.7 |  508.4 | 261.35 MB |        1.00 |

###### AMD.Ryzen.9.9950X3D2 - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean       | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |-----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  15.995 ms |  1.00 |  33 | 2086.7 |  319.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |   4.481 ms |  0.28 |  33 | 7448.3 |   89.6 |  13.64 MB |        1.01 |
| Sylvan___ | Asset | 50000   |  26.885 ms |  1.68 |  33 | 1241.5 |  537.7 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  19.492 ms |  1.22 |  33 | 1712.4 |  389.8 |  14.41 MB |        1.07 |
|           |       |         |            |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 324.236 ms |  1.00 | 667 | 2059.3 |  324.2 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |  74.284 ms |  0.23 | 667 | 8988.5 |   74.3 |  261.6 MB |        1.00 |
| Sylvan___ | Asset | 1000000 | 559.313 ms |  1.73 | 667 | 1193.8 |  559.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 392.269 ms |  1.21 | 667 | 1702.2 |  392.3 | 261.35 MB |        1.00 |

###### Apple.M1.(Virtual) - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    28.21 ms |  1.00 |  33 | 1180.0 |  564.1 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.36 ms |  0.44 |  33 | 2692.5 |  247.2 |  13.55 MB |        1.01 |
| Sylvan___ | Asset | 50000   |    52.77 ms |  1.87 |  33 |  630.7 | 1055.4 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    36.03 ms |  1.28 |  33 |  923.8 |  720.5 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   628.95 ms |  1.00 | 665 | 1058.6 |  629.0 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   298.68 ms |  0.48 | 665 | 2229.2 |  298.7 | 270.77 MB |        1.04 |
| Sylvan___ | Asset | 1000000 | 1,088.00 ms |  1.74 | 665 |  612.0 | 1088.0 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   768.68 ms |  1.23 | 665 |  866.2 |  768.7 | 261.35 MB |        1.00 |

###### Apple.M2.Pro.(Virtual) - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    28.05 ms |  1.00 |  33 | 1186.6 |  560.9 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    12.29 ms |  0.44 |  33 | 2707.7 |  245.8 |  13.53 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    49.64 ms |  1.77 |  33 |  670.5 |  992.8 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    33.95 ms |  1.21 |  33 |  980.3 |  679.0 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   563.44 ms |  1.00 | 665 | 1181.7 |  563.4 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   221.98 ms |  0.39 | 665 | 2999.3 |  222.0 | 261.07 MB |        1.00 |
| Sylvan___ | Asset | 1000000 | 1,131.37 ms |  2.01 | 665 |  588.5 | 1131.4 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 |   795.53 ms |  1.41 | 665 |  836.9 |  795.5 | 261.35 MB |        1.00 |

###### Cobalt.100 - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    37.92 ms |  1.00 |  33 |  880.3 |  758.3 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    14.12 ms |  0.37 |  33 | 2364.5 |  282.3 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.73 ms |  1.50 |  33 |  588.4 | 1134.5 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.80 ms |  1.55 |  33 |  567.7 | 1176.0 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   775.84 ms |  1.00 | 667 |  860.6 |  775.8 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   249.95 ms |  0.32 | 667 | 2671.4 |  249.9 |  265.4 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,157.85 ms |  1.49 | 667 |  576.7 | 1157.9 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,172.55 ms |  1.51 | 667 |  569.4 | 1172.5 | 261.35 MB |        1.00 |

###### Neoverse-N2 - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean        | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |------------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |    37.22 ms |  1.00 |  33 |  894.2 |  744.4 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |    15.62 ms |  0.42 |  33 | 2130.4 |  312.4 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |    56.93 ms |  1.53 |  33 |  584.6 | 1138.6 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |    58.13 ms |  1.56 |  33 |  572.5 | 1162.6 |  14.41 MB |        1.07 |
|           |       |         |             |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 |   752.73 ms |  1.00 | 665 |  884.5 |  752.7 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 |   240.02 ms |  0.32 | 665 | 2773.9 |  240.0 | 264.32 MB |        1.02 |
| Sylvan___ | Asset | 1000000 | 1,122.31 ms |  1.49 | 665 |  593.2 | 1122.3 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 1,152.04 ms |  1.53 | 665 |  577.9 | 1152.0 | 261.35 MB |        1.00 |

###### Neoverse-V3 - PackageAssets with Quotes Benchmark Results (SERVER GC) (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope | Rows    | Mean      | Ratio | MB  | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------ |-------- |----------:|------:|----:|-------:|-------:|----------:|------------:|
| Sep______ | Asset | 50000   |  27.96 ms |  1.00 |  33 | 1190.4 |  559.2 |  13.48 MB |        1.00 |
| Sep_MT___ | Asset | 50000   |  12.91 ms |  0.46 |  33 | 2577.4 |  258.3 |  13.52 MB |        1.00 |
| Sylvan___ | Asset | 50000   |  42.10 ms |  1.51 |  33 |  790.5 |  842.1 |  13.63 MB |        1.01 |
| CsvHelper | Asset | 50000   |  43.62 ms |  1.56 |  33 |  762.9 |  872.5 |  14.41 MB |        1.07 |
|           |       |         |           |       |     |        |        |           |             |
| Sep______ | Asset | 1000000 | 590.51 ms |  1.00 | 665 | 1127.5 |  590.5 | 260.41 MB |        1.00 |
| Sep_MT___ | Asset | 1000000 | 235.93 ms |  0.40 | 665 | 2822.0 |  235.9 | 262.46 MB |        1.01 |
| Sylvan___ | Asset | 1000000 | 864.62 ms |  1.46 | 665 |  770.0 |  864.6 | 260.57 MB |        1.00 |
| CsvHelper | Asset | 1000000 | 877.09 ms |  1.49 | 665 |  759.1 |  877.1 | 261.35 MB |        1.00 |


##### PackageAssets with Spaces and Quotes Benchmark Results

Similar to the benchmark related to quotes here spaces ` ` and quotes `"` are
added to relevant columns to benchmark impact of trimming and unescape on low
level column access. That is, basically ` " ` is prepended and appended to each
column. This will test the assumed most common case and fast path part of
trimming and unescaping in Sep.
Sylvan does not appear to support automatic trimming and is, therefore, not
included.

###### AMD.EPYC.7763 - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method                     | Scope | Rows  | Mean     | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |---------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 | 10.33 ms |  1.00 | 41 | 4042.1 |  206.7 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 15.73 ms |  1.52 | 41 | 2655.3 |  314.6 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 17.08 ms |  1.65 | 41 | 2445.3 |  341.6 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 20.43 ms |  1.98 | 41 | 2044.2 |  408.7 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 81.99 ms |  7.93 | 41 |  509.4 | 1639.8 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 88.14 ms |  8.53 | 41 |  473.9 | 1762.8 |    1264 B |        4.39 |

###### AMD.EPYC.9V45 - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  5.101 ms |  1.00 | 41 | 8170.5 |  102.0 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 |  8.469 ms |  1.66 | 41 | 4920.6 |  169.4 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 |  9.838 ms |  1.93 | 41 | 4236.1 |  196.8 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 10.670 ms |  2.09 | 41 | 3905.7 |  213.4 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 41.810 ms |  8.20 | 41 |  996.8 |  836.2 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 46.421 ms |  9.10 | 41 |  897.8 |  928.4 |    1272 B |        4.42 |

###### AMD.Ryzen.9.9950X3D2 - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  3.121 ms |  1.00 | 41 | 13383.4 |   62.4 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 |  5.944 ms |  1.90 | 41 |  7027.3 |  118.9 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 |  7.094 ms |  2.27 | 41 |  5888.4 |  141.9 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 |  7.794 ms |  2.50 | 41 |  5359.1 |  155.9 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 36.908 ms | 11.83 | 41 |  1131.7 |  738.2 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 37.229 ms | 11.93 | 41 |  1122.0 |  744.6 |    1272 B |        4.42 |

###### Apple.M1.(Virtual) - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  7.300 ms |  1.00 | 41 | 5708.7 |  146.0 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 11.042 ms |  1.51 | 41 | 3774.1 |  220.8 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.636 ms |  1.87 | 41 | 3056.3 |  272.7 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 14.510 ms |  1.99 | 41 | 2872.2 |  290.2 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 63.024 ms |  8.63 | 41 |  661.2 | 1260.5 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 65.986 ms |  9.04 | 41 |  631.6 | 1319.7 |    1272 B |        4.42 |

###### Apple.M2.Pro.(Virtual) - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  7.270 ms |  1.00 | 41 | 5732.6 |  145.4 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 10.953 ms |  1.51 | 41 | 3805.0 |  219.1 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 13.378 ms |  1.84 | 41 | 3115.1 |  267.6 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 14.086 ms |  1.94 | 41 | 2958.5 |  281.7 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 63.780 ms |  8.78 | 41 |  653.4 | 1275.6 |    1264 B |        4.39 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 69.826 ms |  9.61 | 41 |  596.8 | 1396.5 |    1264 B |        4.39 |

###### Cobalt.100 - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method                     | Scope | Rows  | Mean     | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |---------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 | 10.90 ms |  1.00 | 41 | 3833.6 |  217.9 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 15.50 ms |  1.42 | 41 | 2694.5 |  310.0 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 18.18 ms |  1.67 | 41 | 2297.7 |  363.6 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 19.88 ms |  1.82 | 41 | 2101.4 |  397.5 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 75.05 ms |  6.89 | 41 |  556.6 | 1501.0 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 81.85 ms |  7.51 | 41 |  510.3 | 1636.9 |    1272 B |        4.42 |

###### Neoverse-N2 - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method                     | Scope | Rows  | Mean     | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |---------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 | 11.04 ms |  1.00 | 41 | 3775.4 |  220.8 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 15.41 ms |  1.40 | 41 | 2704.3 |  308.2 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 18.19 ms |  1.65 | 41 | 2290.5 |  363.9 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 19.79 ms |  1.79 | 41 | 2106.1 |  395.8 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 74.79 ms |  6.78 | 41 |  557.2 | 1495.9 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 81.12 ms |  7.35 | 41 |  513.7 | 1622.4 |    1272 B |        4.42 |

###### Neoverse-V3 - PackageAssets with Spaces and Quotes Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method                     | Scope | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|--------------------------- |------ |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep_                       | Cols  | 50000 |  8.492 ms |  1.00 | 41 | 4907.4 |  169.8 |     288 B |        1.00 |
| Sep_Trim                   | Cols  | 50000 | 11.961 ms |  1.41 | 41 | 3484.3 |  239.2 |     288 B |        1.00 |
| Sep_TrimUnescape           | Cols  | 50000 | 15.412 ms |  1.81 | 41 | 2704.0 |  308.2 |     288 B |        1.00 |
| Sep_TrimUnescapeTrim       | Cols  | 50000 | 16.570 ms |  1.95 | 41 | 2515.1 |  331.4 |     288 B |        1.00 |
| CsvHelper_TrimUnescape     | Cols  | 50000 | 57.608 ms |  6.78 | 41 |  723.4 | 1152.2 |    1272 B |        4.42 |
| CsvHelper_TrimUnescapeTrim | Cols  | 50000 | 63.062 ms |  7.43 | 41 |  660.8 | 1261.2 |    1272 B |        4.42 |


#### Floats Reader Comparison Benchmarks
The [FloatsReaderBench.cs](src/Sep.ComparisonBenchmarks/FloatsReaderBench.cs)
benchmark demonstrates what Sep is built for. Namely parsing 32-bit floating
points or features as in machine learning. Here a simple CSV-file is randomly
generated with `N` ground truth values, `N` predicted result values and nothing
else (note this was changed from version 0.3.0, prior to that there were some
extra leading columns). `N = 20`
here. For example:
```text
GT_Feature0;GT_Feature1;GT_Feature2;GT_Feature3;GT_Feature4;GT_Feature5;GT_Feature6;GT_Feature7;GT_Feature8;GT_Feature9;GT_Feature10;GT_Feature11;GT_Feature12;GT_Feature13;GT_Feature14;GT_Feature15;GT_Feature16;GT_Feature17;GT_Feature18;GT_Feature19;RE_Feature0;RE_Feature1;RE_Feature2;RE_Feature3;RE_Feature4;RE_Feature5;RE_Feature6;RE_Feature7;RE_Feature8;RE_Feature9;RE_Feature10;RE_Feature11;RE_Feature12;RE_Feature13;RE_Feature14;RE_Feature15;RE_Feature16;RE_Feature17;RE_Feature18;RE_Feature19
0.52276427;0.16843422;0.26259267;0.7244084;0.51292276;0.17365117;0.76125056;0.23458846;0.2573214;0.50560355;0.3202332;0.3809696;0.26024464;0.5174511;0.035318818;0.8141374;0.57719684;0.3974705;0.15219308;0.09011261;0.70515215;0.81618196;0.5399706;0.044147138;0.7111546;0.14776127;0.90621275;0.6925897;0.5164137;0.18637845;0.041509967;0.30819967;0.5831603;0.8210651;0.003954861;0.535722;0.8051845;0.7483589;0.3845737;0.14911908
0.6264564;0.11517637;0.24996082;0.77242833;0.2896067;0.6481459;0.14364648;0.044498358;0.6045593;0.51591337;0.050794687;0.42036617;0.7065823;0.6284636;0.21844554;0.013253775;0.36516154;0.2674384;0.06866083;0.71817476;0.07094294;0.46409357;0.012033525;0.7978093;0.43917948;0.5134962;0.4995968;0.008952909;0.82883793;0.012896823;0.0030740085;0.063773096;0.6541431;0.034539033;0.9135142;0.92897075;0.46119377;0.37533295;0.61660606;0.044443816
0.7922863;0.5323656;0.400699;0.29737252;0.9072584;0.58673894;0.73510516;0.019412167;0.88168067;0.9576787;0.33283427;0.7107;0.1623628;0.10314285;0.4521515;0.33324885;0.7761104;0.14854911;0.13469358;0.21566042;0.59166247;0.5128394;0.98702157;0.766223;0.67204326;0.7149494;0.2894748;0.55206;0.9898286;0.65083236;0.02421702;0.34540752;0.92906284;0.027142895;0.21974725;0.26544374;0.03848049;0.2161237;0.59233844;0.42221397
0.10609442;0.32130885;0.32383907;0.7511514;0.8258279;0.00904226;0.0420841;0.84049565;0.8958947;0.23807365;0.92621964;0.8452882;0.2794469;0.545344;0.63447595;0.62532926;0.19230893;0.29726416;0.18304513;0.029583583;0.23084833;0.93346167;0.98742676;0.78163713;0.13521992;0.8833956;0.18670778;0.29476836;0.5599867;0.5562107;0.7124796;0.121927656;0.5981778;0.39144602;0.88092715;0.4449142;0.34820423;0.96379805;0.46364686;0.54301775
```
For `Scope=Floats` the benchmark will parse the features as two spans of
`float`s; one for ground truth values and one for predicted result values. Then
calculates the mean squared error (MSE) of those as an example. For Sep this
code is succinct and still incredibly efficient:
```csharp
using var reader = Sep.Reader().From(Reader.CreateReader());

var groundTruthColNames = reader.Header.NamesStartingWith("GT_");
var resultColNames = groundTruthColNames.Select(n =>
    n.Replace("GT_", "RE_", StringComparison.Ordinal))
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
````
Note how one can access and parse multiple columns easily while there are no
repeated allocations for the parsed floating points. Sep internally handles a
pool of arrays for handling multiple columns and returns spans for them.

The benchmark is based on an assumption of accessing columns by name per
row. Ideally, one would look up the indices of the columns by name before
enumerating rows, but this is a repeated nuisance to have to handle and Sep was
built to avoid this. Hence, the comparison is based on looking up by name for
each, even if this ends up adding a bit more code in the benchmark for other
approaches.

As can be seen below, the actual low level parsing of the separated values is a
tiny part of the total runtime for Sep for which the runtime is dominated by
parsing the floating points. When these results were measured, Sep used
[csFastFloat](https://github.com/CarlVerret/csFastFloat) and was **>2x faster
than Sylvan** for example. The results do not measure Sep's current built-in
floating point parser. If using Sylvan one may consider using csFastFloat if
that is an option.

CsvHelper accesses columns as UTF-8 spans. ReadLine by definition allocates a
string per column.

Note that `ParallelEnumerate` provides significant speedup over single-threaded
parsing even though the source is only about 20 MB. This underlines how
efficient `ParallelEnumerate` is, but bear in mind that this is for the case of
repeated micro-benchmark runs.

##### AMD.EPYC.7763 - FloatsReader Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.995 ms |  1.00 | 20 | 6785.6 |  119.8 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  3.723 ms |  1.24 | 20 | 5457.7 |  148.9 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  3.796 ms |  1.27 | 20 | 5353.2 |  151.8 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.216 ms |  1.00 | 20 | 4819.5 |  168.6 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  6.327 ms |  1.50 | 20 | 3211.5 |  253.1 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  5.068 ms |  1.20 | 20 | 4009.3 |  202.7 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 29.990 ms |  1.00 | 20 |  677.5 | 1199.6 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 | 14.919 ms |  0.50 | 20 | 1362.0 |  596.8 |  57.13 KB |        9.76 |
| Sylvan___ | Floats | 25000 | 73.283 ms |  2.44 | 20 |  277.3 | 2931.3 |  18.62 KB |        3.18 |
| CsvHelper | Floats | 25000 | 34.922 ms |  1.16 | 20 |  581.9 | 1396.9 |   6.09 KB |        1.04 |

##### AMD.EPYC.9V45 - FloatsReader Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope  | Rows  | Mean        | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |------------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |    958.6 μs |  1.00 | 20 | 21147.9 |   38.3 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  2,160.3 μs |  2.25 | 20 |  9383.9 |   86.4 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,458.0 μs |  1.52 | 20 | 13903.9 |   58.3 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,588.4 μs |  1.00 | 20 | 12762.3 |   63.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  3,306.2 μs |  2.08 | 20 |  6131.5 |  132.2 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  2,164.0 μs |  1.36 | 20 |  9367.8 |   86.6 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 | 13,585.2 μs |  1.00 | 20 |  1492.2 |  543.4 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  5,525.5 μs |  0.41 | 20 |  3668.8 |  221.0 |     62 KB |       10.60 |
| Sylvan___ | Floats | 25000 | 41,438.9 μs |  3.05 | 20 |   489.2 | 1657.6 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 20,626.1 μs |  1.52 | 20 |   982.8 |  825.0 |   6.09 KB |        1.04 |

##### AMD.Ryzen.9.9950X3D2 - FloatsReader Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope  | Rows  | Mean        | Ratio | MB | MB/s    | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |------------:|------:|---:|--------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |    707.5 μs |  1.00 | 20 | 28721.0 |   28.3 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 |  1,648.8 μs |  2.33 | 20 | 12324.1 |   66.0 |  16.94 KB |        4.44 |
| CsvHelper | Row    | 25000 |  1,055.2 μs |  1.49 | 20 | 19257.2 |   42.2 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Cols   | 25000 |  1,137.0 μs |  1.00 | 20 | 17870.7 |   45.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 |  2,528.7 μs |  2.22 | 20 |  8035.6 |  101.1 |  16.94 KB |        4.44 |
| CsvHelper | Cols   | 25000 |  1,545.6 μs |  1.36 | 20 | 13146.8 |   61.8 |   4.31 KB |        1.13 |
|           |        |       |             |       |    |         |        |           |             |
| Sep______ | Floats | 25000 |  9,389.6 μs |  1.00 | 20 |  2164.1 |  375.6 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  1,536.8 μs |  0.16 | 20 | 13221.8 |   61.5 | 168.33 KB |       28.77 |
| Sylvan___ | Floats | 25000 | 33,808.7 μs |  3.60 | 20 |   601.0 | 1352.3 |   18.6 KB |        3.18 |
| CsvHelper | Floats | 25000 | 15,626.0 μs |  1.66 | 20 |  1300.4 |  625.0 |   6.09 KB |        1.04 |

##### Apple.M1.(Virtual) - FloatsReader Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.444 ms |  1.00 | 20 | 8294.0 |   97.8 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 18.994 ms |  7.77 | 20 | 1067.3 |  759.8 |  16.55 KB |        4.34 |
| CsvHelper | Row    | 25000 |  4.116 ms |  1.68 | 20 | 4924.6 |  164.7 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.363 ms |  1.00 | 20 | 6028.4 |  134.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 21.193 ms |  6.30 | 20 |  956.5 |  847.7 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  5.078 ms |  1.51 | 20 | 3992.4 |  203.1 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 15.343 ms |  1.00 | 20 | 1321.2 |  613.7 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.750 ms |  0.44 | 20 | 3003.5 |  270.0 |  58.24 KB |        9.95 |
| Sylvan___ | Floats | 25000 | 68.445 ms |  4.46 | 20 |  296.2 | 2737.8 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 31.683 ms |  2.06 | 20 |  639.8 | 1267.3 |   6.09 KB |        1.04 |

##### Apple.M2.Pro.(Virtual) - FloatsReader Benchmark Results (Sep 0.18.0.0, Sylvan  1.4.4.0, CsvHelper 34.0.0.29)

| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.486 ms |  1.00 | 20 | 8155.4 |   99.4 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 20.142 ms |  8.11 | 20 | 1006.5 |  805.7 |  16.55 KB |        4.34 |
| CsvHelper | Row    | 25000 |  4.407 ms |  1.77 | 20 | 4600.4 |  176.3 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.812 ms |  1.00 | 20 | 5318.0 |  152.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 22.395 ms |  5.88 | 20 |  905.2 |  895.8 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  5.469 ms |  1.44 | 20 | 3707.0 |  218.7 |    4.3 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 25.694 ms |  1.00 | 20 |  789.0 | 1027.8 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.853 ms |  0.27 | 20 | 2958.1 |  274.1 |  57.91 KB |        9.90 |
| Sylvan___ | Floats | 25000 | 67.617 ms |  2.63 | 20 |  299.8 | 2704.7 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 32.111 ms |  1.25 | 20 |  631.3 | 1284.4 |   6.09 KB |        1.04 |

##### Cobalt.100 - FloatsReader Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  3.541 ms |  1.00 | 20 | 5738.4 |  141.6 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.220 ms |  6.56 | 20 |  875.1 |  928.8 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.340 ms |  2.36 | 20 | 2436.4 |  333.6 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.756 ms |  1.00 | 20 | 4272.4 |  190.2 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.020 ms |  5.48 | 20 |  780.9 | 1040.8 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.705 ms |  2.04 | 20 | 2093.7 |  388.2 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 21.456 ms |  1.00 | 20 |  947.1 |  858.2 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.502 ms |  0.30 | 20 | 3125.0 |  260.1 |   55.4 KB |        9.47 |
| Sylvan___ | Floats | 25000 | 89.215 ms |  4.16 | 20 |  227.8 | 3568.6 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.656 ms |  1.80 | 20 |  525.7 | 1546.2 |   6.09 KB |        1.04 |

##### Neoverse-N2 - FloatsReader Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  3.642 ms |  1.00 | 20 | 5566.3 |  145.7 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 23.278 ms |  6.39 | 20 |  870.9 |  931.1 |  16.56 KB |        4.34 |
| CsvHelper | Row    | 25000 |  8.355 ms |  2.29 | 20 | 2426.4 |  334.2 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  4.888 ms |  1.00 | 20 | 4147.5 |  195.5 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 26.015 ms |  5.33 | 20 |  779.2 | 1040.6 |  16.56 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  9.375 ms |  1.92 | 20 | 2162.4 |  375.0 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 20.761 ms |  1.00 | 20 |  976.5 |  830.4 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  6.528 ms |  0.31 | 20 | 3105.5 |  261.1 |  52.76 KB |        9.02 |
| Sylvan___ | Floats | 25000 | 89.614 ms |  4.32 | 20 |  226.2 | 3584.5 |  18.24 KB |        3.12 |
| CsvHelper | Floats | 25000 | 38.288 ms |  1.84 | 20 |  529.5 | 1531.5 |   6.09 KB |        1.04 |

##### Neoverse-V3 - FloatsReader Benchmark Results (Sep 0.19.0.0, Sylvan  1.4.4.0, CsvHelper 34.1.0.30)

| Method    | Scope  | Rows  | Mean      | Ratio | MB | MB/s   | ns/row | Allocated | Alloc Ratio |
|---------- |------- |------ |----------:|------:|---:|-------:|-------:|----------:|------------:|
| Sep______ | Row    | 25000 |  2.922 ms |  1.00 | 20 | 6936.6 |  116.9 |   3.81 KB |        1.00 |
| Sylvan___ | Row    | 25000 | 17.702 ms |  6.06 | 20 | 1145.2 |  708.1 |  16.55 KB |        4.34 |
| CsvHelper | Row    | 25000 |  6.364 ms |  2.18 | 20 | 3185.6 |  254.5 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Cols   | 25000 |  3.946 ms |  1.00 | 20 | 5137.1 |  157.8 |   3.81 KB |        1.00 |
| Sylvan___ | Cols   | 25000 | 19.810 ms |  5.02 | 20 | 1023.3 |  792.4 |  16.55 KB |        4.34 |
| CsvHelper | Cols   | 25000 |  7.367 ms |  1.87 | 20 | 2751.8 |  294.7 |   4.31 KB |        1.13 |
|           |        |       |           |       |    |        |        |           |             |
| Sep______ | Floats | 25000 | 16.695 ms |  1.00 | 20 | 1214.3 |  667.8 |   5.85 KB |        1.00 |
| Sep_MT___ | Floats | 25000 |  4.919 ms |  0.29 | 20 | 4120.9 |  196.8 |  54.49 KB |        9.31 |
| Sylvan___ | Floats | 25000 | 71.851 ms |  4.30 | 20 |  282.1 | 2874.1 |  18.23 KB |        3.12 |
| CsvHelper | Floats | 25000 | 34.022 ms |  2.04 | 20 |  595.8 | 1360.9 |   6.09 KB |        1.04 |


### Writer Comparison Benchmarks
Writer benchmarks are still pending, but Sep is unlikely to be the fastest here
since it is explicitly designed to make writing more convenient and flexible.
Still efficient, but not necessarily fastest. That is, Sep does not require
writing header up front and hence having to keep header column order and row
values column order the same. This means Sep does not write columns *directly*
upon definition but defers this until a new row has been fully defined and then
is ended.

## Example Catalogue
The following examples are available in [ReadMeTest.cs](src/Sep.XyzTest/ReadMeTest.cs).

### Example - Write and Read Objects with Escape/Unescape
```csharp
Person[] writePersons =
[
    new("Alice", new DateOnly(1990, 1, 1), "123 Main St, 1."),
    new("Bob", new DateOnly(1985, 5, 23), "456 Oak Ave"),
    new("Charlie", new DateOnly(2000, 12, 31), "789 Pine Rd, 3."),
];
// Write
using var writer = Sep.New(',').Writer().Strict().ToText();
foreach (var person in writePersons)
{
    using var row = writer.NewRow();
    row[nameof(person.Name)].Set(person.Name);
    row[nameof(person.BirthDay)].Format(person.BirthDay);
    row[nameof(person.Address)].Set(person.Address);
}
var text = writer.ToString();
// Read
using var reader = Sep.New(',').Reader().Strict().FromText(text);
var readPersons = reader.Enumerate<Person>(row =>
        new(Name: row[nameof(Person.Name)].ToString(),
            BirthDay: row[nameof(Person.BirthDay)].Parse<DateOnly>(),
            Address: row[nameof(Person.Address)].ToString()))
    .ToArray();
// Assert
Assert.AreEqual("""
                Name,BirthDay,Address
                Alice,01/01/1990,"123 Main St, 1."
                Bob,05/23/1985,456 Oak Ave
                Charlie,12/31/2000,"789 Pine Rd, 3."
                
                """, text);
CollectionAssert.AreEqual(writePersons, readPersons);
```
with `Person` defined as:
```csharp
record Person(string Name, DateOnly BirthDay, string Address);
```

### Example - Copy Rows
```csharp
var text = """
           A;B;C;D;E;F
           Sep;🚀;1;1.2;0.1;0.5
           CSV;✅;2;2.2;0.2;1.5
           
           """; // Empty line at end is for line ending

using var reader = Sep.Reader().FromText(text);
using var writer = reader.Spec.Writer().ToText();
foreach (var readRow in reader)
{
    using var writeRow = writer.NewRow(readRow);
}
Assert.AreEqual(text, writer.ToString());
```

### Example - Copy Rows (Async)
```csharp
var text = """
           A;B;C;D;E;F
           Sep;🚀;1;1.2;0.1;0.5
           CSV;✅;2;2.2;0.2;1.5
           
           """; // Empty line at end is for line ending

using var reader = await Sep.Reader().FromTextAsync(text);
await using var writer = reader.Spec.Writer().ToText();
await foreach (var readRow in reader)
{
    await using var writeRow = writer.NewRow(readRow);
}
Assert.AreEqual(text, writer.ToString());
```

### Example - Skip Empty Rows
```csharp
var text = """
           A
           1
           2

           3


           4
           
           """; // Empty line at end is for line ending
var expected = new[] { 1, 2, 3, 4 };

// Disable col count check to allow empty rows
using var reader = Sep.Reader(o => o with { DisableColCountCheck = true }).FromText(text);
var actual = new List<int>();
foreach (var row in reader)
{
    // Skip empty row
    if (row.Span.Length == 0) { continue; }

    actual.Add(row["A"].Parse<int>());
}
CollectionAssert.AreEqual(expected, actual);
```

### Example - Use Extension Method Enumerate within async/await Context (prior to C# 13.0)
Since `SepReader.Row` is a `ref struct` as covered above, one has to avoid
referencing it directly in async context for C# prior to 13.0. This can be done
in a number of ways, but one way is to use `Enumerate` extension method to
parse/extract data from row like shown below.

```csharp
var text = """
           C
           1
           2
           """;

using var reader = Sep.Reader().FromText(text);
var squaredSum = 0;
// Use Enumerate to avoid referencing SepReader.Row in async context
foreach (var value in reader.Enumerate(row => row["C"].Parse<int>()))
{
    squaredSum += await Task.Run(() => value * value);
}
Assert.AreEqual(5, squaredSum);
```

### Example - Use Local Function within async/await Context
Another way to avoid referencing `SepReader.Row` directly in async context is to
use custom iterator via `yield return` to parse/extract data from row like shown
below.

```csharp
var text = """
           C
           1
           2
           """;

using var reader = Sep.Reader().FromText(text);
var squaredSum = 0;
// Use custom local function Enumerate to avoid referencing
// SepReader.Row in async context
foreach (var value in Enumerate(reader))
{
    squaredSum += await Task.Run(() => value * value);
}
Assert.AreEqual(5, squaredSum);

static IEnumerable<int> Enumerate(SepReader reader)
{
    foreach (var r in reader) { yield return r["C"].Parse<int>(); }
}
```

### Example - Skip Lines/Rows Starting with Comment `#`

Below shows how one can skip lines starting with comment `#` since Sep does not
have built-in support for this. Note that this presumes lines to be skipped
before header do not contain quotes or rather line endings within quotes as that
is not handled by the `Peek()` skipping. The rows starting with comment `#`
after header are skipped if handling quoting is enabled in Sep options.

```csharp
var text = """
           # Comment 1
           # Comment 2
           A
           # Comment 3
           1
           2
           # Comment 4
           """;

const char Comment = '#';

using var textReader = new StringReader(text);
// Skip initial lines (not rows) before header
while (textReader.Peek() == Comment &&
       textReader.ReadLine() is string line) { }

using var reader = Sep.Reader().From(textReader);
var values = new List<int>();
foreach (var row in reader)
{
    // Skip rows starting with comment
    if (row.Span.StartsWith([Comment])) { continue; }

    var value = row["A"].Parse<int>();
    values.Add(value);
}
CollectionAssert.AreEqual(new int[] { 1, 2 }, values);
```

## RFC-4180
While the [RFC-4180](https://www.ietf.org/rfc/rfc4180.txt) requires `\r\n`
(CR,LF) as line ending, the well-known line endings (`\r\n`, `\n` and `\r`) are
supported similar to .NET. `Environment.NewLine` is used when writing. Quoting
is supported by simply matching pairs of quotes, no matter what.

Note that some libraries will claim conformance but the RFC is, perhaps
naturally, quite strict e.g. only comma is supported as separator/delimiter. Sep
defaults to using `;` as separator if writing, while auto-detecting supported
separators when reading. This is decidedly non-conforming.

The RFC defines the following condensed [ABNF
grammar](https://en.wikipedia.org/wiki/Augmented_Backus%E2%80%93Naur_form):
```text
file = [header CRLF] record *(CRLF record) [CRLF]
header = name *(COMMA name)
record = field *(COMMA field)
name = field
field = (escaped / non-escaped)
escaped = DQUOTE *(TEXTDATA / COMMA / CR / LF / 2DQUOTE) DQUOTE
non-escaped = *TEXTDATA
COMMA = %x2C
CR = %x0D ;as per section 6.1 of RFC 2234 [2]
DQUOTE =  %x22 ;as per section 6.1 of RFC 2234 [2]
LF = %x0A ;as per section 6.1 of RFC 2234 [2]
CRLF = CR LF ;as per section 6.1 of RFC 2234 [2]
TEXTDATA =  %x20-21 / %x23-2B / %x2D-7E
```
Note how `TEXTDATA` is restricted too, yet many will allow any character incl.
emojis or similar (which Sep supports), but is not in conformance with the RFC.

Quotes inside an escaped field e.g. `"fie""ld"` are only allowed to be double
quotes. Sep currently allows any pairs of quotes and quoting doesn't need to be
at start of or end of field (col or column in Sep terminology).

All in all Sep takes a pretty pragmatic approach here as the primary use case is
**not** exchanging data on the internet, but for use in machine learning
pipelines or similar.

## Frequently Asked Questions (FAQ)
Ask questions on GitHub and this section will be expanded. :)

* *Does Sep support [object mapping like
  CsvHelper](https://joshclose.github.io/CsvHelper/examples/reading/get-class-records/)?*
  No, Sep is a minimal library and does not support object mapping. First, this
  is usually supported via reflection, which Sep avoids. Second, object mapping
  often only works well in a few cases without actually writing custom mapping
  for each property, which then basically amounts to writing the parsing code
  yourself. If object mapping is a must have, consider writing your own [source
  generator](https://devblogs.microsoft.com/dotnet/new-c-source-generator-samples/)
  for it if you want to use Sep. Maybe some day Sep will have a built-in source
  generator, but not in the foreseeable future.

### SepReader FAQ

### SepWriter FAQ

## Links

### Sep

* [.NET Matrix - Sep](https://matrix.dev-team.org/?category=csv-processing&library=Sep)
* [Sep on NuGet](https://www.nuget.org/packages/Sep/)
* [Sep on GitHub](https://github.com/nietras/Sep)

### Blog posts

* [Introducing Sep - Possibly the World's Fastest .NET CSV
  Parser](https://nietras.com/2023/06/05/introducing-sep/)
* [Sep 0.2.0 - Even Faster Parsing (~10 GB/s on Zen 3) and
  More](https://nietras.com/2023/08/07/sep-0-2-0/)
* [Sep 0.3.0 - Unescape Support (still the Most Efficient .NET CSV
  Parser)](https://nietras.com/2023/11/27/sep-0-3-0/)
* [Sep 0.4.0-0.5.2 - Insanely Fast Single- & Multi-threaded .NET CSV
  Parsing](https://nietras.com/2024/05/05/sep-0-4-0-0-5-2/)
* [Sep 0.10.0 - 21 GB/s CSV Parsing Using SIMD on AMD
  9950X](https://nietras.com/2025/05/09/sep-0-10-0/)
* [Sep 0.11.0 - 9.5 GB/s CSV Parsing Using ARM NEON SIMD on Apple
  M1](https://nietras.com/2025/06/17/sep-0-11-0/)

### External

* [The fastest CSV parsers in .NET](https://www.joelverhagen.com/blog/2020/12/fastest-net-csv-parsers)
  and its [NCsvPerf benchmark](https://github.com/joelverhagen/NCsvPerf)
* [Using Sep to Export a CSV in Razor
  Pages](https://thomasryan.dev/2025/11/sep-export-csv-razor-pages.html)
* [From Atari to Sep: Unleashing the Power of Performance in
  Programming](https://dotnetcore.show/season-6/from-atari-to-sep-unleashing-the-power-of-performance-in-programming-with-niels-rassmussen/)
* [Publishing a NuGet package using GitHub and GitHub
  Actions](https://www.meziantou.net/publishing-a-nuget-package-following-best-practices-using-github.htm)

## Public API Reference
```csharp
[assembly: System.CLSCompliant(false)]
[assembly: System.Reflection.AssemblyMetadata("IsAotCompatible", "True")]
[assembly: System.Reflection.AssemblyMetadata("IsTrimmable", "True")]
[assembly: System.Reflection.AssemblyMetadata("RepositoryUrl", "https://github.com/nietras/Sep/")]
[assembly: System.Resources.NeutralResourcesLanguage("en")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Sep.Benchmarks")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Sep.ComparisonBenchmarks")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Sep.Test")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Sep.XyzTest")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETCoreApp,Version=v11.0", FrameworkDisplayName=".NET 11.0")]
namespace nietras.SeparatedValues
{
    public readonly struct Sep : System.IEquatable<nietras.SeparatedValues.Sep>
    {
        public Sep() { }
        public Sep(char separator) { }
        public char Separator { get; init; }
        public static nietras.SeparatedValues.Sep? Auto { get; }
        public static nietras.SeparatedValues.Sep Default { get; }
        public static nietras.SeparatedValues.Sep New(char separator) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader() { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(System.Func<nietras.SeparatedValues.SepReaderOptions, nietras.SeparatedValues.SepReaderOptions> configure) { }
        public static nietras.SeparatedValues.SepWriterOptions Writer() { }
        public static nietras.SeparatedValues.SepWriterOptions Writer(System.Func<nietras.SeparatedValues.SepWriterOptions, nietras.SeparatedValues.SepWriterOptions> configure) { }
    }
    public enum SepColNotSetOption : byte
    {
        Throw = 0,
        Empty = 1,
        Skip = 2,
    }
    public delegate nietras.SeparatedValues.SepToString SepCreateToString(nietras.SeparatedValues.SepReaderHeader? maybeHeader, int colCount);
    public static class SepDefaults
    {
        public static System.StringComparer ColNameComparer { get; }
        public static System.Globalization.CultureInfo CultureInfo { get; }
        public static char Separator { get; }
    }
    [System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
    public sealed class SepReader : nietras.SeparatedValues.SepReaderState, System.Collections.Generic.IAsyncEnumerable<nietras.SeparatedValues.SepReader.Row>, System.Collections.Generic.IEnumerable<nietras.SeparatedValues.SepReader.Row>, System.Collections.Generic.IEnumerator<nietras.SeparatedValues.SepReader.Row>, System.Collections.IEnumerable, System.Collections.IEnumerator, System.IDisposable
    {
        public nietras.SeparatedValues.SepReader.Row Current { get; }
        public bool HasHeader { get; }
        public bool HasRows { get; }
        public nietras.SeparatedValues.SepReaderHeader Header { get; }
        public bool IsEmpty { get; }
        public nietras.SeparatedValues.SepSpec Spec { get; }
        public nietras.SeparatedValues.SepReader.AsyncEnumerator GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default) { }
        public nietras.SeparatedValues.SepReader GetEnumerator() { }
        public bool MoveNext() { }
        public System.Threading.Tasks.ValueTask<bool> MoveNextAsync(System.Threading.CancellationToken cancellationToken = default) { }
        public string ToString(int index) { }
        public readonly struct AsyncEnumerator : System.Collections.Generic.IAsyncEnumerator<nietras.SeparatedValues.SepReader.Row>, System.IAsyncDisposable
        {
            public nietras.SeparatedValues.SepReader.Row Current { get; }
            public System.Threading.Tasks.ValueTask DisposeAsync() { }
            public System.Threading.Tasks.ValueTask<bool> MoveNextAsync() { }
        }
        [System.Diagnostics.DebuggerDisplay("{DebuggerDisplay}")]
        public readonly ref struct Col
        {
            public System.ReadOnlySpan<char> Span { get; }
            public T Parse<T>()
                where T : System.ISpanParsable<T> { }
            public T ParseEnum<T>()
                where T :  struct, System.Enum { }
            public override string ToString() { }
            public T? TryParse<T>()
                where T :  struct, System.ISpanParsable<T> { }
            public bool TryParse<T>(out T value)
                where T : System.ISpanParsable<T> { }
            public bool TryParseEnum<T>(out T value)
                where T :  struct, System.Enum { }
            public static System.ReadOnlySpan<char> op_Implicit(nietras.SeparatedValues.SepReader.Col col) { }
        }
        public readonly ref struct Cols
        {
            public int Count { get; }
            public nietras.SeparatedValues.SepReader.Col this[int index] { get; }
            public string CombinePathsToString() { }
            public System.ReadOnlySpan<char> Join(System.ReadOnlySpan<char> separator) { }
            public string JoinPathsToString() { }
            public string JoinToString(System.ReadOnlySpan<char> separator) { }
            public System.Span<T> Parse<T>()
                where T : System.ISpanParsable<T> { }
            public void Parse<T>(System.Span<T> span)
                where T : System.ISpanParsable<T> { }
            public T[] ParseToArray<T>()
                where T : System.ISpanParsable<T> { }
            public System.Span<T> Select<T>(method selector) { }
            public System.Span<T> Select<T>(nietras.SeparatedValues.SepReader.ColFunc<T> selector) { }
            public System.Span<string> ToStrings() { }
            public string[] ToStringsArray() { }
            public System.Span<T?> TryParse<T>()
                where T :  struct, System.ISpanParsable<T> { }
            public void TryParse<T>(System.Span<T?> span)
                where T :  struct, System.ISpanParsable<T> { }
        }
        [System.Diagnostics.DebuggerDisplay("{DebuggerDisplayPrefix,nq}{Span}")]
        [System.Diagnostics.DebuggerTypeProxy(typeof(nietras.SeparatedValues.SepReader.Row.DebugView))]
        public readonly ref struct Row
        {
            public int ColCount { get; }
            public nietras.SeparatedValues.SepReader.Col this[int index] { get; }
            public nietras.SeparatedValues.SepReader.Col this[System.Index index] { get; }
            public nietras.SeparatedValues.SepReader.Col this[string colName] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[System.Range range] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[System.ReadOnlySpan<int> indices] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[System.Collections.Generic.IReadOnlyList<int> indices] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[int[] indices] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[System.ReadOnlySpan<string> colNames] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[System.Collections.Generic.IReadOnlyList<string> colNames] { get; }
            public nietras.SeparatedValues.SepReader.Cols this[string[] colNames] { get; }
            public int LineNumberFrom { get; }
            public int LineNumberToExcl { get; }
            public int RowIndex { get; }
            public System.ReadOnlySpan<char> Span { get; }
            public System.Func<int, string> UnsafeToStringDelegate { get; }
            public override string ToString() { }
            public bool TryGet(string colName, out nietras.SeparatedValues.SepReader.Col col) { }
        }
        public delegate void ColAction(nietras.SeparatedValues.SepReader.Col col);
        public delegate T ColFunc<T>(nietras.SeparatedValues.SepReader.Col col);
        public delegate void ColsAction(nietras.SeparatedValues.SepReader.Cols cols);
        public delegate void RowAction(nietras.SeparatedValues.SepReader.Row row);
        public delegate T RowFunc<T>(nietras.SeparatedValues.SepReader.Row row);
        public delegate bool RowTryFunc<T>(nietras.SeparatedValues.SepReader.Row row, out T value);
    }
    public static class SepReaderExtensions
    {
        public static System.Collections.Generic.IEnumerable<T> Enumerate<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowFunc<T> select) { }
        public static System.Collections.Generic.IEnumerable<T> Enumerate<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowTryFunc<T> trySelect) { }
        public static System.Collections.Generic.IAsyncEnumerable<T> EnumerateAsync<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowFunc<T> select) { }
        public static System.Collections.Generic.IAsyncEnumerable<T> EnumerateAsync<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowTryFunc<T> trySelect) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, System.IO.Stream stream) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, System.IO.TextReader reader) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, byte[] buffer) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, System.IO.Stream stream, bool leaveOpen) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, System.IO.TextReader reader, bool leaveOpen) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.Stream> nameToStream) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.TextReader> nameToReader) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.Stream> nameToStream, bool leaveOpen) { }
        public static nietras.SeparatedValues.SepReader From(this in nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.TextReader> nameToReader, bool leaveOpen) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, System.IO.Stream stream, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, System.IO.TextReader reader, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, byte[] buffer, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, System.IO.Stream stream, bool leaveOpen, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, System.IO.TextReader reader, bool leaveOpen, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.Stream> nameToStream, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.TextReader> nameToReader, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.Stream> nameToStream, bool leaveOpen, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromAsync(this nietras.SeparatedValues.SepReaderOptions options, string name, System.Func<string, System.IO.TextReader> nameToReader, bool leaveOpen, System.Threading.CancellationToken cancellationToken = default) { }
        public static nietras.SeparatedValues.SepReader FromFile(this in nietras.SeparatedValues.SepReaderOptions options, string filePath) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromFileAsync(this nietras.SeparatedValues.SepReaderOptions options, string filePath, System.Threading.CancellationToken cancellationToken = default) { }
        public static nietras.SeparatedValues.SepReader FromText(this in nietras.SeparatedValues.SepReaderOptions options, string text) { }
        public static System.Threading.Tasks.ValueTask<nietras.SeparatedValues.SepReader> FromTextAsync(this nietras.SeparatedValues.SepReaderOptions options, string text, System.Threading.CancellationToken cancellationToken = default) { }
        public static System.Collections.Generic.IEnumerable<T> ParallelEnumerate<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowFunc<T> select) { }
        public static System.Collections.Generic.IEnumerable<T> ParallelEnumerate<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowTryFunc<T> trySelect) { }
        public static System.Collections.Generic.IEnumerable<T> ParallelEnumerate<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowFunc<T> select, int degreeOfParallelism) { }
        public static System.Collections.Generic.IEnumerable<T> ParallelEnumerate<T>(this nietras.SeparatedValues.SepReader reader, nietras.SeparatedValues.SepReader.RowTryFunc<T> trySelect, int degreeOfParallelism) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(this nietras.SeparatedValues.Sep sep) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(this nietras.SeparatedValues.Sep? sep) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(this nietras.SeparatedValues.SepSpec spec) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(this nietras.SeparatedValues.Sep sep, System.Func<nietras.SeparatedValues.SepReaderOptions, nietras.SeparatedValues.SepReaderOptions> configure) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(this nietras.SeparatedValues.Sep? sep, System.Func<nietras.SeparatedValues.SepReaderOptions, nietras.SeparatedValues.SepReaderOptions> configure) { }
        public static nietras.SeparatedValues.SepReaderOptions Reader(this nietras.SeparatedValues.SepSpec spec, System.Func<nietras.SeparatedValues.SepReaderOptions, nietras.SeparatedValues.SepReaderOptions> configure) { }
        public static nietras.SeparatedValues.SepReaderOptions Strict(this in nietras.SeparatedValues.SepReaderOptions options) { }
    }
    public sealed class SepReaderHeader
    {
        public System.Collections.Generic.IReadOnlyList<string> ColNames { get; }
        public bool IsEmpty { get; }
        public static nietras.SeparatedValues.SepReaderHeader Empty { get; }
        public int IndexOf(System.ReadOnlySpan<char> colName) { }
        public int IndexOf(string colName) { }
        public int[] IndicesOf(System.Collections.Generic.IReadOnlyList<string> colNames) { }
        public int[] IndicesOf([System.Runtime.CompilerServices.ParamCollection] [System.Runtime.CompilerServices.ScopedRef] System.ReadOnlySpan<string> colNames) { }
        public int[] IndicesOf(params string[] colNames) { }
        public void IndicesOf(System.ReadOnlySpan<string> colNames, System.Span<int> colIndices) { }
        public System.Collections.Generic.IReadOnlyList<string> NamesStartingWith(string prefix, System.StringComparison comparison = 4) { }
        public override string ToString() { }
        public bool TryIndexOf(System.ReadOnlySpan<char> colName, out int colIndex) { }
        public bool TryIndexOf(string colName, out int colIndex) { }
    }
    public readonly struct SepReaderOptions : System.IEquatable<nietras.SeparatedValues.SepReaderOptions>
    {
        public SepReaderOptions() { }
        public SepReaderOptions(nietras.SeparatedValues.Sep? sep) { }
        public bool AsyncContinueOnCapturedContext { get; init; }
        public System.Collections.Generic.IEqualityComparer<string> ColNameComparer { get; init; }
        public nietras.SeparatedValues.SepCreateToString CreateToString { get; init; }
        public System.Globalization.CultureInfo? CultureInfo { get; init; }
        public bool DisableColCountCheck { get; init; }
        public bool DisableFastFloat { get; init; }
        public bool DisableQuotesParsing { get; init; }
        public bool HasHeader { get; init; }
        public int InitialBufferLength { get; init; }
        public nietras.SeparatedValues.Sep? Sep { get; init; }
        public nietras.SeparatedValues.SepTrim Trim { get; init; }
        public bool Unescape { get; init; }
    }
    public class SepReaderState : System.IDisposable
    {
        public void Dispose() { }
    }
    public static class SepReaderWriterExtensions
    {
        public static void CopyTo(this nietras.SeparatedValues.SepReader.Row readerRow, nietras.SeparatedValues.SepWriter.Row writerRow) { }
        public static nietras.SeparatedValues.SepWriter.Row NewRow(this nietras.SeparatedValues.SepWriter writer, nietras.SeparatedValues.SepReader.Row rowToCopy) { }
        public static nietras.SeparatedValues.SepWriter.Row NewRow(this nietras.SeparatedValues.SepWriter writer, nietras.SeparatedValues.SepReader.Row rowToCopy, System.Threading.CancellationToken cancellationToken) { }
    }
    public readonly struct SepSpec : System.IEquatable<nietras.SeparatedValues.SepSpec>
    {
        public SepSpec() { }
        public SepSpec(nietras.SeparatedValues.Sep sep, System.Globalization.CultureInfo? cultureInfo) { }
        public SepSpec(nietras.SeparatedValues.Sep sep, System.Globalization.CultureInfo? cultureInfo, bool asyncContinueOnCapturedContext) { }
        public bool AsyncContinueOnCapturedContext { get; init; }
        public System.Globalization.CultureInfo? CultureInfo { get; init; }
        public nietras.SeparatedValues.Sep Sep { get; init; }
    }
    public abstract class SepToString : System.IDisposable
    {
        protected SepToString() { }
        public virtual bool IsThreadSafe { get; }
        public static nietras.SeparatedValues.SepCreateToString Direct { get; }
        public void Dispose() { }
        protected virtual void Dispose(bool disposing) { }
        public abstract string ToString(System.ReadOnlySpan<char> colSpan, int colIndex);
        public static nietras.SeparatedValues.SepCreateToString OnePool(int maximumStringLength = 32, int initialCapacity = 64, int maximumCapacity = 4096) { }
        public static nietras.SeparatedValues.SepCreateToString PoolPerCol(int maximumStringLength = 32, int initialCapacity = 64, int maximumCapacity = 4096) { }
        public static nietras.SeparatedValues.SepCreateToString PoolPerColThreadSafe(int maximumStringLength = 32, int initialCapacity = 64, int maximumCapacity = 4096) { }
        public static nietras.SeparatedValues.SepCreateToString PoolPerColThreadSafeFixedCapacity(int maximumStringLength = 32, int capacity = 2048) { }
    }
    [System.Flags]
    public enum SepTrim : byte
    {
        None = 0,
        Outer = 1,
        AfterUnescape = 2,
        All = 3,
    }
    [System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
    public sealed class SepWriter : System.IAsyncDisposable, System.IDisposable
    {
        public nietras.SeparatedValues.SepWriterHeader Header { get; }
        public nietras.SeparatedValues.SepSpec Spec { get; }
        public void Dispose() { }
        public System.Threading.Tasks.ValueTask DisposeAsync() { }
        public void Flush() { }
        public System.Threading.Tasks.Task FlushAsync(System.Threading.CancellationToken cancellationToken = default) { }
        public nietras.SeparatedValues.SepWriter.Row NewRow() { }
        public nietras.SeparatedValues.SepWriter.Row NewRow(System.Threading.CancellationToken cancellationToken) { }
        public override string ToString() { }
        public readonly ref struct Col
        {
            public void Format<T>(T value)
                where T : System.ISpanFormattable { }
            public void Format<T>(T value, System.ReadOnlySpan<char> format)
                where T : System.ISpanFormattable { }
            public void FormatEnum<T>(T value)
                where T :  struct, System.Enum { }
            public void FormatEnum<T>(T value, System.ReadOnlySpan<char> format)
                where T :  struct, System.Enum { }
            public void Set(System.ReadOnlySpan<byte> utf8Span) { }
            public void Set(System.ReadOnlySpan<char> span) { }
            public void Set([System.Runtime.CompilerServices.InterpolatedStringHandlerArgument("")] ref nietras.SeparatedValues.SepWriter.Col.FormatInterpolatedStringHandler handler) { }
            public void Set(System.IFormatProvider? provider, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument(new string?[]?[] {
                    "",
                    "provider"})] ref nietras.SeparatedValues.SepWriter.Col.FormatInterpolatedStringHandler handler) { }
            [System.Runtime.CompilerServices.InterpolatedStringHandler]
            public ref struct FormatInterpolatedStringHandler
            {
                public FormatInterpolatedStringHandler(int literalLength, int formattedCount, nietras.SeparatedValues.SepWriter.Col col) { }
                public FormatInterpolatedStringHandler(int literalLength, int formattedCount, nietras.SeparatedValues.SepWriter.Col col, System.IFormatProvider? provider) { }
                public void AppendFormatted(System.ReadOnlySpan<char> value) { }
                public void AppendFormatted(string? value) { }
                public void AppendFormatted(System.ReadOnlySpan<char> value, int alignment = 0, string? format = null) { }
                public void AppendFormatted(object? value, int alignment = 0, string? format = null) { }
                public void AppendFormatted(string? value, int alignment = 0, string? format = null) { }
                public void AppendFormatted<T>(T value) { }
                public void AppendFormatted<T>(T value, int alignment) { }
                public void AppendFormatted<T>(T value, string? format) { }
                public void AppendFormatted<T>(T value, int alignment, string? format) { }
                public void AppendLiteral(string value) { }
            }
        }
        public readonly ref struct Cols
        {
            public int Count { get; }
            public nietras.SeparatedValues.SepWriter.Col this[int colIndex] { get; }
            public void Format<T>(System.Collections.Generic.IReadOnlyList<T> values)
                where T : System.ISpanFormattable { }
            public void Format<T>([System.Runtime.CompilerServices.ParamCollection] [System.Runtime.CompilerServices.ScopedRef] System.ReadOnlySpan<T> values)
                where T : System.ISpanFormattable { }
            public void Format<T>(System.Span<T> values)
                where T : System.ISpanFormattable { }
            public void Format<T>(T[] values)
                where T : System.ISpanFormattable { }
            public void Format<T>(System.ReadOnlySpan<T> values, nietras.SeparatedValues.SepWriter.ColAction<T> format) { }
            public void Set(System.Collections.Generic.IReadOnlyList<string> values) { }
            public void Set([System.Runtime.CompilerServices.ParamCollection] [System.Runtime.CompilerServices.ScopedRef] System.ReadOnlySpan<string> values) { }
            public void Set(nietras.SeparatedValues.SepReader.Cols cols) { }
            public void Set(string[] values) { }
        }
        public ref struct Row : System.IAsyncDisposable, System.IDisposable
        {
            public nietras.SeparatedValues.SepWriter.Col this[int colIndex] { get; }
            public nietras.SeparatedValues.SepWriter.Col this[string colName] { get; }
            public nietras.SeparatedValues.SepWriter.Cols this[System.ReadOnlySpan<int> indices] { get; }
            public nietras.SeparatedValues.SepWriter.Cols this[System.ReadOnlySpan<string> colNames] { get; }
            public nietras.SeparatedValues.SepWriter.Cols this[System.Collections.Generic.IReadOnlyList<string> colNames] { get; }
            public nietras.SeparatedValues.SepWriter.Cols this[string[] colNames] { get; }
            public void Dispose() { }
            public System.Threading.Tasks.ValueTask DisposeAsync() { }
        }
        public delegate void ColAction(nietras.SeparatedValues.SepWriter.Col col);
        public delegate void ColAction<T>(nietras.SeparatedValues.SepWriter.Col col, T value);
        public delegate void RowAction(nietras.SeparatedValues.SepWriter.Row row);
    }
    public static class SepWriterExtensions
    {
        public static nietras.SeparatedValues.SepWriterOptions Strict(this in nietras.SeparatedValues.SepWriterOptions options) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, System.IO.Stream stream) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, System.IO.TextWriter writer) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, System.Text.StringBuilder stringBuilder) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, System.IO.Stream stream, bool leaveOpen) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, System.IO.TextWriter writer, bool leaveOpen) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, string name, System.Func<string, System.IO.Stream> nameToStream, bool leaveOpen = false) { }
        public static nietras.SeparatedValues.SepWriter To(this in nietras.SeparatedValues.SepWriterOptions options, string name, System.Func<string, System.IO.TextWriter> nameToWriter, bool leaveOpen = false) { }
        public static nietras.SeparatedValues.SepWriter ToFile(this in nietras.SeparatedValues.SepWriterOptions options, string filePath) { }
        public static nietras.SeparatedValues.SepWriter ToText(this in nietras.SeparatedValues.SepWriterOptions options) { }
        public static nietras.SeparatedValues.SepWriter ToText(this in nietras.SeparatedValues.SepWriterOptions options, int capacity) { }
        public static nietras.SeparatedValues.SepWriterOptions Writer(this nietras.SeparatedValues.Sep sep) { }
        public static nietras.SeparatedValues.SepWriterOptions Writer(this nietras.SeparatedValues.SepSpec spec) { }
        public static nietras.SeparatedValues.SepWriterOptions Writer(this nietras.SeparatedValues.Sep sep, System.Func<nietras.SeparatedValues.SepWriterOptions, nietras.SeparatedValues.SepWriterOptions> configure) { }
        public static nietras.SeparatedValues.SepWriterOptions Writer(this nietras.SeparatedValues.SepSpec spec, System.Func<nietras.SeparatedValues.SepWriterOptions, nietras.SeparatedValues.SepWriterOptions> configure) { }
    }
    [System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
    [System.Diagnostics.DebuggerTypeProxy(typeof(nietras.SeparatedValues.SepWriterHeader.DebugView))]
    public sealed class SepWriterHeader
    {
        public void Add(System.Collections.Generic.IReadOnlyList<string> colNames) { }
        public void Add([System.Runtime.CompilerServices.ParamCollection] [System.Runtime.CompilerServices.ScopedRef] System.ReadOnlySpan<string> colNames) { }
        public void Add(string colName) { }
        public void Add(string[] colNames) { }
        public bool Contains(string colName) { }
        public bool TryAdd(string colName) { }
        public void Write() { }
        public System.Threading.Tasks.ValueTask WriteAsync(System.Threading.CancellationToken cancellationToken = default) { }
    }
    public readonly struct SepWriterOptions : System.IEquatable<nietras.SeparatedValues.SepWriterOptions>
    {
        public SepWriterOptions() { }
        public SepWriterOptions(nietras.SeparatedValues.Sep sep) { }
        public bool AsyncContinueOnCapturedContext { get; init; }
        public nietras.SeparatedValues.SepColNotSetOption ColNotSetOption { get; init; }
        public System.Globalization.CultureInfo? CultureInfo { get; init; }
        public bool DisableColCountCheck { get; init; }
        public bool Escape { get; init; }
        public nietras.SeparatedValues.Sep Sep { get; init; }
        public bool WriteHeader { get; init; }
    }
}
```
