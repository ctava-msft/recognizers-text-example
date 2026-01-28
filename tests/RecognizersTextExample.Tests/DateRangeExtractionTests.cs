using RecognizersTextExample.Services;
using Xunit;

namespace RecognizersTextExample.Tests;

/// <summary>
/// Tests for date range extraction functionality.
/// </summary>
public class DateRangeExtractionTests
{
    private readonly DateTimeExtractor _extractor;
    private readonly DateTime _referenceDate;

    public DateRangeExtractionTests()
    {
        _extractor = new DateTimeExtractor();
        _referenceDate = new DateTime(2026, 1, 28); // Fixed reference date for testing
    }

    [Fact]
    public void ExtractDateRanges_ThisMonth_ReturnsCurrentMonthRange()
    {
        // Arrange
        var input = "this month";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(new DateTime(2026, 1, 1), result.Start);
        Assert.Equal(new DateTime(2026, 2, 1), result.End); // Exclusive end date
    }

    [Fact]
    public void ExtractDateRanges_NextWeek_ReturnsNextWeekRange()
    {
        // Arrange
        var input = "next week";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        // Next week should start on Monday
        Assert.True(result.Start > _referenceDate);
        Assert.Equal(DayOfWeek.Monday, result.Start.DayOfWeek);
    }

    [Fact]
    public void ExtractDateRanges_LastQuarter_ReturnsPreviousQuarterRange()
    {
        // Arrange
        var input = "last quarter";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        // Q4 2025: Oct 1 - Jan 1 (exclusive)
        Assert.Equal(new DateTime(2025, 10, 1), result.Start);
        Assert.Equal(new DateTime(2026, 1, 1), result.End); // Exclusive end date
    }

    [Fact]
    public void ExtractDateRanges_ThisYear_ReturnsCurrentYearRange()
    {
        // Arrange
        var input = "this year";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(new DateTime(2026, 1, 1), result.Start);
        Assert.Equal(new DateTime(2027, 1, 1), result.End); // Exclusive end date
    }

    [Fact]
    public void ExtractDateRanges_EmptyString_ReturnsEmptyList()
    {
        // Arrange
        var input = "";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractDateRanges_NullString_ReturnsEmptyList()
    {
        // Arrange
        string? input = null;

        // Act
        var results = _extractor.ExtractDateRanges(input!, _referenceDate);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractDateRanges_UnrecognizedPattern_ReturnsEmptyList()
    {
        // Arrange
        var input = "some random text without dates";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractDateRanges_LastMonth_ReturnsPreviousMonthRange()
    {
        // Arrange
        var input = "last month";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(new DateTime(2025, 12, 1), result.Start);
        Assert.Equal(new DateTime(2026, 1, 1), result.End); // Exclusive end date
    }

    [Fact]
    public void ExtractDateRanges_NextYear_ReturnsNextYearRange()
    {
        // Arrange
        var input = "next year";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(new DateTime(2027, 1, 1), result.Start);
        Assert.Equal(new DateTime(2028, 1, 1), result.End); // Exclusive end date
    }

    [Fact]
    public void ExtractDateRanges_SetsEntityTypeCorrectly()
    {
        // Arrange
        var input = "this month";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Contains("daterange", result.EntityType.ToLower());
    }

    [Fact]
    public void ExtractDateRanges_SetsInputTextCorrectly()
    {
        // Arrange
        var input = "this month";

        // Act
        var results = _extractor.ExtractDateRanges(input, _referenceDate);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(input, result.InputText);
    }
}
