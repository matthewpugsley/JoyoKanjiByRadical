using JoyoKanjiByRadical.Metadata;
using JoyoKanjiByRadical.Models;

namespace JoyoKanjiByRadical.Enrichment;

public static class RadicalEnricher
{
    public static void Enrich(List<KanjiEntry> entries)
    {
        foreach (var entry in entries)
        {
            if (RadicalMetadata.Metadata.TryGetValue(entry.Radical, out var info))
            {
                entry.RadicalEnglish = info.English;
                entry.RadicalStrokes = info.Strokes;
                entry.CanonicalRadical = info.Canonical ?? entry.Radical;
            }
            else
            {
                // Fallbacks for unknown radicals
                entry.RadicalEnglish = "unknown";
                entry.RadicalStrokes = 0;
                entry.CanonicalRadical = entry.Radical;
            }
        }
    }
}