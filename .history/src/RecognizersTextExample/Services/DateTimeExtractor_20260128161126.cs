using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.DateTime;
using RecognizersTextExample.Models;
using System.Text.RegularExpressions;

namespace RecognizersTextExample.Services;

/// <summary>
/// Extracts date ranges and durations from natural language text using Microsoft Recognizers-Text.
/// </summary>
public class DateTimeExtractor : IDateTimeExtractor
{
    private const string CultureEnglish = Culture.English;

    /// <summary>
    /// Extracts date ranges from natural language text.
    /// </summary>
    /// <param name="text">The input text containing date range expressions.</param>
    /// <param name="referenceDate">Optional reference date for relative date calculations. Defaults to DateTime.Now.</param>
    /// <returns>List of extracted date ranges.</returns>
    public List<DateRangeResult> ExtractDateRanges(string text, DateTime? referenceDate = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<DateRangeResult>();
        }

        var refDate = referenceDate ?? DateTime.Now;
        var results = new List<DateRangeResult>();

        try
        {
            var recognizerResults = DateTimeRecognizer.RecognizeDateTime(text, CultureEnglish, options: DateTimeOptions.None, refDate);

            foreach (var result in recognizerResults)
            {
                if (result.Resolution == null || !result.Resolution.ContainsKey("values"))
                {
                    continue;
                }

                var values = result.Resolution["values"] as List<Dictionary<string, string>>;
                if (values == null || values.Count == 0)
                {
                    continue;
                }

                // Process each interpretation
                foreach (var value in values)
                {
                    if (!value.ContainsKey("type"))
                    {
                        continue;
                    }

                    var type = value["type"];
                    
                    // Handle date ranges
                    if (type == "daterange" || type == "datetimerange")
                    {
                        if (value.ContainsKey("start") && value.ContainsKey("end"))
                        {
                            if (DateTime.TryParse(value["start"], out var start) && 
                                DateTime.TryParse(value["end"], out var end))
                            {
                                results.Add(new DateRangeResult
                                {
                                    InputText = text,
                                    Start = start,
                                    End = end,
                                    EntityType = type,
                                    Timex = value.ContainsKey("timex") ? value["timex"] : string.Empty,
                                    ConfidenceScore = 0.9 // Recognizers-Text doesn't provide confidence, using fixed value
                                });
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error extracting date ranges: {ex.Message}");
        }

        return results;
    }

    /// <summary>
    /// Extracts durations from natural language text.
    /// </summary>
    /// <param name="text">The input text containing duration expressions.</param>
    /// <returns>List of extracted durations.</returns>
    public List<DurationResult> ExtractDurations(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<DurationResult>();
        }

        var results = new List<DurationResult>();

        try
        {
            var recognizerResults = DateTimeRecognizer.RecognizeDateTime(text, CultureEnglish, DateTimeOptions.None);

            foreach (var result in recognizerResults)
            {
                if (result.Resolution == null || !result.Resolution.ContainsKey("values"))
                {
                    continue;
                }

                var values = result.Resolution["values"] as List<Dictionary<string, string>>;
                if (values == null || values.Count == 0)
                {
                    continue;
                }

                foreach (var value in values)
                {
                    if (!value.ContainsKey("type"))
                    {
                        continue;
                    }

                    var type = value["type"];

                    if (type == "duration")
                    {
                        if (value.ContainsKey("value"))
                        {
                            if (double.TryParse(value["value"], out var seconds))
                            {
                                results.Add(new DurationResult
                                {
                                    InputText = text,
                                    ValueInSeconds = seconds,
                                    Unit = ExtractUnitFromText(text),
                                    EntityType = type
                                });
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error extracting durations: {ex.Message}");
        }

        return results;
    }

    /// <summary>
    /// Extracts a duration range and converts it to a date range window.
    /// Handles phrases like "last 4 to 6 months" or "6 to 8 quarters".
    /// </summary>
    /// <param name="text">The input text containing a duration range expression.</param>
    /// <param name="referenceDate">Optional reference date. Defaults to DateTime.Now.</param>
    /// <returns>A duration range window with min/max start dates, or null if not parseable.</returns>
    public DurationRangeWindow? ExtractDurationRange(string text, DateTime? referenceDate = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var refDate = referenceDate ?? DateTime.Now;

        try
        {
            // Pattern: "last X to Y <unit>" or "X to Y <unit>"
            var pattern = @"(?:last\s+)?(\d+)\s+to\s+(\d+)\s+(month|months|quarter|quarters|week|weeks|day|days|year|years)";
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);

            if (!match.Success)
            {
                return null;
            }

            var minValue = int.Parse(match.Groups[1].Value);
            var maxValue = int.Parse(match.Groups[2].Value);
            var unit = match.Groups[3].Value.ToLower();

            // Normalize unit to singular
            var normalizedUnit = unit.TrimEnd('s');

            // Convert quarters to months if needed
            if (normalizedUnit == "quarter")
            {
                minValue *= 3;
                maxValue *= 3;
                normalizedUnit = "month";
            }

            // Calculate date range
            DateTime minStart, maxStart;

            switch (normalizedUnit)
            {
                case "month":
                    minStart = refDate.AddMonths(-maxValue); // Max lookback = earliest start
                    maxStart = refDate.AddMonths(-minValue); // Min lookback = latest start
                    break;

                case "week":
                    minStart = refDate.AddDays(-maxValue * 7);
                    maxStart = refDate.AddDays(-minValue * 7);
                    break;

                case "day":
                    minStart = refDate.AddDays(-maxValue);
                    maxStart = refDate.AddDays(-minValue);
                    break;

                case "year":
                    minStart = refDate.AddYears(-maxValue);
                    maxStart = refDate.AddYears(-minValue);
                    break;

                default:
                    return null;
            }

            return new DurationRangeWindow
            {
                InputText = text,
                MinStart = minStart,
                MaxStart = maxStart,
                End = refDate,
                MinValue = minValue,
                MaxValue = maxValue,
                Unit = unit
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error extracting duration range: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Extracts the duration unit from the input text using simple pattern matching.
    /// </summary>
    private string ExtractUnitFromText(string text)
    {
        var lowerText = text.ToLower();

        if (lowerText.Contains("hour")) return "hours";
        if (lowerText.Contains("minute")) return "minutes";
        if (lowerText.Contains("second")) return "seconds";
        if (lowerText.Contains("day")) return "days";
        if (lowerText.Contains("week")) return "weeks";
        if (lowerText.Contains("month")) return "months";
        if (lowerText.Contains("quarter")) return "quarters";
        if (lowerText.Contains("year")) return "years";

        return "unknown";
    }
}
