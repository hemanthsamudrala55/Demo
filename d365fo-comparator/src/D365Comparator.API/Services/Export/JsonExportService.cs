using System.Text;
using System.Text.Json;
using D365Comparator.API.Services.Comparison;

namespace D365Comparator.API.Services.Export;

public class JsonExportService : IExportService
{
    public string ContentType => "application/json";
    public string FileExtension => "json";

    public byte[] Export(ComparisonResult result)
    {
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        return Encoding.UTF8.GetBytes(json);
    }
}
