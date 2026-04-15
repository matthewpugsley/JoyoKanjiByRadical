namespace JoyoKanjiByRadical.Models;

/// <summary> /// Represents a kanji entry with radical and phonetic enrichment. /// </summary>
public class KanjiEntry
{
    // <summary>Kanji character.</summary>
    public string Kanji { get; set; } = "";
    public string Radical { get; set; } = "";

    // Radical enrichment
    public string CanonicalRadical { get; set; } = "";
    public string RadicalEnglish { get; set; } = "";
    public int RadicalStrokes { get; set; }

    // Phonetic enrichment
    public string? PhoneticComponent { get; set; }
    public List<string> PhoneticOnReadings { get; set; } = new();
}