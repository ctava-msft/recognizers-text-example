using RecognizersTextExample.Models;

namespace RecognizersTextExample.Services;

/// <summary>
/// Interface for extracting date-time entities from natural language text.
/// </summary>
public interface IDateTimeExtractor
{
    /// <summary>
    /// Extracts date ranges from text.
    /// </summary>
    List<DateRangeResult> ExtractDateRanges(string text, DateTime? referenceDate = null);

    /// <summary>
    /// Extracts durations from text.
    /// </summary>
    List<DurationResult> ExtractDurations(string text);

    /// <summary>
    /// Extracts a duration range and converts it to a date window.
    /// </summary>
    DurationRangeWindow? ExtractDurationRange(string text, DateTime? referenceDate = null);
}
