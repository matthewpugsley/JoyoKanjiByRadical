namespace JoyoKanjiByRadical.Models;

public record RadicalInfo(
    string English,
    int Strokes,
    string Canonical = null
);