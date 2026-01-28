# AI Search Integration Guide

## Overview

This guide demonstrates how to translate natural language date queries into Azure AI Search OData filters for the `PublicationDate` field (DateTimeOffset type).

## Quick Reference

### Common User Queries → AI Search Filters

| User Query | Extracted Phrase | AI Search Filter |
|------------|------------------|------------------|
| "Show me documents from this month" | this month | `PublicationDate ge 2026-01-01T00:00:00Z and PublicationDate lt 2026-02-01T00:00:00Z` |
| "Last week's publications" | last week | `PublicationDate ge 2026-01-20T00:00:00Z and PublicationDate lt 2026-01-27T00:00:00Z` |
| "Documents from last 4 to 6 months" | last 4 to 6 months | `PublicationDate ge 2025-07-28T00:00:00Z and PublicationDate le 2026-01-28T00:00:00Z` |
| "Q4 2025 publications" | last quarter | `PublicationDate ge 2025-10-01T00:00:00Z and PublicationDate lt 2026-01-01T00:00:00Z` |
| "Past 6 to 8 quarters" | last 6 to 8 quarters | `PublicationDate ge 2024-01-28T00:00:00Z and PublicationDate le 2026-01-28T00:00:00Z` |

## Implementation Pattern

### Step 1: Extract Date Information

```csharp
using RecognizersTextExample.Services;

var extractor = new DateTimeExtractor();
var referenceDate = DateTime.Now; // or DateTime.UtcNow for consistency

// Try to extract as a date range
var dateRanges = extractor.ExtractDateRanges(userQuery, referenceDate);

if (dateRanges.Any())
{
    // Simple date range extracted (e.g., "this month", "last week")
    var dateRange = dateRanges.First();
    // Proceed to Step 2
}
else
{
    // Try to extract as a duration range (e.g., "4 to 6 months")
    var durationWindow = extractor.ExtractDurationRange(userQuery, referenceDate);
    
    if (durationWindow != null)
    {
        // Duration range extracted
        // Proceed to Step 2
    }
}
```

### Step 2: Build AI Search Filter

```csharp
var filterBuilder = new AiSearchFilterBuilder("PublicationDate");

// For simple date ranges
if (dateRanges.Any())
{
    var filter = filterBuilder.BuildFilter(dateRanges.First());
    // Result: "PublicationDate ge 2026-01-01T00:00:00Z and PublicationDate lt 2026-02-01T00:00:00Z"
}

// For duration ranges
if (durationWindow != null)
{
    var filter = filterBuilder.BuildFilter(durationWindow);
    // Result: "PublicationDate ge 2025-07-28T00:00:00Z and PublicationDate le 2026-01-28T00:00:00Z"
}
```

### Step 3: Execute AI Search Query

```csharp
using Azure.Search.Documents;

var searchClient = new SearchClient(endpoint, indexName, credential);

var searchOptions = new SearchOptions
{
    Filter = filter,
    Size = 50,
    OrderBy = { "PublicationDate desc" }
};

var results = await searchClient.SearchAsync<Document>(searchText, searchOptions);
```

## Complete Example

```csharp
using Azure.Search.Documents;
using RecognizersTextExample.Services;

public class SearchService
{
    private readonly SearchClient _searchClient;
    private readonly DateTimeExtractor _extractor;
    private readonly AiSearchFilterBuilder _filterBuilder;

    public SearchService(SearchClient searchClient)
    {
        _searchClient = searchClient;
        _extractor = new DateTimeExtractor();
        _filterBuilder = new AiSearchFilterBuilder("PublicationDate");
    }

    public async Task<SearchResults<Document>> SearchWithNaturalLanguageDate(
        string searchText, 
        string naturalLanguageDateFilter)
    {
        var referenceDate = DateTime.UtcNow;
        string? filter = null;

        // Try date range extraction first
        var dateRanges = _extractor.ExtractDateRanges(naturalLanguageDateFilter, referenceDate);
        
        if (dateRanges.Any())
        {
            filter = _filterBuilder.BuildFilter(dateRanges.First());
        }
        else
        {
            // Try duration range extraction
            var durationWindow = _extractor.ExtractDurationRange(naturalLanguageDateFilter, referenceDate);
            
            if (durationWindow != null)
            {
                filter = _filterBuilder.BuildFilter(durationWindow);
            }
        }

        var searchOptions = new SearchOptions
        {
            Filter = filter,
            Size = 50,
            OrderBy = { "PublicationDate desc" },
            IncludeTotalCount = true
        };

        return await _searchClient.SearchAsync<Document>(searchText, searchOptions);
    }
}

// Usage
var results = await searchService.SearchWithNaturalLanguageDate(
    searchText: "machine learning",
    naturalLanguageDateFilter: "last 4 to 6 months"
);

foreach (var result in results.GetResults())
{
    Console.WriteLine($"{result.Document["DocumentTitle"]} - {result.Document["PublicationDate"]}");
}
```

