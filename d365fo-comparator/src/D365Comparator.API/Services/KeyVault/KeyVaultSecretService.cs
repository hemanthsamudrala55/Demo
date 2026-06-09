using Azure.Security.KeyVault.Secrets;

namespace D365Comparator.API.Services.KeyVault;

public interface IKeyVaultSecretService
{
    Task<string> GetSecretAsync(string secretName, CancellationToken ct = default);
}

public class KeyVaultSecretService : IKeyVaultSecretService
{
    private readonly SecretClient _client;

    public KeyVaultSecretService(SecretClient client)
    {
        _client = client;
    }

    public async Task<string> GetSecretAsync(string secretName, CancellationToken ct = default)
    {
        var response = await _client.GetSecretAsync(secretName, cancellationToken: ct);
        return response.Value.Value;
    }
}
