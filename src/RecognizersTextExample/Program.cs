using RecognizersTextExample.Services;
using Newtonsoft.Json;

namespace RecognizersTextExample;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Recognizers-Text DateTime Extraction Demo ===");
        Console.WriteLine();
        Console.WriteLine("Select demo mode:");
        Console.WriteLine("1. Basic DateTime extraction examples");
        Console.WriteLine("2. AI Search PublicationDate filter examples (RECOMMENDED)");
        Console.WriteLine();
        Console.Write("Enter choice (1 or 2, or press Enter for AI Search demo): ");
        
        var choice = Console.ReadLine();
        Console.WriteLine();

        if (choice == "1")
        {
            RunBasicDemo();
        }
        else
        {
            // Default to AI Search examples
            AiSearchExamples.Run();
        }
    }

    static void RunBasicDemo()
    {

        var extractor = new DateTimeExtractor();
        var referenceDate = new DateTime(2026, 1, 28);

        // Test scenarios
        var testScenarios = new[]
        {
            "this month",
            "next week",
            "last quarter",
            "this year",
            "3 hours",
            "6 months",
            "2 quarters",
            "90 days",
            "last 4 to 6 months",
            "last 6 to 8 quarters",
            "last 2 to 3 weeks"
        };

        foreach (var scenario in testScenarios)
        {
            Console.WriteLine($"--- Input: \"{scenario}\" ---");
            Console.WriteLine($"Reference Date: {referenceDate:yyyy-MM-dd}");
            Console.WriteLine();

            // Try extracting as date range
            var dateRanges = extractor.ExtractDateRanges(scenario, referenceDate);
            if (dateRanges.Any())
            {
                Console.WriteLine("Extracted Date Ranges:");
                foreach (var range in dateRanges)
                {
                    Console.WriteLine($"  - {range}");
                }
                Console.WriteLine();
            }

            // Try extracting as duration
            var durations = extractor.ExtractDurations(scenario);
            if (durations.Any())
            {
                Console.WriteLine("Extracted Durations:");
                foreach (var duration in durations)
                {
                    Console.WriteLine($"  - {duration}");
                    
                    // Show human-readable duration
                    var ts = duration.AsTimeSpan;
                    if (ts.TotalDays >= 1)
                    {
                        Console.WriteLine($"    ({ts.TotalDays:F1} days)");
                    }
                    else if (ts.TotalHours >= 1)
                    {
                        Console.WriteLine($"    ({ts.TotalHours:F1} hours)");
                    }
                }
                Console.WriteLine();
            }

            // Try extracting as duration range
            var durationRange = extractor.ExtractDurationRange(scenario, referenceDate);
            if (durationRange != null)
            {
                Console.WriteLine("Extracted Duration Range:");
                Console.WriteLine($"  - {durationRange}");
                Console.WriteLine($"  - Date Window for Query: [{durationRange.MinStart:yyyy-MM-dd} TO {durationRange.End:yyyy-MM-dd}]");
                Console.WriteLine();
            }

            Console.WriteLine(new string('-', 80));
            Console.WriteLine();
        }

        // Detailed example with raw resolution
        Console.WriteLine("=== Detailed Example: Raw Resolution Payload ===");
        Console.WriteLine();
        
        var detailedExample = "last 4 to 6 months";
        Console.WriteLine($"Input: \"{detailedExample}\"");
        Console.WriteLine($"Reference Date: {referenceDate:yyyy-MM-dd}");
        Console.WriteLine();

        var detailedResult = extractor.ExtractDurationRange(detailedExample, referenceDate);
        if (detailedResult != null)
        {
            Console.WriteLine("Processed Result:");
            Console.WriteLine(JsonConvert.SerializeObject(detailedResult, Formatting.Indented));
            Console.WriteLine();

            Console.WriteLine("Usage Example for AI Search Filter:");
            Console.WriteLine($"  publishedDate ge {detailedResult.MinStart:yyyy-MM-dd} and publishedDate le {detailedResult.End:yyyy-MM-dd}");
            Console.WriteLine();
        }

        Console.WriteLine("=== Demo Complete ===");
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
