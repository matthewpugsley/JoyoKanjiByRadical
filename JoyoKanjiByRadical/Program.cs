using System;
using System.Threading.Tasks;
using JoyoKanjiByRadical.Analysis;
using JoyoKanjiByRadical.Enrichment;
using JoyoKanjiByRadical.Export;
using JoyoKanjiByRadical.Models;
using JoyoKanjiByRadical.Scrapers;

public class Program
{
    public static async Task Main()
    {
        Console.WriteLine("Downloading jōyō kanji table from Wikipedia...");
        string html = await WikipediaKanjiScraper.DownloadHtml(JoyoConstants.WikipediaUrl);

        Console.WriteLine("Parsing kanji and radicals...");
        var entries = WikipediaKanjiScraper.ParseKanjiTable(html);
        Console.WriteLine($"Parsed {entries.Count} kanji entries.");

        Console.WriteLine("Enriching radicals with metadata...");
        RadicalEnricher.Enrich(entries);

        Console.WriteLine("Enriching phonetic components...");
        PhoneticEnricher.Enrich(entries);

        Console.WriteLine("Analyzing radical frequencies...");
        var radicalSumamaries = RadicalFrequencyAnalyzer.Analyze(entries);
        var phoneticSummaries = PhoneticComponentAnalyzer.Analyze(entries);

        Console.WriteLine("Exporting Excel file...");
        RadicalExcelExporter.ExportToExcel("Joyo_Kanji_Radicals.xlsx", radicalSumamaries, phoneticSummaries);

        Console.WriteLine("Done. File saved as Joyo_Kanji_Radicals.xlsx");
    }
}