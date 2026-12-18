# Stage 1: Build & Generate Self-Contained EF Core Migration Bundles
ARG MCR_REGISTRY=https://microsoft.com
FROM ${MCR_REGISTRY}/dotnet/sdk:8.0 AS build
WORKDIR /src

# Install dotnet-ef pinned to .NET 8
RUN dotnet tool install --global dotnet-ef --version 8.0.11
ENV PATH="$PATH:/root/.dotnet/tools"

# Copy solution and all 9 project files first for Docker layer caching
COPY *.sln ./
COPY Main.Common/Lib.Store.Common.csproj ./Main.Common/
COPY Main.Documents/Help.Documents.csproj ./Main.Documents/
COPY Main.Infrastructure/Lib.Store.Data.Infrastructure.csproj ./Main.Infrastructure/
COPY Main.Model/Lib.Store.DomainModel.csproj ./Main.Model/
COPY Main.Services/Lib.Store.Services.csproj ./Main.Services/
COPY Main.WebAppCore/WebApp.SaasStore.csproj ./Main.WebAppCore/
COPY MyDevelopers.Logging.Api/WorkerService.Store.Logging.csproj ./MyDevelopers.Logging.Api/
COPY OutboxEmailSender.WorkerService/WorkerService.Store.EmailSender.csproj ./OutboxEmailSender.WorkerService/
COPY ResourceLibrary/Lib.Store.ResourceLibrary.csproj ./ResourceLibrary/
RUN dotnet restore Main.WebAppCore/WebApp.SaasStore.csproj

# Copy the rest of the source code
COPY . .

# Publish the main web application
RUN dotnet publish Main.WebAppCore/WebApp.SaasStore.csproj -c Release -o /app/publish --no-restore

# Build self-contained Linux x64 migration executables for all 3 DbContexts
RUN dotnet ef migrations bundle \
    --context Main.Infrastructure.DatabaseContext.IdentityAppDbContext \
    --project Main.Infrastructure/Lib.Store.Data.Infrastructure.csproj \
    --startup-project Main.WebAppCore/WebApp.SaasStore.csproj \
    --configuration Release \
    --no-build \
    --self-contained -r linux-x64 \
    -o /app/publish/migrate-identity

RUN dotnet ef migrations bundle \
    --context Main.Infrastructure.DatabaseContext.TenantDbContext \
    --project Main.Infrastructure/Lib.Store.Data.Infrastructure.csproj \
    --startup-project Main.WebAppCore/WebApp.SaasStore.csproj \
    --configuration Release \
    --no-build \
    --self-contained -r linux-x64 \
    -o /app/publish/migrate-tenant

RUN dotnet ef migrations bundle \
    --context Main.Infrastructure.DatabaseContext.LogDbContext \
    --project Main.Infrastructure/Lib.Store.Data.Infrastructure.csproj \
    --startup-project Main.WebAppCore/WebApp.SaasStore.csproj \
    --configuration Release \
    --no-build \
    --self-contained -r linux-x64 \
    -o /app/publish/migrate-log

# Stage 2: Lightweight Production Runtime Image
FROM ${MCR_REGISTRY}/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install ICU libraries required by Microsoft.Data.SqlClient on Linux
RUN apt-get update && apt-get install -y --no-install-recommends libicu-dev && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
RUN chmod +x /app/migrate-identity /app/migrate-tenant /app/migrate-log

EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApp.SaasStore.dll"]
