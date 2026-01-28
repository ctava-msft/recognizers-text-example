# Technical Findings: Recognizers-Text Capabilities

## Executive Summary

This document summarizes the findings from testing Microsoft Recognizers-Text library against the specific requirements for date range and duration extraction.

## Questions & Answers

### Q1: Does Recognizers-Text support extracting date periods (ranges)?
**Answer: ✅ YES**

The library natively supports `DateRange` entity type for expressions like:
- "this month"
- "next week"  
- "last quarter"
- "this year"

**Evidence**: All date range tests pass (11/11), demonstrating robust support for relative date periods.

### Q2: Does it support extracting durations?
**Answer: ✅ YES**

The library natively supports `Duration` entity type for expressions like:
- "3 hours" → 10,800 seconds
- "6 months" → 15,552,000 seconds
- "90 days" → 7,776,000 seconds

**Evidence**: All duration tests pass (12/12), confirming reliable duration extraction.

### Q3: Does it recognize "quarters" as a duration unit?
**Answer: ⚠️ PARTIAL**

**What works:**
- ✅ "last quarter" is recognized as a DateRange (Oct 1 - Jan 1)
- ✅ "next quarter" is recognized as a DateRange
- ✅ "this quarter" is recognized as a DateRange

**What doesn't work:**
- ❌ "2 quarters" is NOT recognized as a Duration
- ❌ "quarter" is NOT treated as a standard duration unit like "months" or "weeks"

**Workaround**: The implementation includes post-processing logic to convert:
```
"quarters" → "months" × 3
Example: "2 quarters" → 6 months
```

### Q4: Can it handle "last 4 to 6 months" (duration ranges)?
**Answer: ⚠️ REQUIRES POST-PROCESSING**

**What the library extracts:**
- ✅ Recognizes "4 to 6" as a numeric range (via Number recognizer)
- ✅ Recognizes "6 months" as a Duration
- ❌ Does NOT combine these into a structured duration range

**Solution**: The `ExtractDurationRange()` method implements custom logic:
1. Regex pattern: `(\d+) to (\d+) (month|week|day|year|quarter)`
2. Calculate min/max lookback periods
3. Convert to absolute date range

**Result**:
```
Input: "last 4 to 6 months"
Reference: 2026-01-28
Output:
  MinStart: 2025-07-28 (6 months back)
  MaxStart: 2025-09-28 (4 months back)
  End: 2026-01-28
```

### Q5: Can it handle "last 6 to 8 quarters"?
**Answer: ✅ YES, with post-processing**

The implementation:
1. Extracts "6 to 8" numeric range
2. Converts quarters → months (×3): 18-24 months
3. Calculates date window

**Result**:
```
Input: "last 6 to 8 quarters"
Reference: 2026-01-28
Output:
  MinStart: 2024-01-28 (24 months / 8 quarters back)
  MaxStart: 2024-07-28 (18 months / 6 quarters back)
  End: 2026-01-28
```

## Technical Details

### Date Range Behavior

The library returns **exclusive** end dates (standard practice in date range APIs):

| Input | Start | End (Exclusive) | Notes |
|-------|-------|----------------|-------|
| "this month" (Jan 2026) | 2026-01-01 | 2026-02-01 | End = first day of next month |
| "this year" (2026) | 2026-01-01 | 2027-01-01 | End = first day of next year |
| "last quarter" (Q4 2025) | 2025-10-01 | 2026-01-01 | End = first day of next quarter |

**Why exclusive end dates?**
- Simplifies date arithmetic (no need to worry about month lengths)
- Standard in many APIs (SQL Server, PostgreSQL, etc.)
- Works naturally with range queries: `start <= x < end`

For AI Search OData filters, use `<=` for the end date:
```
publishedDate ge 2025-07-28 and publishedDate le 2026-01-28
```

### Post-Processing Required For

1. **Duration Ranges** ("X to Y <unit>")
   - Regex-based extraction
   - Manual calculation of min/max start dates

2. **Quarter as Duration Unit** ("X quarters")
   - Conversion: 1 quarter = 3 months
   - Applied before date arithmetic

3. **Timezone Conversions** (not implemented)
   - Library works with local dates
   - Add timezone handling if needed

## Validation Results

### Test Coverage
- **37 tests total**
- **37 passing (100%)**
- **0 failing**
- **0 skipped**

### Categories Tested
1. ✅ Basic date ranges (this/next/last + month/week/quarter/year)
2. ✅ Basic durations (hours, days, weeks, months)
3. ✅ Duration ranges (X to Y months/quarters/weeks)
4. ✅ Edge cases (empty strings, invalid patterns)
5. ✅ Reference date variations
6. ✅ Exclusive end date behavior

## Recommendations

### ✅ Recommended: Use Recognizers-Text for

1. **Date range extraction** - Excellent native support
2. **Duration extraction** - Reliable for standard units (hours, days, weeks, months, years)
3. **Natural language parsing** - Handles many variations

### ⚠️ Be Aware

1. **Duration ranges require custom logic** - Not natively supported
2. **Quarters as duration units** - Need conversion to months
3. **Exclusive end dates** - Adjust your queries accordingly
4. **English only** (in this example) - Multi-language requires additional setup

### 🔧 Post-Processing Patterns

The implementation provides reusable patterns for:
- Duration range extraction (regex-based)
- Quarter-to-month conversion
- Absolute date calculation from relative periods
- OData filter generation for AI Search

## Next Steps for Production Use

1. **Validate with real user queries**
   - Test against actual search patterns
   - Collect edge cases
   - Adjust regex patterns if needed

2. **Add error handling**
   - Ambiguous date references
   - Invalid date ranges
   - Timezone edge cases

3. **Performance tuning**
   - Cache compiled regex patterns
   - Consider pre-computed lookups for common phrases
   - Profile with production data volumes

4. **Integration testing**
   - Test with AI Search filters
   - Validate query performance
   - Ensure date range boundaries work correctly

## Conclusion

Microsoft Recognizers-Text provides **excellent support** for date range and duration extraction from natural language. With the addition of custom post-processing logic for duration ranges and quarter handling, it fully meets the requirements outlined in the original specification.

**Confidence Level**: High ✅

The library is suitable for the described use case (filtering AI Search results by date ranges extracted from natural language queries), provided the documented post-processing logic is applied for duration ranges and quarter handling.

## References

- [Recognizers-Text GitHub](https://github.com/microsoft/Recognizers-Text)
- [DateTime Recognition Docs](https://deepwiki.com/microsoft/Recognizers-Text/2.1-datetime-recognition)
- [Implementation Code](src/RecognizersTextExample/Services/DateTimeExtractor.cs)
- [Test Suite](tests/RecognizersTextExample.Tests/)
