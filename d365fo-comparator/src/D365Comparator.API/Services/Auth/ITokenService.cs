namespace D365Comparator.API.Services.Auth;

public interface ITokenService
{
    Task<string> GetTokenAsync(string environmentKey, CancellationToken ct = default);
}
