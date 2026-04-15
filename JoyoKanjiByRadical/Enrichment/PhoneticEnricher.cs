using JoyoKanjiByRadical.Metadata;
using JoyoKanjiByRadical.Models;

namespace JoyoKanjiByRadical.Enrichment;

public static class PhoneticEnricher
{
    public static void Enrich(List<KanjiEntry> entries)
    {
        // Build reverse index: kanji → phonetic info
        var index = new Dictionary<string, PhoneticInfo>();

        foreach (var kvp in PhoneticMetadata.Metadata)
        {
            var info = kvp.Value;
            foreach (var member in info.Members)
            {
                index[member] = info;
            }
        }

        ArgumentNullException.ThrowIfNull(entries);

        foreach (var entry in entries)
        {
            if (index.TryGetValue(entry.Kanji, out var info))
            {
                entry.PhoneticComponent = info.Canonical ?? info.Component;
                entry.PhoneticOnReadings = new List<string>(info.OnReadings);
            }
        }
    }
}