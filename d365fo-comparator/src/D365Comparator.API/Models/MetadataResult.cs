namespace D365Comparator.API.Models;

public class FieldInfo
{
    public string Name { get; set; } = "";
    public string Label { get; set; } = "";
    public string Type { get; set; } = "";
    public bool IsMandatory { get; set; }
}

public class MetadataResult
{
    public string TableName { get; set; } = "";
    public string TableLabel { get; set; } = "";
    public string PrimaryKey { get; set; } = "";
    public string ResolvedAs { get; set; } = "raw_table";
    public List<FieldInfo> Fields { get; set; } = new();
}