## Handling Edge Cases

### Multiple Date Interpretations

When a query has ambiguous dates, Recognizers-Text may return multiple interpretations:

```csharp
var dateRanges = extractor.ExtractDateRanges("May", referenceDate);
// Could return: May 2026 (future) or May 2025 (past)

// Strategy 1: Use the most recent past interpretation
var pastRanges = dateRanges.Where(r => r.Start < referenceDate).OrderByDescending(r => r.Start);
if (pastRanges.Any())
{
    filter = filterBuilder.BuildFilter(pastRanges.First());
}

// Strategy 2: Create OR filter for all interpretations
if (dateRanges.Count > 1)
{
    filter = filterBuilder.BuildFilterOr(dateRanges);
    // Result: "(PublicationDate ge ... and PublicationDate lt ...) or (PublicationDate ge ... and PublicationDate lt ...)"
}
```

### Duration Range Interpretation

For queries like "last 4 to 6 months", you have two interpretation options:

```csharp
var window = extractor.ExtractDurationRange("last 4 to 6 months", referenceDate);

// Option 1: COMPREHENSIVE (recommended) - captures all documents in the range
var wideFilter = filterBuilder.BuildFilter(window);
// PublicationDate ge 2025-07-28 (6 months) and PublicationDate le 2026-01-28

// Option 2: NARROW - only documents from exactly 4 months ago or newer
var (narrowFilter, _) = filterBuilder.BuildFilterAlternatives(window);
// PublicationDate ge 2025-09-28 (4 months) and PublicationDate le 2026-01-28
```

**Recommendation**: Use the COMPREHENSIVE filter (Option 1) as it matches user intent better.

### Combining with Other Filters

```csharp
// Date filter
var dateFilter = filterBuilder.BuildFilter(dateRange);

// Document type filter
var typeFilter = "Type eq 'Article'";

// Combine with AND
var combinedFilter = filterBuilder.CombineFiltersAnd(dateFilter, typeFilter);

var searchOptions = new SearchOptions
{
    Filter = combinedFilter
    // Result: "(PublicationDate ge ... and PublicationDate lt ...) and (Type eq 'Article')"
};
```

## Real-World Natural Language Variations

Users may express date queries in many ways. Here are patterns that work:

### Relative Periods (Native Support ✅)
- "this month", "current month"
- "last week", "previous week"
- "this quarter", "current quarter"
- "last year", "previous year"
- "next month", "upcoming month"

### Duration Ranges (Requires Post-Processing ⚠️)
- "last 4 to 6 months"
- "past 6 to 8 quarters"
- "2 to 3 weeks ago"
- "30 to 60 days ago"
- "1 to 2 years ago"

### Specific Periods (Native Support ✅)
- "December 2025"
- "Q4 2025"
- "Summer 2025"
- "2025"

### Not Directly Supported (Requires Additional Logic ❌)
- "Recent documents" (ambiguous - define threshold)
- "Old documents" (ambiguous - define threshold)
- "Between March and June" (requires two extractions and combination)

## Performance Considerations

### Caching Strategy

For frequently used date ranges:

```csharp
public class CachedSearchService
{
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public string GetOrCreateDateFilter(string naturalLanguageDate, DateTime referenceDate)
    {
        var cacheKey = $"filter:{naturalLanguageDate}:{referenceDate:yyyyMMddHH}";
        
        return _cache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            
            // Extract and build filter
            var dateRanges = _extractor.ExtractDateRanges(naturalLanguageDate, referenceDate);
            return dateRanges.Any() 
                ? _filterBuilder.BuildFilter(dateRanges.First()) 
                : null;
        });
    }
}
```

### Pre-computed Common Filters

For very common queries, pre-compute filters:

