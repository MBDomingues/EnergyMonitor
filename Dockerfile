FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["EnergyMonitor.API/EnergyMonitor.API.csproj", "EnergyMonitor.API/"]
RUN dotnet restore "EnergyMonitor.API/EnergyMonitor.API.csproj"
COPY . .
WORKDIR "/src/EnergyMonitor.API"
RUN dotnet build "EnergyMonitor.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EnergyMonitor.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EnergyMonitor.API.dll"]