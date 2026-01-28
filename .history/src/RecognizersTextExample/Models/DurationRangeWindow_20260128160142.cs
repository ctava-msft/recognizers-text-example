namespace RecognizersTextExample.Models;

/// <summary>
/// Represents a duration range window (e.g., "last 4 to 6 months").
/// </summary>
public class DurationRangeWindow
{
    /// <summary>
    /// Gets or sets the original input text.
    /// </summary>
    public string InputText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the earliest possible start date (maximum duration lookback).
    /// </summary>
    public DateTime MinStart { get; set; }

    /// <summary>
    /// Gets or sets the latest possible start date (minimum duration lookback).
    /// </summary>
    public DateTime MaxStart { get; set; }

    /// <summary>
    /// Gets or sets the end date (typically the reference date).
    /// </summary>
    public DateTime End { get; set; }

    /// <summary>
    /// Gets or sets the minimum duration value.
    /// </summary>
    public int MinValue { get; set; }

    /// <summary>
    /// Gets or sets the maximum duration value.
    /// </summary>
    public int MaxValue { get; set; }

    /// <summary>
    /// Gets or sets the duration unit (e.g., "months", "quarters").
    /// </summary>
    public string Unit { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{InputText} => MinStart: {MinStart:yyyy-MM-dd}, MaxStart: {MaxStart:yyyy-MM-dd}, End: {End:yyyy-MM-dd} ({MinValue}-{MaxValue} {Unit})";
    }
}
