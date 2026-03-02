FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Game.sln", "./"]
COPY ["src/services/LeaderboardService/LeaderboardService.Api/LeaderboardService.Api.csproj", "src/services/LeaderboardService/LeaderboardService.Api/"]
COPY ["src/shared/Shared.Contracts/Shared.Contracts.csproj", "src/shared/Shared.Contracts/"]
RUN dotnet restore "src/services/LeaderboardService/LeaderboardService.Api/LeaderboardService.Api.csproj"

COPY . .
RUN dotnet publish "src/services/LeaderboardService/LeaderboardService.Api/LeaderboardService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "LeaderboardService.Api.dll"]
