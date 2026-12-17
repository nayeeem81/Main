using Main.Model.Identity;
using Microsoft.AspNetCore.Identity;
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
        var logger = (ILogger<TenantDbContext>)services.GetRequiredService(typeof(ILogger<TenantDbContext>));
        var identityDb = (IdentityAppDbContext)services.GetRequiredService(typeof(IdentityAppDbContext));
        var tenantDb = (TenantDbContext)services.GetRequiredService(typeof(TenantDbContext));
        var logDb = (LogDbContext)services.GetRequiredService(typeof(LogDbContext));

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();




        const int maxRetries = 6;
        for ( int attempt = 1 ; attempt <= maxRetries ; attempt++ )
        {
            // 1. Seed Tenants & TenantThemes
            _ = await identityDb.Database.ExecuteSqlRawAsync ("""
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Tenants] WHERE [TenantId] = '00000005-0000-0000-0000-000000000000')
                BEGIN
                    INSERT INTO [dbo].[Tenants] ([TenantId], [TenantName], [HostType], [Host], [IsActive])
                    VALUES
                        ('00000005-0000-0000-0000-000000000000', N'magiclens', 0, N'magiclens', 1),
                        ('00000006-0000-0000-0000-000000000000', N'exaudi',    0, N'exaudi', 1),
                        ('00000007-0000-0000-0000-000000000000', N'finearts',  0, N'finearts', 1),
                        ('00000008-0000-0000-0000-000000000000', N'lifestyles',0, N'lifestyles', 1);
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
                            N'system-ui, -apple-system, ''Segoe UI'', Roboto,''Helvetica Neue'', Arial, sans-serif',
                            N'', '00000008-0000-0000-0000-000000000000', 1,
                            N' #494d52', N' #3b3c3d', N'', N' #3b3c3d', N'#3b3c3d'
                        );
                END
            """);

            // 2. Seed Global Roles, Global Admin, and Tenant Users
            await SeedUsersAndRolesAsync (services,identityDb,logger);

            // 3. Provision Nginx & SSL via Python Provisioner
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
                    using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(provisionerUri, "provision-tenant"))
                    {
                        Content = JsonContent.Create(new { domain = fullDomain, tenant_id = tenant.Id })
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


    private static async Task SeedUsersAndRolesAsync (
        IServiceProvider services,
        IdentityAppDbContext identityDb,
        ILogger<TenantDbContext> logger)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Seed Global Identity Roles
        foreach ( var roleName in new[] { "GlobalAdmin","User" } )
        {
            if ( !await roleManager.RoleExistsAsync (roleName) )
            {
                _ = await roleManager.CreateAsync (new IdentityRole (roleName));
            }
        }

        const string defaultPassword = "Focus@1nm";

        // Seed Global Admin User
        const string globalAdminEmail = "admin@system.com";
        if ( await userManager.FindByEmailAsync (globalAdminEmail) is null )
        {
            var globalAdmin = new ApplicationUser("00000005-0000-0000-0000-000000000000")
            {
                UserName = globalAdminEmail,
                Email = globalAdminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(globalAdmin, defaultPassword);
            if ( result.Succeeded )
            {
                _ = await userManager.AddToRoleAsync (globalAdmin,"GlobalAdmin");
            }
            else
            {
                logger.LogError ("Failed creating GlobalAdmin: {Errors}",string.Join (", ",result.Errors.Select (e => e.Description)));
            }
        }

        // Tenant IDs matching the Tenants table seeded above
        var tenantMagiclens = Guid.Parse("00000005-0000-0000-0000-000000000000");
        var tenantExaudi    = Guid.Parse("00000006-0000-0000-0000-000000000000");
        var tenantFinearts  = Guid.Parse("00000007-0000-0000-0000-000000000000");
        var tenantLifestyle = Guid.Parse("00000008-0000-0000-0000-000000000000");

        var tenantUsers = new[]
        {
            new { UserId = "00000006-0000-0000-0000-000000000000", Email = "tenant1.admin@test.com",   TenantId = tenantMagiclens, TenantRole = "Admin"   },
            new { UserId = "00000007-0000-0000-0000-000000000000", Email = "tenant1.manager@test.com", TenantId = tenantMagiclens, TenantRole = "Manager" },
            new { UserId = "00000008-0000-0000-0000-000000000000", Email = "tenant1.member@test.com",  TenantId = tenantMagiclens, TenantRole = "Member"  },
            new { UserId = "00000009-0000-0000-0000-000000000000", Email = "tenant2.admin@test.com",   TenantId = tenantExaudi,    TenantRole = "Admin"   },
            new { UserId = "0000000a-0000-0000-0000-000000000000", Email = "tenant2.manager@test.com", TenantId = tenantExaudi,    TenantRole = "Manager" },
            new { UserId = "0000000b-0000-0000-0000-000000000000", Email = "tenant2.member@test.com",  TenantId = tenantExaudi,    TenantRole = "Member"  },
            new { UserId = "0000000c-0000-0000-0000-000000000000", Email = "finearts@test.com",        TenantId = tenantFinearts,  TenantRole = "Admin"   },

new { UserId = "0000000d-0000-0000-0000-000000000000", Email = "lifestyles@test.com",      TenantId = tenantLifestyle, TenantRole = "Admin"   }
};
        foreach ( var item in tenantUsers )
        {
            var user = await userManager.FindByEmailAsync(item.Email);
            if ( user is null )
            {
                user = new ApplicationUser (item.UserId)
                {
                    UserName = item.Email,
                    Email = item.Email,
                    EmailConfirmed = true
                };
                var createResult = await userManager.CreateAsync(user, defaultPassword);
                if ( !createResult.Succeeded )
                {
                    logger.LogError ("Failed creating {Email}: {Errors}",item.Email,string.Join (", ",createResult.Errors.Select (e => e.Description)));
                    continue;
                }
            }
            if ( !await userManager.IsInRoleAsync (user,"User") )
            {
                _ = await userManager.AddToRoleAsync (user,"User");
            }
            bool hasTenantRole = await identityDb.TenantUserRoles
.AnyAsync(r => r.UserId == user.Id && r.TenantId == item.TenantId);
            if ( !hasTenantRole )
            {
                _ = identityDb.TenantUserRoles.Add (new TenantUserRole
                {
                    UserId = user.Id,
                    TenantRole = item.TenantRole,
                    TenantId = item.TenantId
                });
            }
        }
        _ = await identityDb.SaveChangesAsync ();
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
