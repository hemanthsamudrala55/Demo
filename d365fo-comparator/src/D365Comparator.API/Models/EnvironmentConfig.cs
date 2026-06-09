namespace D365Comparator.API.Models;

public class EnvironmentConfig
{
    public string Key { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string BaseUrl { get; set; } = "";
    public string TenantId { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string SecretRef { get; set; } = "";
    public string CompanyId { get; set; } = "";
}
