# Quick Start Guide

## Build and Run Commands

### 1. Restore Dependencies
```powershell
cd c:\Users\christava\Documents\src\github.com\ctava-msft\customers-top\humana-military-top\recognizers-text-example
dotnet restore
```

### 2. Build the Solution
```powershell
dotnet build
```

### 3. Run the Demo
```powershell
dotnet run --project src/RecognizersTextExample/RecognizersTextExample.csproj
```

**Choose option 2** for AI Search PublicationDate filter examples (recommended)  
**Choose option 1** for basic DateTime extraction examples

### 4. Run All Tests
```powershell
dotnet test
```

### 5. Run Tests with Verbose Output
```powershell
dotnet test --logger "console;verbosity=detailed"
```

### 6. Run Tests with Coverage
```powershell
dotnet test --collect:"XPlat Code Coverage"
```

## Expected Demo Output

### Option 2: AI Search PublicationDate Filter Examples (NEW)

The console application will demonstrate **12 real-world user queries** and show:
1. The extracted date information
2. The generated AI Search OData filter for PublicationDate
3. Filter explanations
4. Alternative interpretations for duration ranges

**Example Output**:
```
📝 USER QUERY: "Documents from the last 4 to 6 months"
   Extracted phrase: "last 4 to 6 months"
   
   ✅ Extracted Duration Range: 4-6 month
   📅 Date Window: 2025-07-28 to 2026-01-28
   
   🔍 AI Search Filter (RECOMMENDED):
      PublicationDate ge 2025-07-28T00:00:00Z and PublicationDate le 2026-01-28T00:00:00Z
   
   💡 Filter Explanation:
      - Uses MinStart (2025-07-28) for maximum coverage
      - Captures all documents in the 4-6 month range
```

### Option 1: Basic DateTime Extraction

The console application will demonstrate:

1. **Date Range Extraction**
   - "this month" → 2026-01-01 to 2026-01-31
   - "next week" → [Next Monday to Sunday]
   - "last quarter" → 2025-10-01 to 2025-12-31

2. **Duration Extraction**
   - "3 hours" → 10800 seconds
   - "6 months" → ~15.7M seconds
   - "2 quarters" → ~15.7M seconds (if recognized)

3. **Duration Range Processing**
   - "last 4 to 6 months" → MinStart: 2025-07-28, MaxStart: 2025-09-28, End: 2026-01-28
   - "last 6 to 8 quarters" → 18-24 month window

## Test Results Summary

You should see test results for:
- ✅ 11 tests in DateRangeExtractionTests
- ✅ 12 tests in DurationExtractionTests  
- ✅ 14 tests in DurationRangeExtractionTests
- ✅ 13 tests in AiSearchFilterBuilderTests (NEW)
- **Total: 50 unit tests** - All passing!

## Key Files

| File | Purpose |
|------|---------|
| [constitution.md](constitution.md) | Project scope and goals |
| [specification.md](specification.md) | Detailed requirements |
| [README.md](README.md) | Complete documentation |
| [AI_SEARCH_INTEGRATION.md](AI_SEARCH_INTEGRATION.md) | **AI Search integration guide (NEW)** |
| [ENHANCED_EXAMPLES.md](ENHANCED_EXAMPLES.md) | **Enhancement summary (NEW)** |
| [Program.cs](src/RecognizersTextExample/Program.cs) | Demo application |
| [AiSearchExamples.cs](src/RecognizersTextExample/AiSearchExamples.cs) | **AI Search demo (NEW)** |
| [DateTimeExtractor.cs](src/RecognizersTextExample/Services/DateTimeExtractor.cs) | Core extraction logic |
| [AiSearchFilterBuilder.cs](src/RecognizersTextExample/Services/AiSearchFilterBuilder.cs) | **Filter builder (NEW)** |

## Troubleshooting

### Issue: NuGet package restore fails
**Solution**: Ensure you have .NET 8.0 SDK installed:
```powershell
dotnet --version
```

### Issue: Tests fail on date calculations
**Solution**: Tests use fixed reference date (2026-01-28). Ensure your system date doesn't affect relative date calculations.

### Issue: "quarters" not recognized
**Solution**: The library may not natively support quarters. The code includes post-processing to convert quarters → months.

## Next Steps

1. ✅ Build and run the demo
2. ✅ Review console output
3. ✅ Run unit tests to verify functionality
4. ✅ Examine raw resolution payloads
5. 🔄 Adapt the code for your AI Search integration

## Integration with AI Search

To use with Azure AI Search filters:

```csharp
var result = extractor.ExtractDurationRange("last 4 to 6 months", DateTime.Now);

// OData filter syntax
var filter = $"publishedDate ge {result.MinStart:yyyy-MM-dd} " +
             $"and publishedDate le {result.End:yyyy-MM-dd}";

// Use in search query
var searchOptions = new SearchOptions
{
    Filter = filter
};
```

## Questions?

Refer to:
- [README.md](README.md) for complete documentation
- [specification.md](specification.md) for detailed requirements
- [Recognizers-Text repo](https://github.com/microsoft/Recognizers-Text) for library details
