using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using D365Comparator.API.Middleware;
using D365Comparator.API.Services.Auth;
using D365Comparator.API.Services.Comparison;
using D365Comparator.API.Services.D365;
using D365Comparator.API.Services.Export;
using D365Comparator.API.Services.KeyVault;
using D365Comparator.API.Services.Metadata;
using Polly;
using Polly.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);

// Key Vault
var vaultUri = builder.Configuration["KeyVault:VaultUri"];
if (!string.IsNullOrEmpty(vaultUri))
{
    builder.Services.AddSingleton(new SecretClient(new Uri(vaultUri), new DefaultAzureCredential()));
    builder.Services.AddSingleton<IKeyVaultSecretService, KeyVaultSecretService>();
}

// Auth + caching
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ITokenService, EntraTokenService>();

// Retry policy
var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .OrResult(r => (int)r.StatusCode == 429)
    .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));

builder.Services.AddHttpClient<ODataClient>().AddPolicyHandler(retryPolicy);
builder.Services.AddHttpClient<XppRestClient>().AddPolicyHandler(retryPolicy);
builder.Services.AddSingleton<D365AdapterFactory>();

// Domain services
builder.Services.AddSingleton<FieldNormalizer>();
builder.Services.AddSingleton<KeyMatcher>();
builder.Services.AddSingleton<IComparisonEngine, ComparisonEngine>();
builder.Services.AddSingleton<IMetadataService, MetadataService>();
builder.Services.AddSingleton<ExcelExportService>();
builder.Services.AddSingleton<CsvExportService>();
builder.Services.AddSingleton<JsonExportService>();

// CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:5173" };
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();
