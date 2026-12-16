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
        var logger = services.GetRequiredService<ILogger<TenantDbContext>>();

        var identityDb = services.GetRequiredService<IdentityAppDbContext>();
        var tenantDb = services.GetRequiredService<TenantDbContext>();
        var logDb = services.GetRequiredService<LogDbContext>();

        const int maxRetries = 6;
        for ( int attempt = 1 ; attempt <= maxRetries ; attempt++ )
        {
            try
            {
                logger.LogInformation ("Applying EF Core migrations to Linux SQL Server (Attempt {Attempt}/{Max})...",attempt,maxRetries);

                await identityDb.Database.MigrateAsync ();
                await tenantDb.Database.MigrateAsync ();
                await logDb.Database.MigrateAsync ();

                await SeedIdentityDatabaseAsync (services,identityDb,logger);
                await SeedTenantDatabaseAsync (tenantDb,logger);

                logger.LogInformation ("All 3 Linux SQL Server databases migrated and seeded successfully.");
                return;
            }
            catch ( Exception ex ) when ( attempt < maxRetries )
            {
                logger.LogWarning (ex,"SQL Server container is still warming up. Retrying in 5 seconds...");
                await Task.Delay (TimeSpan.FromSeconds (5));
            }
        }
    }

    private static async Task SeedIdentityDatabaseAsync (IServiceProvider services,IdentityAppDbContext identityDb,ILogger<TenantDbContext> logger)
    {
        _ = await identityDb.Database.ExecuteSqlRawAsync ("""
            IF NOT EXISTS (SELECT 1 FROM [dbo].[Tenants] WHERE [TenantId] = '00000001-0000-0000-0000-000000000000')
            BEGIN
                INSERT INTO [dbo].[Tenants] ([TenantId], [TenantName], [HostType], [Host], [IsActive])
                VALUES
                    ('00000005-0000-0000-0000-000000000000', N'exaudi', 0, N'magiclens', 1),
                    ('00000006-0000-0000-0000-000000000000', N'exaudi', 0, N'exaudi', 1),
                    ('00000007-0000-0000-0000-000000000000', N'finearts', 0, N'finearts', 1),
                    ('00000008-0000-0000-0000-000000000000', N'lifestyles', 0, N'lifestyles', 1);
            END

            IF NOT EXISTS (SELECT 1 FROM [dbo].[TenantThemes] WHERE [Id] = '10000001-0000-0000-0000-000000000000')
            BEGIN
                INSERT INTO [dbo].[TenantThemes] (
                    [Id], [MenuItemHoverBGColor], [MenuItemHoverColor], [MenuBackgroundColor],
                    [FontStack], [LogoRelativeFilePath], [TenantId], [IsActive],
                    [BodyBackgroundColor], [BodyColor], [ButtonBGBorderColor], [HeaderColor], [LogoColor]
                )
                VALUES
                    (
                        '10000001-0000-0000-0000-000000000000', N'white', N'darkgray', N'#240202',
                        N'Garamond, Baskerville, ''Baskerville Old Face'', ''Hoefler Text'', Georgia, ''Times New Roman'', serif',
                        N'', '00000007-0000-0000-0000-000000000000', 1,
                        N' #494d52', N' #3b3c3d', N'', N' #3b3c3d', N'#3b3c3d'
                    ),
                    (
                        '10000012-0000-0000-0000-000000000000', N'white', N'#240202', N'darkgray',
                        N'system-ui, -apple-system, ''Segoe UI'', Roboto, ''Helvetica Neue'', Arial, sans-serif',
                        N'', '00000008-0000-0000-0000-000000000000', 1,
                        N' #494d52', N' #3b3c3d', N'', N' #3b3c3d', N'#3b3c3d'
                    );
            END
        """);

        var config = services.GetRequiredService<IConfiguration>();
        var configuredDomain = config.GetValue<string>("Tenancy:RootDomain");
        var baseDomain = string.IsNullOrWhiteSpace(configuredDomain) ? "local" : configuredDomain.Trim();
        var provisionerBaseUrl = config["Provisioner:BaseUrl"];
        var provisionerApiKey = config["Provisioner:ApiKey"];

        if ( !Uri.TryCreate (provisionerBaseUrl,UriKind.Absolute,out var provisionerUri) )
        {
            logger.LogWarning ("Provisioner:BaseUrl is missing or invalid; skipping domain provisioning.");
            return;
        }

        if ( string.IsNullOrWhiteSpace (provisionerApiKey) )
        {
            logger.LogWarning ("Provisioner:ApiKey is missing; skipping domain provisioning.");
            return;
        }

        var seededTenants = new[]
        {
            new { Id = "00000005-0000-0000-0000-000000000000", Subdomain = "magiclens" },
            new { Id = "00000006-0000-0000-0000-000000000000", Subdomain = "exaudi" },
            new { Id = "00000007-0000-0000-0000-000000000000", Subdomain = "finearts" },
            new { Id = "00000008-0000-0000-0000-000000000000", Subdomain = "lifestyles" }
        };


        foreach ( var tenant in seededTenants )
        {
            var fullDomain = $"{tenant.Subdomain}.{baseDomain}";
            try
            {
                using var request = new HttpRequestMessage (HttpMethod.Post,new Uri (provisionerUri,"provision-tenant"))
                {
                    Content = JsonContent.Create (new { domain = fullDomain, tenant_id = tenant.Id })
                };
                request.Headers.Add ("X-Internal-Api-Key",provisionerApiKey);

                using var response = await ProvisionerHttpClient.SendAsync (request);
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
                // Never crash web app startup if provisioner is still warming up
                logger.LogWarning (ex,"Could not reach python-provisioner for {Domain} during startup.",fullDomain);
            }
        }
    }

    private static async Task SeedTenantDatabaseAsync (TenantDbContext tenantDb,ILogger<TenantDbContext> logger)
    {
        _ = await tenantDb.Database.ExecuteSqlRawAsync ("""
            IF NOT EXISTS (SELECT 1 FROM [dbo].[Pages] WHERE [PageID] = 42)
            BEGIN
                SET IDENTITY_INSERT [dbo].[Pages] ON;
                INSERT INTO [dbo].[Pages] ([PageID], [EnumPublicPage], [MyTenantId], [IsActive], [TenantCountry])
                VALUES
                    (35, 1, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (36, 3, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (37, 8, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (38, 4, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (39, 5, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (40, 6, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (41, 2, '00000007-0000-0000-0000-000000000000', 1, 1),
                    (42, 7, '00000007-0000-0000-0000-000000000000', 1, 1);
                SET IDENTITY_INSERT [dbo].[Pages] OFF;

        SET IDENTITY_INSERT [dbo].[Pages] ON;
                INSERT INTO [dbo].[Pages] ([PageID], [EnumPublicPage], [MyTenantId], [IsActive], [TenantCountry])
                VALUES
                    (27, 1, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (28, 3, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (29, 8, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (30, 4, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (31, 5, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (32, 6, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (33, 2, '00000008-0000-0000-0000-000000000000', 1, 1),
                    (34, 7, '00000008-0000-0000-0000-000000000000', 1, 1);
                SET IDENTITY_INSERT [dbo].[Pages] OFF;
            END

            IF NOT EXISTS (SELECT 1 FROM [dbo].[Products] WHERE [ProductID] = 1)
            BEGIN
                SET IDENTITY_INSERT [dbo].[Products] ON;
                INSERT INTO [dbo].[Products] (
                    [ProductID], [PostType], [ProductName], [Description],
                    [CategoryID], [SubCategoryID], [Price], [Discount], [SaleCommission],
                    [NameTag], [MyTenantId], [TenantCountry], [CreatedBy], [CreatedDate], [IsActive]
                )
                VALUES
                    (1, 4, N'Macaw Parrot Fine Art', N'🎨 Macaws are among the most celebrated subjects in wildlife art.', 5, 18, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'Oil & Acrylic, Watercolor paintings, wildlife art', '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1),
                    (2, 4, N'🏔️ Fine Art Landscape Paintings', N'Fine art landscape paintings of macaws on cliffs and rocks.', 5, 18, CAST(5200.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'landscape, oil painting, macaws', '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1),
                    (3, 4, N'Wall painting frame 🐦 Scarlet Macaw', N'Wall painting frame 🐦 Scarlet Macaw canvas print.', 5, 18, CAST(7000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'wall frame, scarlet macaw', '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1),
                    (4, 4, N'Wall painting frame 🐦 Blue & Gold Macaw', N'Wall painting frame 🐦 Blue & Gold Macaw limited edition.', 5, 18, CAST(5000.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), CAST(5.00 AS Decimal(18, 2)), N'wall frame, blue gold macaw', '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1);
                SET IDENTITY_INSERT [dbo].[Products] OFF;
            END

            IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductImageFiles] WHERE [ProductImageFileID] = 1)
            BEGIN
                SET IDENTITY_INSERT [dbo].[ProductImageFiles] ON;
                INSERT INTO [dbo].[ProductImageFiles] (
                    [ProductImageFileID], [FileContent], [FilePath], [ProductID],
                    [MyTenantId], [TenantCountry], [CreatedBy], [CreatedDate], [IsActive]
                )
                VALUES
                    (1, NULL, N'/TenantProducts/IMG_20260617_203406.jpg', 1, '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1),
                    (2, NULL, N'/TenantProducts/IMG_20260617_203447.jpg', 2, '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1),
                    (3, NULL, N'/TenantProducts/IMG_20260617_203517.jpg', 3, '00000007-0000-0000-0000-000000000000', 1, '00000006-0000-0000-0000-000000000000', CAST(N'2026-08-28T16:10:21.0520589' AS DateTime2), 1);
                SET IDENTITY_INSERT [dbo].[ProductImageFiles] OFF;
            END
        """);
    }
}
