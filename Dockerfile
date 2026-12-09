# Stage 1: Build & Test
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY RoboTwin.slnx ./
COPY src/RoboTwin.Core/RoboTwin.Core.csproj src/RoboTwin.Core/
COPY src/RoboTwin.Api/RoboTwin.Api.csproj src/RoboTwin.Api/
COPY tests/RoboTwin.Tests/RoboTwin.Tests.csproj tests/RoboTwin.Tests/
RUN dotnet restore

COPY . .
RUN dotnet test --no-restore -c Release
RUN dotnet publish src/RoboTwin.Api/RoboTwin.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: Lightweight Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RoboTwin.Api.dll"]
