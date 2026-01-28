# SpecKit Constitution: Recognizers-Text Date Range & Duration Example

## Project Overview

This project demonstrates the use of Microsoft Recognizers-Text library for extracting structured date ranges and durations from natural language text, with a focus on complex scenarios involving duration ranges and non-standard time units.

## Goals

1. **Demonstrate DateTime Recognition**: Showcase the library's ability to extract DateRange and Duration entities from natural language
2. **Handle Complex Scenarios**: Support extraction of:
   - Duration ranges (e.g., "last 4 to 6 months")
   - Non-standard time units (e.g., "quarters")
   - Relative date periods (e.g., "this month", "next week")
3. **Provide Actionable Data**: Transform extracted entities into structured start/end timestamps suitable for database queries and filters
4. **Validation Pattern**: Serve as a low-risk validation tool before integration into larger systems (e.g., AI Search filters)

## Scope

### In Scope
- Console application demonstrating Recognizers-Text DateTime extraction
- Support for DateRange, Duration, and DateTime entity types
- Post-processing logic for duration ranges (min/max calculations)
- Mapping relative periods to absolute timestamps
- Comprehensive unit tests covering edge cases
- Clear documentation of resolution payload structures

### Out of Scope
- Integration with AI Search or other external systems
- User interface beyond console output
- Custom recognizer training or model tuning
- Support for non-English languages (English-only for this example)
- Complex date arithmetic beyond library capabilities

## Constraints

### Technical
- **.NET Version**: .NET 6.0 or higher
- **Library**: Microsoft.Recognizers.Text.DateTime (latest stable version)
- **Testing Framework**: xUnit
- **Language**: C# 10+

### Design Principles
1. **Simplicity**: Keep code focused on demonstrating library capabilities
2. **Transparency**: Log and display raw resolution payloads for inspection
3. **Extensibility**: Design post-processing logic to be easily adapted
4. **Testability**: Ensure all extraction logic is unit testable

## Success Criteria

1. Successfully extract structured date ranges from phrases like:
   - "this month"
   - "next week"
   - "last quarter"

2. Successfully extract durations from phrases like:
   - "3 hours"
   - "6 months"
   - "2 quarters"

3. Handle and post-process duration ranges:
   - "last 4 to 6 months" → calculate start range
   - "6 to 8 quarters" → calculate start range

4. Convert relative dates to absolute timestamps based on reference date

5. Achieve ≥90% test coverage on extraction and post-processing logic

## Non-Goals

- This is **not** a production-ready service
- This does **not** implement custom date parsing beyond Recognizers-Text
- This does **not** handle timezone conversions
- This does **not** provide localization beyond English

## Key Questions to Answer

1. Does Recognizers-Text recognize "quarters" as a duration unit?
2. How does the library handle duration ranges (e.g., "4 to 6 months")?
3. What is the structure of the `Resolution["values"]` payload for different entity types?
4. What post-processing is needed to convert duration ranges into absolute date ranges?

## References

- [Recognizers-Text GitHub Repository](https://github.com/microsoft/Recognizers-Text)
- [DateTime Recognition Documentation](https://deepwiki.com/microsoft/Recognizers-Text/2.1-datetime-recognition)
- [.NET DateTime API Reference](https://learn.microsoft.com/en-us/dotnet/api/system.datetime)
