using D365Comparator.API.Models;

namespace D365Comparator.API.Services.Metadata;

public interface IMetadataService
{
    Task<MetadataResult> ResolveAsync(string tableName, string environmentKey, string baseUrl, CancellationToken ct = default);
}
