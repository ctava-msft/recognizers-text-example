namespace RecognizersTextExample.Models;

/// <summary>
/// Represents a duration extraction result.
/// </summary>
public class DurationResult
{
    /// <summary>
    /// Gets or sets the original input text.
    /// </summary>
    public string InputText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the duration value in seconds.
    /// </summary>
    public double ValueInSeconds { get; set; }

    /// <summary>
    /// Gets or sets the original unit (e.g., "hours", "months", "quarters").
    /// </summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the entity type (e.g., "duration").
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// Gets the duration as a TimeSpan (for durations that fit).
    /// </summary>
    public TimeSpan AsTimeSpan => TimeSpan.FromSeconds(ValueInSeconds);

    public override string ToString()
    {
        return $"[{EntityType}] {InputText} => {ValueInSeconds}s ({Unit})";
    }
}
