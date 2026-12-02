FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY src/RayTrace.Domain/RayTrace.Domain.csproj src/RayTrace.Domain/
COPY src/RayTrace.Application/RayTrace.Application.csproj src/RayTrace.Application/
COPY src/RayTrace.Infrastructure/RayTrace.Infrastructure.csproj src/RayTrace.Infrastructure/
COPY src/RayTrace.Api/RayTrace.Api.csproj src/RayTrace.Api/

RUN dotnet restore src/RayTrace.Api/RayTrace.Api.csproj

COPY src/ src/
RUN dotnet publish src/RayTrace.Api/RayTrace.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5080
ENTRYPOINT ["dotnet", "RayTrace.Api.dll"]
