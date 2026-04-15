// Batch 3: Wikipedia Downloader and Parser

using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using JoyoKanjiByRadical.Models;

namespace JoyoKanjiByRadical.Scrapers;



public static class WikipediaKanjiScraper
{
    public static async Task<string> DownloadHtml(string url)
    {
        using var client = new HttpClient();

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
            "(KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
        );

        client.DefaultRequestHeaders.Accept.ParseAdd("text/html");
        client.DefaultRequestHeaders.Referrer = new Uri("https://en.wikipedia.org/");

        // Ensure URL is properly encoded
        //var encodedUrl = Uri.EscapeUriString(url);
        var encodedUrl = url;

        
        return await client.GetStringAsync(encodedUrl);
    }

    public static List<KanjiEntry> ParseKanjiTable(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var rows = doc.DocumentNode.SelectNodes("//table[contains(@class,'wikitable')]/tbody/tr");
        var list = new List<KanjiEntry>();

        if (rows == null || rows.Count < 2)
            return list;

        var headerCells = rows[0].SelectNodes("th");
        if (headerCells == null)
            return list;

        int kanjiIndex = headerCells
            .Select((th, i) => new { Text = th.InnerText.Trim().Replace("\n", "").Replace("\r", ""), Index = i })
            .FirstOrDefault(h => h.Text.Contains("New"))?.Index ?? -1;

        if (kanjiIndex == -1)
        {
            // Handle missing header case, e.g., log error or throw exception
            kanjiIndex = 1;
        }

        int radicalIndex = headerCells
            .Select((th, i) => new { th.InnerText, i })
            .First(h => h.InnerText.Contains("Radical"))
            .i;

        foreach (var row in rows.Skip(1))
        {
            var cells = row.SelectNodes("td");
            if (cells == null)
                continue;

            if (cells.Count <= Math.Max(kanjiIndex, radicalIndex))
                continue;

            var kanji = HtmlEntity.DeEntitize(cells[kanjiIndex].InnerText.Trim());
            var radical = HtmlEntity.DeEntitize(cells[radicalIndex].InnerText.Trim());

            if (!string.IsNullOrWhiteSpace(kanji) &&
                !string.IsNullOrWhiteSpace(radical))
            {
                list.Add(new KanjiEntry
                {
                    Kanji = kanji,
                    Radical = radical
                });
            }
        }

        return list;
    }
}