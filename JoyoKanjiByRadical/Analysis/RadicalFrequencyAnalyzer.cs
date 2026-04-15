using System.Collections.Generic;
using System.Linq;
using JoyoKanjiByRadical.Models;

namespace JoyoKanjiByRadical.Analysis;

public static class RadicalFrequencyAnalyzer
{
    public static List<RadicalSummary> Analyze(List<KanjiEntry> entries)
    {
        return entries
            .GroupBy(e => e.CanonicalRadical)
            .Select(g =>
            {
                var first = g.First();

                return new RadicalSummary
                {
                    Radical = first.CanonicalRadical,
                    English = first.RadicalEnglish,
                    Strokes = first.RadicalStrokes,
                    Count = g.Count(),
                    Percentage = (double)g.Count() / JoyoConstants.TotalJoyo * 100.0,
                    ExampleKanji = g.Take(10).Select(e => e.Kanji).ToList()
                };
            })
            .OrderByDescending(s => s.Count)
            .ThenBy(s => s.Strokes)
            .ThenBy(s => s.Radical)
            .ToList();
    }
}