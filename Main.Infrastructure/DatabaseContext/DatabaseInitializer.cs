using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Main.Infrastructure.DatabaseContext;

public static class DatabaseInitializer
{
    private static readonly HttpClient ProvisionerHttpClient = new();

    public static async Task InitializeAndSeedAsync (IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        // ✅ Replace with this:
        var logger = ((ILoggerFactory)services.GetRequiredService(typeof(ILoggerFactory))).CreateLogger(nameof(DatabaseInitializer));

        var identityDb = (IdentityAppDbContext)services.GetRequiredService(typeof(IdentityAppDbContext));


        var config = services.GetRequiredService<IConfiguration>();
        var configuredDomain = config.GetValue<string>("Tenancy:RootDomain");
        var baseDomain = string.IsNullOrWhiteSpace(configuredDomain) ? "local" : configuredDomain.Trim();
        var provisionerBaseUrl = config["Provisioner:BaseUrl"];
        var provisionerApiKey = config["Provisioner:ApiKey"];

        if ( !Uri.TryCreate (provisionerBaseUrl,UriKind.Absolute,out var provisionerUri) || string.IsNullOrWhiteSpace (provisionerApiKey) )
        {
            logger.LogWarning ("Provisioner:BaseUrl or Provisioner:ApiKey is missing; skipping SSL provisioning.");
            return;
        }

        const int maxRetries = 6;
        for ( int attempt = 1 ; maxRetries >= attempt ; attempt++ )
        {
            try
            {
                var tenants = await identityDb.Tenants
                    .Where(t => t.IsActive && !string.IsNullOrWhiteSpace(t.Host))
                    .Select(t => new { t.TenantId, t.Host })
                    .ToListAsync();

                foreach ( var tenant in tenants )
                {
                    var fullDomain = tenant.Host.Contains('.')
                        ? tenant.Host.Trim().ToLowerInvariant()
                        : $"{tenant.Host.Trim().ToLowerInvariant()}.{baseDomain}";

                    try
                    {
                        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(provisionerUri, "provision-tenant"))
                        {
                            Content = JsonContent.Create(new { domain = fullDomain, tenant_id = tenant.TenantId.ToString() })
                        };
                        request.Headers.Add ("X-Internal-Api-Key",provisionerApiKey);

                        using var response = await ProvisionerHttpClient.SendAsync(request);
                        if ( response.IsSuccessStatusCode )
                        {
                            logger.LogInformation ("Provisioned SSL & Nginx config for {Domain}",fullDomain);
                        }
                        else
                        {
                            logger.LogWarning ("Python provisioner returned HTTP {StatusCode} for {Domain}",response.StatusCode,fullDomain);
                        }
                    }
                    catch ( Exception ex )
                    {
                        logger.LogWarning (ex,"Could not reach python-provisioner for {Domain} during startup.",fullDomain);
                    }
                }

                break;
            }
            catch ( Exception ex ) when ( maxRetries > attempt )
            {
                logger.LogWarning (ex,"Database not ready on attempt {Attempt}/{MaxRetries}. Retrying in 5s...",attempt,maxRetries);
                await Task.Delay (TimeSpan.FromSeconds (5));
            }
        }
    }
}
