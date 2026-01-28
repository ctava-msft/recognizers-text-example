using RecognizersTextExample.Models;
using RecognizersTextExample.Services;
using Xunit;

namespace RecognizersTextExample.Tests;

/// <summary>
/// Tests for AI Search filter generation.
/// </summary>
public class AiSearchFilterBuilderTests
{
    private readonly AiSearchFilterBuilder _filterBuilder;
    private readonly DateTime _referenceDate;

    public AiSearchFilterBuilderTests()
    {
        _filterBuilder = new AiSearchFilterBuilder("PublicationDate");
        _referenceDate = new DateTime(2026, 1, 28);
    }

    [Fact]
    public void BuildFilter_DateRange_GeneratesCorrectFilter()
    {
        // Arrange
        var dateRange = new DateRangeResult
        {
            Start = new DateTime(2026, 1, 1),
            End = new DateTime(2026, 2, 1)
        };

        // Act
        var filter = _filterBuilder.BuildFilter(dateRange);

        // Assert
        Assert.Equal("PublicationDate ge 2026-01-01T00:00:00Z and PublicationDate lt 2026-02-01T00:00:00Z", filter);
    }

    [Fact]
    public void BuildFilter_DurationRangeWindow_GeneratesCorrectFilter()
    {
        // Arrange
        var window = new DurationRangeWindow
        {
            MinStart = new DateTime(2025, 7, 28),
            MaxStart = new DateTime(2025, 9, 28),
            End = new DateTime(2026, 1, 28)
        };

        // Act
        var filter = _filterBuilder.BuildFilter(window);

        // Assert
        Assert.Equal("PublicationDate ge 2025-07-28T00:00:00Z and PublicationDate le 2026-01-28T00:00:00Z", filter);
    }

    [Fact]
    public void BuildFilterOr_MultipleRanges_GeneratesOrFilter()
    {
        // Arrange
        var ranges = new List<DateRangeResult>
        {
            new DateRangeResult
            {
                Start = new DateTime(2025, 10, 1),
                End = new DateTime(2026, 1, 1)
            },
            new DateRangeResult
            {
                Start = new DateTime(2025, 7, 1),
                End = new DateTime(2025, 10, 1)
            }
        };

        // Act
        var filter = _filterBuilder.BuildFilterOr(ranges);

        // Assert
        Assert.Contains(" or ", filter);
        Assert.Contains("2025-10-01", filter);
        Assert.Contains("2025-07-01", filter);
    }

    [Fact]
    public void BuildFilterAlternatives_ReturnsNarrowAndWide()
    {
        // Arrange
        var window = new DurationRangeWindow
        {
            MinStart = new DateTime(2025, 7, 28),
            MaxStart = new DateTime(2025, 9, 28),
            End = new DateTime(2026, 1, 28)
        };

        // Act
        var (narrow, wide) = _filterBuilder.BuildFilterAlternatives(window);

        // Assert
        Assert.Contains("2025-09-28", narrow); // MaxStart
        Assert.Contains("2025-07-28", wide);   // MinStart
        Assert.NotEqual(narrow, wide);
    }

    [Fact]
    public void BuildAfterFilter_GeneratesGreaterThanFilter()
    {
        // Arrange
        var date = new DateTime(2025, 12, 1);

        // Act
        var filter = _filterBuilder.BuildAfterFilter(date);

        // Assert
        Assert.Equal("PublicationDate ge 2025-12-01T00:00:00Z", filter);
    }

    [Fact]
    public void BuildBeforeFilter_GeneratesLessThanFilter()
    {
        // Arrange
        var date = new DateTime(2026, 3, 1);

        // Act
        var filter = _filterBuilder.BuildBeforeFilter(date);

        // Assert
        Assert.Equal("PublicationDate lt 2026-03-01T00:00:00Z", filter);
    }

    [Fact]
    public void CombineFiltersAnd_MultipleFilters_GeneratesAndFilter()
    {
        // Arrange
        var filter1 = "PublicationDate ge 2025-01-01T00:00:00Z";
        var filter2 = "Type eq 'Article'";
        var filter3 = "CitationTitle ne null";

        // Act
        var combined = _filterBuilder.CombineFiltersAnd(filter1, filter2, filter3);

        // Assert
        Assert.Contains(" and ", combined);
        Assert.Contains(filter1, combined);
        Assert.Contains(filter2, combined);
        Assert.Contains(filter3, combined);
    }

    [Fact]
    public void BuildFilter_NullDateRange_ThrowsException()
    {
        // Arrange
        DateRangeResult? nullRange = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _filterBuilder.BuildFilter(nullRange!));
    }

    [Fact]
    public void BuildFilterOr_EmptyList_ThrowsException()
    {
        // Arrange
        var emptyList = new List<DateRangeResult>();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _filterBuilder.BuildFilterOr(emptyList));
    }

    [Fact]
    public void Constructor_CustomFieldName_UsesCustomField()
    {
        // Arrange
        var customBuilder = new AiSearchFilterBuilder("CustomDateField");
        var dateRange = new DateRangeResult
        {
            Start = new DateTime(2026, 1, 1),
            End = new DateTime(2026, 2, 1)
        };

        // Act
        var filter = customBuilder.BuildFilter(dateRange);

        // Assert
        Assert.StartsWith("CustomDateField", filter);
    }

    [Fact]
    public void BuildFilter_DateRangeWithTime_FormatsWithTime()
    {
        // Arrange
        var dateRange = new DateRangeResult
        {
            Start = new DateTime(2026, 1, 15, 14, 30, 0),
            End = new DateTime(2026, 1, 20, 9, 15, 0)
        };

        // Act
        var filter = _filterBuilder.BuildFilter(dateRange);

        // Assert
        Assert.Contains("14:30:00", filter);
        Assert.Contains("09:15:00", filter);
    }

    [Fact]
    public void BuildFilterOr_SingleRange_ReturnsSimpleFilter()
    {
        // Arrange
        var ranges = new List<DateRangeResult>
        {
            new DateRangeResult
            {
                Start = new DateTime(2026, 1, 1),
                End = new DateTime(2026, 2, 1)
            }
        };

        // Act
        var filter = _filterBuilder.BuildFilterOr(ranges);

        // Assert
        Assert.DoesNotContain(" or ", filter);
        Assert.Contains("PublicationDate ge", filter);
    }

    [Fact]
    public void CombineFiltersAnd_SingleFilter_ReturnsSimpleFilter()
    {
        // Arrange
        var filter = "PublicationDate ge 2025-01-01T00:00:00Z";

        // Act
        var combined = _filterBuilder.CombineFiltersAnd(filter);

        // Assert
        Assert.Equal(filter, combined);
    }
}
