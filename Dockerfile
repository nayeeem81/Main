FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy renamed .csproj files into their existing folder paths
COPY ["Main.WebAppCore/WebApp.SaasStore.csproj", "Main.WebAppCore/"]
COPY ["Main.Services/Lib.Store.Services.csproj", "Main.Services/"]
COPY ["Main.Infrastructure/Lib.Store.Data.Infrastructure.csproj", "Main.Infrastructure/"]
COPY ["Main.Model/Lib.Store.DomainModel.csproj", "Main.Model/"]
COPY ["Main.Common/Lib.Store.Common.csproj", "Main.Common/"]
COPY ["Main.Documents/Main.Documents.csproj", "Main.Documents/"]
COPY ["ResourceLibrary/Lib.Store.ResourceLibrary.csproj", "ResourceLibrary/"]

RUN dotnet restore "Main.WebAppCore/WebApp.SaasStore.csproj"

COPY . .
WORKDIR "/src/Main.WebAppCore"
RUN dotnet publish "WebApp.SaasStore.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
COPY ["Main.Infrastructure/DatabaseContext/Seed Sql/SeedTenantProducts.sql", "./SeedData/SeedTenantProducts.sql"]

ENTRYPOINT ["dotnet", "WebApp.SaasStore.dll"]
