using System.Collections.Generic;
using System.Linq;
using JoyoKanjiByRadical.Models;

namespace JoyoKanjiByRadical.Analysis;

public class PhoneticSummary
{
    public string Component { get; set; } = "";
    public List<string> OnReadings { get; set; } = new();
    public int Count { get; set; }
    public List<string> Members { get; set; } = new();
}

public static class PhoneticComponentAnalyzer
{
    public static List<PhoneticSummary> Analyze(List<KanjiEntry> entries)
    {
        return entries
            .Where(e => e.PhoneticComponent is not null)
            .GroupBy(e => e.PhoneticComponent!)
            .Select(g =>
            {
                var first = g.First();

                return new PhoneticSummary
                {
                    Component = first.PhoneticComponent!,
                    OnReadings = first.PhoneticOnReadings.ToList(),
                    Count = g.Count(),
                    Members = g.Select(e => e.Kanji).Distinct().ToList()
                };
            })
            .OrderByDescending(s => s.Count)
            .ThenBy(s => s.Component)
            .ToList();
    }
}