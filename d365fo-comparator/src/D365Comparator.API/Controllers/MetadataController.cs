using Microsoft.AspNetCore.Mvc;
using D365Comparator.API.Models;
using D365Comparator.API.Services.Metadata;

namespace D365Comparator.API.Controllers;

[ApiController]
[Route("api/v1/metadata")]
public class MetadataController : ControllerBase
{
    private readonly IMetadataService _metadata;

    public MetadataController(IMetadataService metadata)
    {
        _metadata = metadata;
    }

    [HttpGet("resolve")]
    public async Task<IActionResult> Resolve(
        [FromQuery] string names,
        [FromQuery] string environmentKey,
        [FromQuery] string baseUrl,
        CancellationToken ct)
    {
        var tableNames = names.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var resolved = new List<MetadataResult>();
        var unresolved = new List<string>();

        foreach (var name in tableNames)
        {
            try
            {
                var result = await _metadata.ResolveAsync(name.Trim(), environmentKey, baseUrl, ct);
                resolved.Add(result);
            }
            catch
            {
                unresolved.Add(name.Trim());
            }
        }

        return Ok(new { resolved, unresolved });
    }
}
