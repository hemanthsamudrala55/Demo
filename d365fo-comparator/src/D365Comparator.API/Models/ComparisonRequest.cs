namespace D365Comparator.API.Models;

public class ComparisonObject
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "raw_table";
    public string KeyField { get; set; } = "";
    public string[] FieldsToCompare { get; set; } = Array.Empty<string>();
    public string CompanyId { get; set; } = "";
    public string? FilterExpression { get; set; }
}

public class ComparisonOptions
{
    public int PageSize { get; set; } = 500;
    public int MaxRecordsPerObject { get; set; } = 50000;
    public bool StopOnError { get; set; } = false;
    public bool IgnoreNullVsEmpty { get; set; } = true;
    public bool IgnoreCase { get; set; } = true;
}

public class ComparisonRequest
{
    public string SessionId { get; set; } = "";
    public List<ComparisonObject> Objects { get; set; } = new();
    public ComparisonOptions Options { get; set; } = new();
}
