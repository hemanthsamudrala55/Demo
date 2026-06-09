using ClosedXML.Excel;
using D365Comparator.API.Services.Comparison;

namespace D365Comparator.API.Services.Export;

public class ExcelExportService : IExportService
{
    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public string FileExtension => "xlsx";

    public byte[] Export(ComparisonResult result)
    {
        using var wb = new XLWorkbook();

        var summary = wb.AddWorksheet("Summary");
        summary.Cell(1, 1).Value = "Object Name";       summary.Cell(1, 2).Value = result.ObjectName;
        summary.Cell(2, 1).Value = "Compared At";       summary.Cell(2, 2).Value = result.ComparedAt.ToString("u");
        summary.Cell(3, 1).Value = "Env1 Records";      summary.Cell(3, 2).Value = result.TotalEnv1;
        summary.Cell(4, 1).Value = "Env2 Records";      summary.Cell(4, 2).Value = result.TotalEnv2;
        summary.Cell(5, 1).Value = "Changed";           summary.Cell(5, 2).Value = result.ChangedRecords.Count;
        summary.Cell(6, 1).Value = "Missing in Env1";   summary.Cell(6, 2).Value = result.MissingInEnv1.Count;
        summary.Cell(7, 1).Value = "Missing in Env2";   summary.Cell(7, 2).Value = result.MissingInEnv2.Count;
        summary.Cell(8, 1).Value = "Matched (identical)"; summary.Cell(8, 2).Value = result.MatchedCount;
        summary.Columns().AdjustToContents();

        var changed = wb.AddWorksheet("Changed Records");
        changed.Cell(1, 1).Value = "Key";
        changed.Cell(1, 2).Value = "Field";
        changed.Cell(1, 3).Value = "Env1 Value";
        changed.Cell(1, 4).Value = "Env2 Value";
        var row = 2;
        foreach (var rec in result.ChangedRecords)
        {
            foreach (var diff in rec.Differences)
            {
                changed.Cell(row, 1).Value = rec.Key;
                changed.Cell(row, 2).Value = diff.FieldName;
                changed.Cell(row, 3).Value = diff.Env1Value ?? "(null)";
                changed.Cell(row, 4).Value = diff.Env2Value ?? "(null)";
                changed.Cell(row, 3).Style.Fill.BackgroundColor = XLColor.LightYellow;
                changed.Cell(row, 4).Style.Fill.BackgroundColor = XLColor.LightYellow;
                row++;
            }
        }
        if (row > 2) { changed.RangeUsed()!.SetAutoFilter(); changed.Columns().AdjustToContents(); }

        AddMissingSheet(wb, "Missing in Env1", result.MissingInEnv1, XLColor.LightPink);
        AddMissingSheet(wb, "Missing in Env2", result.MissingInEnv2, XLColor.LightBlue);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static void AddMissingSheet(XLWorkbook wb, string sheetName,
        List<MissingRecord> records, XLColor color)
    {
        var ws = wb.AddWorksheet(sheetName);
        if (records.Count == 0) return;
        var headers = records[0].Record.Select(p => p.Key).ToList();
        for (int i = 0; i < headers.Count; i++) ws.Cell(1, i + 1).Value = headers[i];
        for (int r = 0; r < records.Count; r++)
            for (int c = 0; c < headers.Count; c++)
            {
                ws.Cell(r + 2, c + 1).Value = records[r].Record[headers[c]]?.ToString();
                ws.Cell(r + 2, c + 1).Style.Fill.BackgroundColor = color;
            }
    }
}
