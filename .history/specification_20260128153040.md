# Specification: Recognizers-Text Date Range & Duration Extraction

## 1. Overview

This specification defines the requirements for a C# console application that demonstrates the extraction and processing of date ranges and durations from natural language text using Microsoft Recognizers-Text library.

## 2. Functional Requirements

### 2.1 Core Entity Extraction

#### FR-1: DateRange Extraction
**Description**: Extract date ranges from natural language phrases  
**Input**: Natural language text containing relative date periods  
**Output**: Structured date range with start and end dates  

**Test Cases**:
| Input Text | Expected Entity Type | Expected Resolution |
|------------|---------------------|---------------------|
| "this month" | DateRange | Start: 1st of current month, End: Last day of current month |
| "next week" | DateRange | Start: Monday of next week, End: Sunday of next week |
| "last quarter" | DateRange | Start: First day of previous quarter, End: Last day of previous quarter |
| "this year" | DateRange | Start: Jan 1 current year, End: Dec 31 current year |

#### FR-2: Duration Extraction
**Description**: Extract time durations from natural language  
**Input**: Text containing duration phrases  
**Output**: Structured duration value in seconds or normalized units  

**Test Cases**:
| Input Text | Expected Entity Type | Expected Value |
|------------|---------------------|----------------|
| "3 hours" | Duration | 10800 seconds (or 3 hours) |
| "6 months" | Duration | ~15,768,000 seconds (or 6 months) |
| "2 weeks" | Duration | 1,209,600 seconds (or 14 days) |
| "90 days" | Duration | 7,776,000 seconds (or 90 days) |

#### FR-3: Quarter Unit Recognition
**Description**: Recognize "quarter" as a valid duration unit  
**Input**: Text containing "quarter" or "quarters"  
**Output**: Duration entity with quarter-based value  

**Test Cases**:
| Input Text | Expected Behavior |
|------------|-------------------|
| "2 quarters" | Extract as Duration (6 months or ~183 days) |
| "last quarter" | Extract as DateRange (previous 3-month period) |
| "next quarter" | Extract as DateRange (upcoming 3-month period) |

**Note**: If Recognizers-Text doesn't natively support quarters, post-processing must convert quarter → 3 months.

### 2.2 Advanced Scenarios

#### FR-4: Duration Range Extraction
**Description**: Extract and process duration ranges (min-max durations)  
**Input**: Text with duration ranges (e.g., "4 to 6 months")  
**Output**: Two date ranges representing the minimum and maximum lookback periods  

**Algorithm**:
```
Given: "last 4 to 6 months" and referenceDate = 2026-01-28

1. Extract numeric range: [4, 6]
2. Extract unit: "months"
3. Calculate:
   - maxStart = referenceDate - 6 months = 2025-07-28
   - minStart = referenceDate - 4 months = 2025-09-28
   - end = referenceDate
4. Return: DateRangeWindow { MinStart: 2025-07-28, MaxStart: 2025-09-28, End: 2026-01-28 }
```

**Test Cases**:
| Input | Reference Date | Expected MinStart | Expected MaxStart | Expected End |
|-------|----------------|-------------------|-------------------|--------------|
| "last 4 to 6 months" | 2026-01-28 | 2025-09-28 | 2025-07-28 | 2026-01-28 |
| "last 6 to 8 quarters" | 2026-01-28 | 2024-01-28 | 2023-07-28 | 2026-01-28 |
| "last 2 to 3 weeks" | 2026-01-28 | 2026-01-14 | 2026-01-07 | 2026-01-28 |

#### FR-5: Absolute Date Conversion
**Description**: Convert relative date periods to absolute timestamps  
**Input**: Extracted DateRange entity with relative values  
**Output**: Absolute DateTime values suitable for database queries  

**Requirements**:
- Accept a reference date (default: DateTime.Now)
- Calculate absolute start/end based on the reference
- Return ISO 8601 formatted timestamps

### 2.3 Post-Processing

#### FR-6: Resolution Payload Inspection
**Description**: Parse and display the raw `Resolution["values"]` payload  
**Output Format**:
```json
{
  "type": "daterange",
  "start": "2026-01-01",
  "end": "2026-01-31",
  "timex": "2026-01"
}
```

#### FR-7: Multi-Value Handling
**Description**: Handle cases where Recognizers-Text returns multiple interpretations  
**Behavior**:
- Display all interpretations
- Select the most specific interpretation (prefer explicit dates over fuzzy ones)
- Log ambiguity warnings

