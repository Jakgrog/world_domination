FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Game.sln", "./"]
COPY ["src/services/AuthService/AuthService.Api/AuthService.Api.csproj", "src/services/AuthService/AuthService.Api/"]
COPY ["src/shared/Shared.Contracts/Shared.Contracts.csproj", "src/shared/Shared.Contracts/"]
RUN dotnet restore "src/services/AuthService/AuthService.Api/AuthService.Api.csproj"

COPY . .
RUN dotnet publish "src/services/AuthService/AuthService.Api/AuthService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "AuthService.Api.dll"]
