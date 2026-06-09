using D365Comparator.API.Services.Comparison;

namespace D365Comparator.API.Services.Export;

public interface IExportService
{
    string ContentType { get; }
    string FileExtension { get; }
    byte[] Export(ComparisonResult result);
}
