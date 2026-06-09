using Microsoft.AspNetCore.Mvc;
using D365Comparator.API.Services.Comparison;
using D365Comparator.API.Services.Export;

namespace D365Comparator.API.Controllers;

[ApiController]
[Route("api/v1/export")]
public class ExportController : ControllerBase
{
    private readonly ExcelExportService _excel;
    private readonly CsvExportService _csv;
    private readonly JsonExportService _json;

    public ExportController(ExcelExportService excel, CsvExportService csv, JsonExportService json)
    {
        _excel = excel;
        _csv = csv;
        _json = json;
    }

    [HttpPost]
    public IActionResult Export([FromBody] ComparisonResult result, [FromQuery] string format = "excel")
    {
        IExportService svc = format.ToLower() switch
        {
            "csv"  => _csv,
            "json" => _json,
            _      => _excel
        };

        var bytes = svc.Export(result);
        var filename = $"comparison_{result.ObjectName}_{DateTime.UtcNow:yyyyMMddHHmmss}.{svc.FileExtension}";
        return File(bytes, svc.ContentType, filename);
    }
}
