using RecognizersTextExample.Services;

namespace RecognizersTextExample;

/// <summary>
/// Demonstrates AI Search PublicationDate filter generation from natural language queries.
/// To run this demo, update Program.cs to call AiSearchExamples.Run()
/// </summary>
public class AiSearchExamples
{
    public static void Run()
    {
        Console.WriteLine("=== AI Search PublicationDate Filter Examples ===");
        Console.WriteLine();

        var extractor = new DateTimeExtractor();
        var filterBuilder = new AiSearchFilterBuilder("PublicationDate");
        var referenceDate = new DateTime(2026, 1, 28);

        // Natural language queries users might ask
        var userQueries = new Dictionary<string, string>
        {
            // Simple relative periods
            ["Show me documents from this month"] = "this month",
            ["Find articles published last week"] = "last week",
            ["Get documents from this quarter"] = "this quarter",
            ["Show last year's publications"] = "last year",
            
            // Duration ranges (the complex scenarios)
            ["Documents from the last 4 to 6 months"] = "last 4 to 6 months",
            ["Publications in the past 6 to 8 quarters"] = "last 6 to 8 quarters",
            ["Show me content from 2 to 3 weeks ago"] = "last 2 to 3 weeks",
            ["Find documents from the last 30 to 60 days"] = "last 30 to 60 days",
            
            // Specific months/quarters
            ["Documents published in Q4"] = "last quarter",
            ["Show me December publications"] = "last month",
            
            // Combinations (could be extended)
            ["Recent documents (last 3 months)"] = "last 3 months",
            ["Older documents (over 1 year ago)"] = "last year"
        };

        Console.WriteLine("Processing various natural language queries...");
        Console.WriteLine();

        foreach (var query in userQueries)
        {
            Console.WriteLine($"📝 USER QUERY: \"{query.Key}\"");
            Console.WriteLine($"   Extracted phrase: \"{query.Value}\"");
            Console.WriteLine($"   Reference date: {referenceDate:yyyy-MM-dd}");
            Console.WriteLine();

            // Try as date range first
            var dateRanges = extractor.ExtractDateRanges(query.Value, referenceDate);
            if (dateRanges.Any())
            {
                var dateRange = dateRanges.First();
                var filter = filterBuilder.BuildFilter(dateRange);
                
                Console.WriteLine($"   ✅ Extracted: {dateRange.Start:yyyy-MM-dd} to {dateRange.End:yyyy-MM-dd}");
                Console.WriteLine($"   🔍 AI Search Filter:");
                Console.WriteLine($"      {filter}");
                Console.WriteLine();
                Console.WriteLine($"   💡 Filter Explanation:");
                Console.WriteLine($"      - Matches documents where PublicationDate >= {dateRange.Start:yyyy-MM-dd}");
                Console.WriteLine($"      - AND PublicationDate < {dateRange.End:yyyy-MM-dd}");
            }
            // Try as duration range
            else
            {
                var durationRange = extractor.ExtractDurationRange(query.Value, referenceDate);
                if (durationRange != null)
                {
                    var filter = filterBuilder.BuildFilter(durationRange);
                    var alternatives = filterBuilder.BuildFilterAlternatives(durationRange);
                    
                    Console.WriteLine($"   ✅ Extracted Duration Range: {durationRange.MinValue}-{durationRange.MaxValue} {durationRange.Unit}");
                    Console.WriteLine($"   📅 Date Window: {durationRange.MinStart:yyyy-MM-dd} to {durationRange.End:yyyy-MM-dd}");
                    Console.WriteLine();
                    Console.WriteLine($"   🔍 AI Search Filter (RECOMMENDED - Wide Coverage):");
                    Console.WriteLine($"      {filter}");
                    Console.WriteLine();
                    Console.WriteLine($"   🔍 Alternative Filters:");
                    Console.WriteLine($"      Narrow (minimum duration): {alternatives.narrowFilter}");
                    Console.WriteLine($"      Wide (maximum duration):   {alternatives.wideFilter}");
                    Console.WriteLine();
                    Console.WriteLine($"   💡 Filter Explanation:");
                    Console.WriteLine($"      - Uses MinStart ({durationRange.MinStart:yyyy-MM-dd}) for maximum coverage");
                    Console.WriteLine($"      - Captures all documents in the {durationRange.MinValue}-{durationRange.MaxValue} {durationRange.Unit} range");
                }
                else
                {
                    Console.WriteLine($"   ⚠️  Could not extract date information");
                }
            }

            Console.WriteLine();
            Console.WriteLine(new string('─', 100));
            Console.WriteLine();
        }

        // Show complex scenario examples
        Console.WriteLine("=== Complex Scenario: Multiple Interpretations ===");
        Console.WriteLine();

        var complexQuery = "last 4 to 6 months";
        var complexWindow = extractor.ExtractDurationRange(complexQuery, referenceDate);

        if (complexWindow != null)
        {
            Console.WriteLine($"Query: \"{complexQuery}\"");
            Console.WriteLine($"Reference Date: {referenceDate:yyyy-MM-dd}");
            Console.WriteLine();

            Console.WriteLine("📊 Interpretation Options:");
            Console.WriteLine();

            Console.WriteLine("1️⃣  CONSERVATIVE (Narrow Window):");
            Console.WriteLine($"   - User wants: \"documents from exactly 4 months ago or newer\"");
            Console.WriteLine($"   - Date Range: {complexWindow.MaxStart:yyyy-MM-dd} to {complexWindow.End:yyyy-MM-dd}");
            Console.WriteLine($"   - Filter: {filterBuilder.BuildFilterAlternatives(complexWindow).narrowFilter}");
            Console.WriteLine();

            Console.WriteLine("2️⃣  COMPREHENSIVE (Wide Window) - RECOMMENDED:");
            Console.WriteLine($"   - User wants: \"documents from 4-6 months ago\" (any documents in that range)");
            Console.WriteLine($"   - Date Range: {complexWindow.MinStart:yyyy-MM-dd} to {complexWindow.End:yyyy-MM-dd}");
            Console.WriteLine($"   - Filter: {filterBuilder.BuildFilter(complexWindow)}");
            Console.WriteLine();

            Console.WriteLine("💡 Recommendation: Use the COMPREHENSIVE filter unless user explicitly wants recent-only.");
        }

        Console.WriteLine();
        Console.WriteLine("=== Usage in C# Code ===");
        Console.WriteLine();
        Console.WriteLine(@"
// Example 1: Simple date range query
var extractor = new DateTimeExtractor();
var filterBuilder = new AiSearchFilterBuilder(""PublicationDate"");

var ranges = extractor.ExtractDateRanges(""this month"", DateTime.Now);
if (ranges.Any())
{
    var filter = filterBuilder.BuildFilter(ranges.First());
    // Use filter in Azure.Search.Documents SearchOptions
    var searchOptions = new SearchOptions
    {
        Filter = filter  // ""PublicationDate ge 2026-01-01T00:00:00Z and PublicationDate lt 2026-02-01T00:00:00Z""
    };
}

// Example 2: Duration range query
var window = extractor.ExtractDurationRange(""last 4 to 6 months"", DateTime.Now);
if (window != null)
{
    var filter = filterBuilder.BuildFilter(window);
    var searchOptions = new SearchOptions
    {
        Filter = filter  // ""PublicationDate ge 2025-07-28T00:00:00Z and PublicationDate le 2026-01-28T00:00:00Z""
    };
}

// Example 3: Combining with other filters
var dateFilter = filterBuilder.BuildFilter(dateRange);
var typeFilter = ""Type eq 'Article'"";
var combinedFilter = filterBuilder.CombineFiltersAnd(dateFilter, typeFilter);
var searchOptions = new SearchOptions
{
    Filter = combinedFilter
};
");

        Console.WriteLine();
        Console.WriteLine("=== Demo Complete ===");
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
