namespace D365Comparator.API.Models;

public class ConnectRequest
{
    public List<EnvironmentConfig> Environments { get; set; } = new();
}

public class ConnectionStatus
{
    public string Key { get; set; } = "";
    public string Status { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string? D365Version { get; set; }
    public string? CompanyId { get; set; }
    public DateTimeOffset? TokenExpiresAt { get; set; }
    public string? ErrorMessage { get; set; }
}

public class ConnectResponse
{
    public string SessionId { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public List<ConnectionStatus> Connections { get; set; } = new();
}