## 3. Non-Functional Requirements

### NFR-1: Performance
- Entity extraction must complete in < 100ms per input text
- Memory usage must remain < 50MB for typical workloads

### NFR-2: Reliability
- Handle invalid input gracefully (return empty results, not exceptions)
- Support null/empty string inputs
- Log warnings for unrecognized patterns

### NFR-3: Maintainability
- Code must be organized into logical classes (Extractor, Processor, Formatter)
- All public methods must have XML documentation comments
- Configuration values (culture, reference date) must be easily adjustable

### NFR-4: Testability
- All extraction and processing logic must be unit testable
- Test coverage ≥ 90% for core logic
- Tests must use fixed reference dates (no DateTime.Now in tests)

## 4. Data Models

### 4.1 DateRangeResult
```csharp
public class DateRangeResult
{
    public string InputText { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string EntityType { get; set; }
    public string Timex { get; set; }
    public double ConfidenceScore { get; set; }
}
```

### 4.2 DurationResult
```csharp
public class DurationResult
{
    public string InputText { get; set; }
    public double ValueInSeconds { get; set; }
    public string Unit { get; set; }
    public string EntityType { get; set; }
}
```

### 4.3 DurationRangeWindow
```csharp
public class DurationRangeWindow
{
    public DateTime MinStart { get; set; }
    public DateTime MaxStart { get; set; }
    public DateTime End { get; set; }
    public string InputText { get; set; }
}
```

## 5. API Interface

### 5.1 DateTimeExtractor Class
```csharp
public interface IDateTimeExtractor
{
    List<DateRangeResult> ExtractDateRanges(string text, DateTime? referenceDate = null);
    List<DurationResult> ExtractDurations(string text);
    DurationRangeWindow ExtractDurationRange(string text, DateTime? referenceDate = null);
}
```

## 6. Test Scenarios

### 6.1 Unit Test Categories

1. **Basic Date Range Tests**
   - this month, next week, last year
   - Verify start/end dates against known reference dates

2. **Basic Duration Tests**
   - 3 hours, 6 months, 90 days
   - Verify value in seconds

3. **Quarter Recognition Tests**
   - "2 quarters" → 6 months
   - "last quarter" → previous Q1/Q2/Q3/Q4

4. **Duration Range Tests**
   - "4 to 6 months" → [MinStart, MaxStart, End]
   - "6 to 8 quarters" → [MinStart, MaxStart, End]

5. **Edge Cases**
   - Empty string
   - Unrecognized patterns
   - Multiple date entities in one string

6. **Reference Date Tests**
   - Verify calculations with different reference dates
   - Test end-of-month boundary conditions

### 6.2 Expected Test Coverage
- Core extraction logic: 95%
- Post-processing: 90%
- Edge case handling: 85%
- Overall: ≥90%

## 7. Output Examples

### Console Output Format
```
=== Recognizers-Text DateTime Extraction Demo ===

Input: "last 4 to 6 months"
Reference Date: 2026-01-28

Extracted Entities:
  [1] NumberRange: 4-6
  [2] Duration: months

Post-Processed Result:
  Type: DurationRange
  Min Start: 2025-09-28T00:00:00Z
  Max Start: 2025-07-28T00:00:00Z
  End: 2026-01-28T00:00:00Z

Raw Resolution:
  {
    "values": [...]
  }
```

## 8. Dependencies

- **Microsoft.Recognizers.Text.DateTime** (≥1.8.x)
- **.NET 6.0 SDK** or higher
- **xUnit** (≥2.4.x) for testing
- **Newtonsoft.Json** or **System.Text.Json** for payload serialization

## 9. Acceptance Criteria

- [ ] All FR-1 through FR-7 requirements implemented
- [ ] All NFR-1 through NFR-4 requirements met
- [ ] Unit tests passing with ≥90% coverage
- [ ] Console app successfully runs all example scenarios
- [ ] Documentation clearly explains how to interpret results
- [ ] Code compiles without warnings on .NET 6.0+

## 10. Future Enhancements (Out of Scope for v1)

- Support for additional languages (Spanish, French, etc.)
- Custom recognizer models for domain-specific terminology
- Integration with AI Search filters
- REST API wrapper
- Timezone-aware conversions
