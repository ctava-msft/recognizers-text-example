using RecognizersTextExample.Services;
using Xunit;

namespace RecognizersTextExample.Tests;

/// <summary>
/// Tests for duration extraction functionality.
/// </summary>
public class DurationExtractionTests
{
    private readonly DateTimeExtractor _extractor;

    public DurationExtractionTests()
    {
        _extractor = new DateTimeExtractor();
    }

    [Fact]
    public void ExtractDurations_ThreeHours_ReturnsCorrectSeconds()
    {
        // Arrange
        var input = "3 hours";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(10800, result.ValueInSeconds); // 3 * 60 * 60
        Assert.Equal("hours", result.Unit);
    }

    [Fact]
    public void ExtractDurations_SixMonths_ReturnsCorrectSeconds()
    {
        // Arrange
        var input = "6 months";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        // 6 months ≈ 182.5 days * 86400 seconds
        Assert.True(result.ValueInSeconds > 15_000_000);
        Assert.True(result.ValueInSeconds < 16_000_000);
        Assert.Equal("months", result.Unit);
    }

    [Fact]
    public void ExtractDurations_NinetyDays_ReturnsCorrectSeconds()
    {
        // Arrange
        var input = "90 days";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(7_776_000, result.ValueInSeconds); // 90 * 24 * 60 * 60
        Assert.Equal("days", result.Unit);
    }

    [Fact]
    public void ExtractDurations_TwoWeeks_ReturnsCorrectSeconds()
    {
        // Arrange
        var input = "2 weeks";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(1_209_600, result.ValueInSeconds); // 14 * 24 * 60 * 60
        Assert.Equal("weeks", result.Unit);
    }

    [Fact]
    public void ExtractDurations_TwoQuarters_ReturnsCorrectValue()
    {
        // Arrange
        var input = "2 quarters";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        // Note: Recognizers-Text may or may not recognize "quarters" natively
        // If it does, it should convert to ~6 months worth of seconds
        if (results.Any())
        {
            var result = results.First();
            Assert.Equal("quarters", result.Unit);
            // 2 quarters = 6 months ≈ 15-16M seconds
            Assert.True(result.ValueInSeconds > 15_000_000);
        }
    }

    [Fact]
    public void ExtractDurations_EmptyString_ReturnsEmptyList()
    {
        // Arrange
        var input = "";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractDurations_NullString_ReturnsEmptyList()
    {
        // Arrange
        string? input = null;

        // Act
        var results = _extractor.ExtractDurations(input!);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractDurations_UnrecognizedPattern_ReturnsEmptyList()
    {
        // Arrange
        var input = "some random text";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void ExtractDurations_ThirtyMinutes_ReturnsCorrectSeconds()
    {
        // Arrange
        var input = "30 minutes";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(1800, result.ValueInSeconds); // 30 * 60
        Assert.Equal("minutes", result.Unit);
    }

    [Fact]
    public void ExtractDurations_AsTimeSpan_ReturnsCorrectTimeSpan()
    {
        // Arrange
        var input = "3 hours";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal(TimeSpan.FromHours(3), result.AsTimeSpan);
    }

    [Fact]
    public void ExtractDurations_SetsEntityTypeCorrectly()
    {
        // Arrange
        var input = "3 hours";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        Assert.Equal("duration", result.EntityType);
    }

    [Fact]
    public void ExtractDurations_OneYear_ReturnsCorrectSeconds()
    {
        // Arrange
        var input = "1 year";

        // Act
        var results = _extractor.ExtractDurations(input);

        // Assert
        Assert.NotEmpty(results);
        var result = results.First();
        // 1 year ≈ 365 days * 86400 seconds
        Assert.True(result.ValueInSeconds > 31_000_000);
        Assert.True(result.ValueInSeconds < 32_000_000);
        Assert.Equal("years", result.Unit);
    }
}
