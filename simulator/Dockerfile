FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY src/DsRailSim/DsRailSim.csproj src/DsRailSim/
RUN dotnet restore src/DsRailSim/DsRailSim.csproj

COPY data/ data/
COPY src/ src/
RUN dotnet publish src/DsRailSim/DsRailSim.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ds-rail-sim.dll"]
CMD ["http://backend:5080", "--hiz", "10"]