```csharp
public static class CommonFilters
{
    public static string ThisMonth(DateTime referenceDate)
    {
        var start = new DateTime(referenceDate.Year, referenceDate.Month, 1);
        var end = start.AddMonths(1);
        return $"PublicationDate ge {FormatDate(start)} and PublicationDate lt {FormatDate(end)}";
    }

    public static string LastQuarter(DateTime referenceDate)
    {
        var currentQuarter = (referenceDate.Month - 1) / 3;
        var lastQuarter = currentQuarter == 0 ? 3 : currentQuarter - 1;
        var year = currentQuarter == 0 ? referenceDate.Year - 1 : referenceDate.Year;
        
        var start = new DateTime(year, lastQuarter * 3 + 1, 1);
        var end = start.AddMonths(3);
        return $"PublicationDate ge {FormatDate(start)} and PublicationDate lt {FormatDate(end)}";
    }
}
```

## Testing Strategy

### Unit Tests for Filter Generation

```csharp
[Fact]
public void BuildFilter_ThisMonth_GeneratesCorrectFilter()
{
    // Arrange
    var referenceDate = new DateTime(2026, 1, 28);
    var extractor = new DateTimeExtractor();
    var filterBuilder = new AiSearchFilterBuilder("PublicationDate");
    
    // Act
    var dateRanges = extractor.ExtractDateRanges("this month", referenceDate);
    var filter = filterBuilder.BuildFilter(dateRanges.First());
    
    // Assert
    Assert.Equal(
        "PublicationDate ge 2026-01-01T00:00:00Z and PublicationDate lt 2026-02-01T00:00:00Z",
        filter
    );
}
```

### Integration Tests with AI Search

```csharp
[Fact]
public async Task SearchWithDateFilter_ReturnsMatchingDocuments()
{
    // Arrange
    var searchClient = CreateTestSearchClient();
    var service = new SearchService(searchClient);
    
    // Act
    var results = await service.SearchWithNaturalLanguageDate(
        "machine learning",
        "last 6 months"
    );
    
    // Assert
    var documents = results.GetResults().ToList();
    Assert.All(documents, doc =>
    {
        var pubDate = (DateTime)doc.Document["PublicationDate"];
        Assert.True(pubDate >= DateTime.UtcNow.AddMonths(-6));
    });
}
```

## Troubleshooting

### Issue: Filter returns no results

**Problem**: Date filter is too restrictive or dates are in wrong timezone

**Solution**:
1. Log the generated filter to verify dates
2. Check if PublicationDate values in index are UTC
3. Ensure reference date is in the same timezone

```csharp
// Add logging
var filter = filterBuilder.BuildFilter(dateRange);
_logger.LogInformation($"Generated filter: {filter}");
_logger.LogInformation($"Reference date: {referenceDate:O}");
```

### Issue: Query extracts wrong date range

**Problem**: Recognizers-Text interprets date differently than expected

**Solution**:
1. Test with fixed reference dates to ensure consistency
2. Log extracted date ranges for debugging
3. Consider providing hint to user about interpretation

```csharp
var dateRanges = extractor.ExtractDateRanges(query, referenceDate);
if (dateRanges.Any())
{
    var range = dateRanges.First();
    _logger.LogInformation($"Extracted: {range.Start:yyyy-MM-dd} to {range.End:yyyy-MM-dd}");
    
    // Show interpretation to user
    return new SearchResult
    {
        InterpretedAs = $"Searching documents from {range.Start:MMMM d, yyyy} to {range.End:MMMM d, yyyy}",
        Documents = results
    };
}
```

## Advanced: Handling Complex Combinations

For queries like "documents from Q3 and Q4 2025":

```csharp
public string BuildComplexFilter(string query, DateTime referenceDate)
{
    // Extract both "Q3 2025" and "Q4 2025"
    var q3Ranges = extractor.ExtractDateRanges("Q3 2025", referenceDate);
    var q4Ranges = extractor.ExtractDateRanges("Q4 2025", referenceDate);
    
    var allRanges = new List<DateRangeResult>();
    allRanges.AddRange(q3Ranges);
    allRanges.AddRange(q4Ranges);
    
    // Combine with OR
    return filterBuilder.BuildFilterOr(allRanges);
}
```

## Summary

✅ **Best Practices**:
- Always use UTC for reference dates
- Cache generated filters for common queries
- Log interpretations for debugging
- Show date interpretation to users
- Use COMPREHENSIVE filters for duration ranges
- Handle null/empty extraction results gracefully

⚠️ **Limitations**:
- Quarters as duration units require post-processing (1 quarter = 3 months)
- Duration ranges (e.g., "4 to 6 months") require custom logic
- Ambiguous queries may need clarification from user

🚀 **Result**:
Natural language date queries are reliably translated into precise AI Search filters on the PublicationDate field, enabling intuitive search experiences for end users.
