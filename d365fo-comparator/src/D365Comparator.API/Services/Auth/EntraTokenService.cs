using Microsoft.Extensions.Caching.Memory;
using Microsoft.Identity.Client;
using D365Comparator.API.Services.KeyVault;

namespace D365Comparator.API.Services.Auth;

public class EntraTokenService : ITokenService
{
    private readonly IKeyVaultSecretService _secrets;
    private readonly IMemoryCache _cache;

    public EntraTokenService(IKeyVaultSecretService secrets, IMemoryCache cache)
    {
        _secrets = secrets;
        _cache = cache;
    }

    public async Task<string> GetTokenAsync(string environmentKey, CancellationToken ct = default)
    {
        var cacheKey = $"token_{environmentKey}";
        if (_cache.TryGetValue(cacheKey, out string? cachedToken) && cachedToken != null)
            return cachedToken;

        var clientId     = await _secrets.GetSecretAsync($"{environmentKey}-client-id", ct);
        var clientSecret = await _secrets.GetSecretAsync($"{environmentKey}-client-secret", ct);
        var tenantId     = await _secrets.GetSecretAsync($"{environmentKey}-tenant-id", ct);
        var resourceUrl  = await _secrets.GetSecretAsync($"{environmentKey}-resource-url", ct);

        var app = ConfidentialClientApplicationBuilder
            .Create(clientId)
            .WithClientSecret(clientSecret)
            .WithAuthority($"https://login.microsoftonline.com/{tenantId}")
            .Build();

        var result = await app
            .AcquireTokenForClient(new[] { $"{resourceUrl}/.default" })
            .ExecuteAsync(ct);

        _cache.Set(cacheKey, result.AccessToken,
            TimeSpan.FromSeconds((result.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds - 60));

        return result.AccessToken;
    }
}
