using RecognizersTextExample.Services;
using Xunit;

namespace RecognizersTextExample.Tests;

/// <summary>
/// Tests for duration range extraction functionality.
/// These tests cover the complex scenario of extracting duration ranges like "4 to 6 months".
/// </summary>
public class DurationRangeExtractionTests
{
    private readonly DateTimeExtractor _extractor;
    private readonly DateTime _referenceDate;

    public DurationRangeExtractionTests()
    {
        _extractor = new DateTimeExtractor();
        _referenceDate = new DateTime(2026, 1, 28);
    }

    [Fact]
    public void ExtractDurationRange_Last4To6Months_ReturnsCorrectWindow()
    {
        // Arrange
        var input = "last 4 to 6 months";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new DateTime(2025, 7, 28), result.MinStart); // 6 months back
        Assert.Equal(new DateTime(2025, 9, 28), result.MaxStart); // 4 months back
        Assert.Equal(_referenceDate, result.End);
        Assert.Equal(4, result.MinValue);
        Assert.Equal(6, result.MaxValue);
        Assert.Contains("month", result.Unit.ToLower());
    }

    [Fact]
    public void ExtractDurationRange_Last6To8Quarters_ReturnsCorrectWindow()
    {
        // Arrange
        var input = "last 6 to 8 quarters";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        // 8 quarters = 24 months back
        Assert.Equal(new DateTime(2024, 1, 28), result.MinStart);
        // 6 quarters = 18 months back
        Assert.Equal(new DateTime(2024, 7, 28), result.MaxStart);
        Assert.Equal(_referenceDate, result.End);
    }

    [Fact]
    public void ExtractDurationRange_Last2To3Weeks_ReturnsCorrectWindow()
    {
        // Arrange
        var input = "last 2 to 3 weeks";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new DateTime(2026, 1, 7), result.MinStart); // 3 weeks back (21 days)
        Assert.Equal(new DateTime(2026, 1, 14), result.MaxStart); // 2 weeks back (14 days)
        Assert.Equal(_referenceDate, result.End);
        Assert.Equal(2, result.MinValue);
        Assert.Equal(3, result.MaxValue);
        Assert.Contains("week", result.Unit.ToLower());
    }

    [Fact]
    public void ExtractDurationRange_Last1To2Years_ReturnsCorrectWindow()
    {
        // Arrange
        var input = "last 1 to 2 years";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new DateTime(2024, 1, 28), result.MinStart); // 2 years back
        Assert.Equal(new DateTime(2025, 1, 28), result.MaxStart); // 1 year back
        Assert.Equal(_referenceDate, result.End);
    }

    [Fact]
    public void ExtractDurationRange_WithoutLast_StillWorks()
    {
        // Arrange
        var input = "4 to 6 months";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new DateTime(2025, 7, 28), result.MinStart);
        Assert.Equal(new DateTime(2025, 9, 28), result.MaxStart);
        Assert.Equal(_referenceDate, result.End);
    }

    [Fact]
    public void ExtractDurationRange_EmptyString_ReturnsNull()
    {
        // Arrange
        var input = "";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ExtractDurationRange_NullString_ReturnsNull()
    {
        // Arrange
        string? input = null;

        // Act
        var result = _extractor.ExtractDurationRange(input!, _referenceDate);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ExtractDurationRange_InvalidPattern_ReturnsNull()
    {
        // Arrange
        var input = "some random text";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ExtractDurationRange_SingleValue_ReturnsNull()
    {
        // Arrange
        var input = "6 months";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.Null(result); // Should require "X to Y" pattern
    }

    [Fact]
    public void ExtractDurationRange_DifferentReferenceDate_CalculatesCorrectly()
    {
        // Arrange
        var input = "last 4 to 6 months";
        var customRefDate = new DateTime(2025, 6, 15);

        // Act
        var result = _extractor.ExtractDurationRange(input, customRefDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new DateTime(2024, 12, 15), result.MinStart); // 6 months back
        Assert.Equal(new DateTime(2025, 2, 15), result.MaxStart); // 4 months back
        Assert.Equal(customRefDate, result.End);
    }

    [Fact]
    public void ExtractDurationRange_Last30To60Days_ReturnsCorrectWindow()
    {
        // Arrange
        var input = "last 30 to 60 days";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(new DateTime(2025, 11, 29), result.MinStart); // 60 days back
        Assert.Equal(new DateTime(2025, 12, 29), result.MaxStart); // 30 days back
        Assert.Equal(_referenceDate, result.End);
    }

    [Fact]
    public void ExtractDurationRange_SetsInputTextCorrectly()
    {
        // Arrange
        var input = "last 4 to 6 months";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(input, result.InputText);
    }

    [Fact]
    public void ExtractDurationRange_QuartersConvertedToMonths()
    {
        // Arrange
        var input = "last 2 to 4 quarters";

        // Act
        var result = _extractor.ExtractDurationRange(input, _referenceDate);

        // Assert
        Assert.NotNull(result);
        // 4 quarters = 12 months back
        Assert.Equal(new DateTime(2025, 1, 28), result.MinStart);
        // 2 quarters = 6 months back
        Assert.Equal(new DateTime(2025, 7, 28), result.MaxStart);
    }

    [Fact]
    public void ExtractDurationRange_DefaultReferenceDate_UsesCurrentTime()
    {
        // Arrange
        var input = "last 1 to 2 months";

        // Act
        var result = _extractor.ExtractDurationRange(input); // No reference date

        // Assert
        Assert.NotNull(result);
        // Should use DateTime.Now as reference
        Assert.True(result.End <= DateTime.Now.AddSeconds(1)); // Allow small time difference
        Assert.True(result.End >= DateTime.Now.AddMinutes(-1));
    }
}
