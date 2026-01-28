namespace RecognizersTextExample.Models;

/// <summary>
/// Represents a date range extraction result.
/// </summary>
public class DateRangeResult
{
    /// <summary>
    /// Gets or sets the original input text.
    /// </summary>
    public string InputText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the start date of the range.
    /// </summary>
    public DateTime Start { get; set; }

    /// <summary>
    /// Gets or sets the end date of the range.
    /// </summary>
    public DateTime End { get; set; }

    /// <summary>
    /// Gets or sets the entity type (e.g., "daterange", "datetimerange").
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the TIMEX expression.
    /// </summary>
    public string Timex { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the confidence score (0.0 to 1.0).
    /// </summary>
    public double ConfidenceScore { get; set; }

    public override string ToString()
    {
        return $"[{EntityType}] {InputText} => {Start:yyyy-MM-dd} to {End:yyyy-MM-dd} (Timex: {Timex}, Confidence: {ConfidenceScore:F2})";
    }
}
