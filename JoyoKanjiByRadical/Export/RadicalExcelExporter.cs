namespace JoyoKanjiByRadical.Export;

using System;
using System.Collections.Generic;
using ClosedXML.Excel;
using JoyoKanjiByRadical.Analysis;
using JoyoKanjiByRadical.Models;

public static class RadicalExcelExporter
{
    public static void ExportToExcel(
        string filePath,
        IEnumerable<RadicalSummary> radicalSummaries,
        IEnumerable<PhoneticSummary> phoneticSummaries
    )
    {
        using var workbook = new XLWorkbook();

        // -----------------------------
        // Sheet 1: Radical Frequencies
        // -----------------------------
        var ws1 = workbook.Worksheets.Add("Radicals");

        ws1.Cell(1, 1).Value = "Radical";
        ws1.Cell(1, 2).Value = "English Name";
        ws1.Cell(1, 3).Value = "Stroke Count";
        ws1.Cell(1, 4).Value = "Number of Joyo Kanji";
        ws1.Cell(1, 5).Value = "Percentage of 2,136 (%)";
        ws1.Cell(1, 6).Value = "Example Kanji";

        ws1.Range("A1:F1").Style.Font.Bold = true;

        int row = 2;

        foreach (var s in radicalSummaries)
        {
            ws1.Cell(row, 1).Value = s.Radical;
            ws1.Cell(row, 2).Value = s.English;
            ws1.Cell(row, 3).Value = s.Strokes;
            ws1.Cell(row, 4).Value = s.Count;

            ws1.Cell(row, 5).Value = s.Percentage / 100.0;
            ws1.Cell(row, 5).Style.NumberFormat.Format = "0.00%";

            ws1.Cell(row, 6).Value = string.Join(" ", s.ExampleKanji);

            row++;
        }

        ws1.Columns().AdjustToContents();

        // -----------------------------
        // Sheet 2: Phonetic Components
        // -----------------------------
        var ws2 = workbook.Worksheets.Add("Phonetics");

        ws2.Cell(1, 1).Value = "Phonetic Component";
        ws2.Cell(1, 2).Value = "On Readings";
        ws2.Cell(1, 3).Value = "Number of Kanji";
        ws2.Cell(1, 4).Value = "Members";

        ws2.Range("A1:D1").Style.Font.Bold = true;

        row = 2;

        foreach (var p in phoneticSummaries)
        {
            ws2.Cell(row, 1).Value = p.Component;
            ws2.Cell(row, 2).Value = string.Join(", ", p.OnReadings);
            ws2.Cell(row, 3).Value = p.Count;
            ws2.Cell(row, 4).Value = string.Join(" ", p.Members);

            row++;
        }

        ws2.Columns().AdjustToContents();

        workbook.SaveAs(filePath);
    }
}