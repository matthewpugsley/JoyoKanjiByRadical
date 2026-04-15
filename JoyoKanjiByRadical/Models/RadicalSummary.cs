namespace JoyoKanjiByRadical.Models;

public class RadicalSummary
{
    public string Radical { get; set; } = "";
    public string English { get; set; } = "";
    public int Strokes { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }

    // Up to 10 example kanji
    public List<string> ExampleKanji { get; set; } = new();
}