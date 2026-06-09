using System.Text.Json.Nodes;

namespace D365Comparator.API.Models;

public class TableDataResult
{
    public string TableName { get; set; } = "";
    public List<JsonObject> Records { get; set; } = new();
    public int TotalFetched { get; set; }
    public bool HasMore { get; set; }
    public string? NextSkipToken { get; set; }
}
