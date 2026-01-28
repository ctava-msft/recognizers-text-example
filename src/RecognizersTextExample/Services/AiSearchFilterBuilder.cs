using RecognizersTextExample.Models;
using System.Text;

namespace RecognizersTextExample.Services;

/// <summary>
/// Generates OData filter expressions for Azure AI Search based on extracted date ranges.
/// </summary>
public class AiSearchFilterBuilder
{
    private readonly string _fieldName;

    /// <summary>
    /// Creates a new AI Search filter builder.
    /// </summary>
    /// <param name="fieldName">The name of the DateTimeOffset field to filter on (e.g., "PublicationDate")</param>
    public AiSearchFilterBuilder(string fieldName = "PublicationDate")
    {
        _fieldName = fieldName;
    }

    /// <summary>
    /// Builds an OData filter for a date range.
    /// </summary>
    /// <param name="dateRange">The extracted date range</param>
    /// <returns>OData filter string</returns>
    public string BuildFilter(DateRangeResult dateRange)
    {
        if (dateRange == null)
            throw new ArgumentNullException(nameof(dateRange));

        // Use inclusive start, exclusive end (standard date range semantics)
        return $"{_fieldName} ge {FormatDate(dateRange.Start)} and {_fieldName} lt {FormatDate(dateRange.End)}";
    }

    /// <summary>
    /// Builds an OData filter for a duration range window.
    /// Uses the MinStart (earliest possible start) for maximum coverage.
    /// </summary>
    /// <param name="window">The duration range window</param>
    /// <returns>OData filter string</returns>
    public string BuildFilter(DurationRangeWindow window)
    {
        if (window == null)
            throw new ArgumentNullException(nameof(window));

        // For "last 4 to 6 months", use MinStart (6 months back) to capture full range
        return $"{_fieldName} ge {FormatDate(window.MinStart)} and {_fieldName} le {FormatDate(window.End)}";
    }

    /// <summary>
    /// Builds an OData filter for multiple date ranges (OR condition).
    /// </summary>
    /// <param name="dateRanges">List of date ranges</param>
    /// <returns>OData filter string with OR operators</returns>
    public string BuildFilterOr(List<DateRangeResult> dateRanges)
    {
        if (dateRanges == null || dateRanges.Count == 0)
            throw new ArgumentException("At least one date range is required", nameof(dateRanges));

        if (dateRanges.Count == 1)
            return BuildFilter(dateRanges[0]);

        var filters = dateRanges.Select(dr => $"({BuildFilter(dr)})");
        return string.Join(" or ", filters);
    }

    /// <summary>
    /// Builds an OData filter with alternative interpretations for duration range.
    /// Returns both the narrow window (MaxStart) and wide window (MinStart) as options.
    /// </summary>
    /// <param name="window">The duration range window</param>
    /// <returns>Tuple of (narrowFilter, wideFilter)</returns>
    public (string narrowFilter, string wideFilter) BuildFilterAlternatives(DurationRangeWindow window)
    {
        if (window == null)
            throw new ArgumentNullException(nameof(window));

        // Narrow: "at least 4 months ago" (MaxStart to End)
        var narrowFilter = $"{_fieldName} ge {FormatDate(window.MaxStart)} and {_fieldName} le {FormatDate(window.End)}";

        // Wide: "up to 6 months ago" (MinStart to End)
        var wideFilter = $"{_fieldName} ge {FormatDate(window.MinStart)} and {_fieldName} le {FormatDate(window.End)}";

        return (narrowFilter, wideFilter);
    }

    /// <summary>
    /// Formats a DateTime for OData filter (ISO 8601 format).
    /// </summary>
    private string FormatDate(DateTime date)
    {
        return date.ToString("yyyy-MM-ddTHH:mm:ssZ");
    }

    /// <summary>
    /// Builds a filter for "after" date (greater than or equal).
    /// </summary>
    public string BuildAfterFilter(DateTime date)
    {
        return $"{_fieldName} ge {FormatDate(date)}";
    }

    /// <summary>
    /// Builds a filter for "before" date (less than).
    /// </summary>
    public string BuildBeforeFilter(DateTime date)
    {
        return $"{_fieldName} lt {FormatDate(date)}";
    }

    /// <summary>
    /// Combines multiple filters with AND operator.
    /// </summary>
    public string CombineFiltersAnd(params string[] filters)
    {
        if (filters == null || filters.Length == 0)
            throw new ArgumentException("At least one filter is required", nameof(filters));

        var validFilters = filters.Where(f => !string.IsNullOrWhiteSpace(f)).ToList();
        if (validFilters.Count == 1)
            return validFilters[0];

        return string.Join(" and ", validFilters.Select(f => $"({f})"));
    }
}
