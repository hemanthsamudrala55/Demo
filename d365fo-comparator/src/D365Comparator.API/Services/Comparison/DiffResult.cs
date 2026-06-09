using System.Text.Json.Nodes;

namespace D365Comparator.API.Services.Comparison;

public record FieldDiff(string FieldName, string? Env1Value, string? Env2Value);

public record MissingRecord(string Key, JsonObject Record);

public record ChangedRecord(string Key, List<FieldDiff> Differences);

public class ComparisonResult
{
    public string ObjectName { get; set; } = "";
    public int TotalEnv1 { get; set; }
    public int TotalEnv2 { get; set; }
    public int MatchedCount { get; set; }
    public DateTimeOffset ComparedAt { get; set; }
    public List<ChangedRecord> ChangedRecords { get; set; } = new();
    public List<MissingRecord> MissingInEnv1 { get; set; } = new();
    public List<MissingRecord> MissingInEnv2 { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public bool HasDifferences =>
        ChangedRecords.Count > 0 || MissingInEnv1.Count > 0 || MissingInEnv2.Count > 0;
}
