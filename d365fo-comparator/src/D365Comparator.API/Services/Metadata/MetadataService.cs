using D365Comparator.API.Models;
using D365Comparator.API.Services.D365;

namespace D365Comparator.API.Services.Metadata;

public class MetadataService : IMetadataService
{
    private readonly XppRestClient _xpp;
    private readonly ILogger<MetadataService> _logger;

    public MetadataService(XppRestClient xpp, ILogger<MetadataService> logger)
    {
        _xpp = xpp;
        _logger = logger;
    }

    public async Task<MetadataResult> ResolveAsync(
        string tableName, string environmentKey, string baseUrl, CancellationToken ct = default)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(tableName, @"^[A-Za-z][A-Za-z0-9_]{1,99}$"))
            throw new ArgumentException($"Invalid table name: '{tableName}'");

        try
        {
            return await _xpp.GetTableMetadataAsync(baseUrl, tableName, environmentKey, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "X++ metadata fetch failed for '{Table}', returning minimal result", tableName);
            return new MetadataResult { TableName = tableName, ResolvedAs = "odata_entity" };
        }
    }
}
