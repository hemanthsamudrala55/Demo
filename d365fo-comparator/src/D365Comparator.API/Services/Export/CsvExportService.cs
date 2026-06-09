using System.Text;
using D365Comparator.API.Services.Comparison;

namespace D365Comparator.API.Services.Export;

public class CsvExportService : IExportService
{
    public string ContentType => "text/csv";
    public string FileExtension => "csv";

    public byte[] Export(ComparisonResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Key,Field,Env1Value,Env2Value");
        foreach (var rec in result.ChangedRecords)
            foreach (var diff in rec.Differences)
                sb.AppendLine($"{Escape(rec.Key)},{Escape(diff.FieldName)},{Escape(diff.Env1Value)},{Escape(diff.Env2Value)}");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Escape(string? v)
    {
        if (v is null) return "";
        if (v.Contains(',') || v.Contains('"') || v.Contains('\n'))
            return $"\"{v.Replace("\"", "\"\"")}\"";
        return v;
    }
}
