# Recognizers-Text DateTime Example

A C# example demonstrating the use of Microsoft Recognizers-Text library for extracting structured date ranges and durations from natural language text.

## Overview

This project showcases how to:
- Extract date ranges from phrases like "this month", "next week", "last quarter"
- Extract durations from phrases like "3 hours", "6 months", "2 quarters"
- Handle complex duration ranges like "last 4 to 6 months" or "6 to 8 quarters"
- Convert relative dates to absolute timestamps for database queries

## Project Structure

```
RecognizersTextExample/
├── constitution.md                 # Project goals and scope
├── specification.md                # Detailed requirements
├── RecognizersTextExample.sln     # Visual Studio solution
├── src/
│   └── RecognizersTextExample/
│       ├── Program.cs             # Console demo application
│       ├── Models/
│       │   ├── DateRangeResult.cs
│       │   ├── DurationResult.cs
│       │   └── DurationRangeWindow.cs
│       └── Services/
│           ├── IDateTimeExtractor.cs
│           └── DateTimeExtractor.cs
└── tests/
    └── RecognizersTextExample.Tests/
        ├── DateRangeExtractionTests.cs
        ├── DurationExtractionTests.cs
        └── DurationRangeExtractionTests.cs
```

## Requirements

- .NET 8.0 SDK or higher
- Microsoft.Recognizers.Text.DateTime (1.8.8+)

## Getting Started

### Build the Project

```powershell
cd RecognizersTextExample
dotnet restore
dotnet build
```

### Run the Console Demo

```powershell
dotnet run --project src/RecognizersTextExample/RecognizersTextExample.csproj
```

### Run Unit Tests

```powershell
dotnet test
```

### Run Tests with Coverage

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

## Usage Examples

### Extract Date Ranges

```csharp
var extractor = new DateTimeExtractor();
var referenceDate = new DateTime(2026, 1, 28);

var results = extractor.ExtractDateRanges("this month", referenceDate);
// Returns: 2026-01-01 to 2026-01-31
```

### Extract Durations

```csharp
var results = extractor.ExtractDurations("3 hours");
// Returns: 10800 seconds (3 hours)
```

### Extract Duration Ranges

```csharp
var result = extractor.ExtractDurationRange("last 4 to 6 months", referenceDate);
// Returns:
//   MinStart: 2025-07-28 (6 months back)
//   MaxStart: 2025-09-28 (4 months back)
//   End: 2026-01-28
```

### Use with AI Search Filters

```csharp
var result = extractor.ExtractDurationRange("last 4 to 6 months", referenceDate);

// Convert to OData filter
var filter = $"publishedDate ge {result.MinStart:yyyy-MM-dd} and publishedDate le {result.End:yyyy-MM-dd}";
// Result: "publishedDate ge 2025-07-28 and publishedDate le 2026-01-28"
```

## Key Features

### 1. **Date Range Extraction**
Supports relative date periods:
- `this month` → Current month range
- `next week` → Upcoming week range
- `last quarter` → Previous fiscal quarter
- `this year` → Current year range

### 2. **Duration Extraction**
Recognizes various time units:
- Hours, minutes, seconds
- Days, weeks
- Months, years
- Quarters (converted to 3-month periods)

### 3. **Duration Range Processing**
Handles duration ranges with post-processing:
- `last 4 to 6 months` → Date window for query
- `6 to 8 quarters` → 18-24 month lookback period

### 4. **Quarter Support**
Automatically converts quarters to months:
- `2 quarters` → 6 months
- `last quarter` → Previous Q1/Q2/Q3/Q4

## Architecture

### Models

- **DateRangeResult**: Represents an extracted date range with start/end dates
- **DurationResult**: Represents a duration with value in seconds
- **DurationRangeWindow**: Represents a duration range with min/max start dates

### Services

- **IDateTimeExtractor**: Interface for extraction operations
- **DateTimeExtractor**: Implementation using Recognizers-Text library

### Post-Processing Logic

Duration ranges like "4 to 6 months" are processed as follows:

1. Extract numeric range: [4, 6]
2. Extract unit: "months"
3. Calculate:
   - MinStart = ReferenceDate - MaxValue (6 months)
   - MaxStart = ReferenceDate - MinValue (4 months)
   - End = ReferenceDate

This creates a date window that can be used for database queries.

## Testing

The project includes comprehensive unit tests covering:

- **Basic date range extraction** (this month, next week, etc.)
- **Basic duration extraction** (3 hours, 6 months, etc.)
- **Quarter recognition** (2 quarters, last quarter)
- **Duration range processing** (4 to 6 months, 6 to 8 quarters)
- **Edge cases** (empty strings, invalid patterns)
- **Reference date variations**

### Test Coverage Goals

- Core extraction logic: ≥95%
- Post-processing: ≥90%
- Edge case handling: ≥85%
- Overall: ≥90%

## Limitations & Considerations

### Recognizers-Text Capabilities

✅ **Supported:**
- Date ranges (DateRange, DateTimeRange)
- Durations (Duration)
- Relative date periods (this/next/last)

⚠️ **Limitations:**
- Quarter recognition depends on library version (may require post-processing)
- Duration ranges (e.g., "4 to 6 months") require custom post-processing
- English language only in this example

### Post-Processing Requirements

For duration ranges, additional logic is needed to:
1. Parse the "X to Y" pattern
2. Calculate min/max start dates
3. Convert quarters to months if needed

## API Reference

### DateTimeExtractor Methods

#### ExtractDateRanges
```csharp
List<DateRangeResult> ExtractDateRanges(string text, DateTime? referenceDate = null)
```
Extracts date ranges from natural language text.

#### ExtractDurations
```csharp
List<DurationResult> ExtractDurations(string text)
```
Extracts durations from natural language text.

#### ExtractDurationRange
```csharp
DurationRangeWindow? ExtractDurationRange(string text, DateTime? referenceDate = null)
```
Extracts and processes duration ranges (e.g., "4 to 6 months").

## References

- [Recognizers-Text GitHub Repository](https://github.com/microsoft/Recognizers-Text)
- [DateTime Recognition Documentation](https://deepwiki.com/microsoft/Recognizers-Text/2.1-datetime-recognition)
- [.NET DateTime API Reference](https://learn.microsoft.com/en-us/dotnet/api/system.datetime)

## License

This example is provided for educational purposes. See the Recognizers-Text repository for library licensing.

## Contributing

This is an example project. For issues with the Recognizers-Text library itself, please refer to the [official repository](https://github.com/microsoft/Recognizers-Text).

## Questions Answered

This example specifically addresses:

1. ✅ **Does Recognizers-Text support date periods?** Yes, via DateRange entities.
2. ✅ **Does it support durations?** Yes, via Duration entities.
3. ⚠️ **Does it recognize quarters?** Partially - may require post-processing to convert quarters to months.
4. ✅ **Can it handle "4 to 6 months"?** With custom post-processing logic, yes.
5. ✅ **How to use for AI Search filters?** Convert extracted ranges to OData filter syntax.
