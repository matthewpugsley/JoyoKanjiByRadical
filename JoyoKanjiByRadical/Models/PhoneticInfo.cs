namespace JoyoKanjiByRadical.Models;

public record PhoneticInfo(
    string Component,
    List<string> OnReadings,
    List<string> Members,
    string? Canonical = null
);