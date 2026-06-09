using Microsoft.AspNetCore.Mvc;
using D365Comparator.API.Models;
using D365Comparator.API.Services.Auth;

namespace D365Comparator.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokens;

    public AuthController(ITokenService tokens)
    {
        _tokens = tokens;
    }

    [HttpPost("connect")]
    public async Task<ActionResult<ConnectResponse>> Connect(
        [FromBody] ConnectRequest request, CancellationToken ct)
    {
        var response = new ConnectResponse();

        foreach (var env in request.Environments)
        {
            try
            {
                await _tokens.GetTokenAsync(env.Key, ct);
                response.Connections.Add(new ConnectionStatus
                {
                    Key = env.Key,
                    DisplayName = env.DisplayName,
                    Status = "connected",
                    CompanyId = env.CompanyId,
                    TokenExpiresAt = DateTimeOffset.UtcNow.AddHours(1)
                });
            }
            catch (Exception ex)
            {
                response.Connections.Add(new ConnectionStatus
                {
                    Key = env.Key,
                    DisplayName = env.DisplayName,
                    Status = "failed",
                    ErrorMessage = ex.Message
                });
            }
        }

        return Ok(response);
    }
}
