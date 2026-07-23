FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["./CardGameServer/CardGameServer.csproj", "./CardGameServer/"]
COPY ["./CardGame.Contracts/CardGame.Contracts.csproj", "./CardGame.Contracts/"]
RUN dotnet restore "CardGameServer/CardGameServer.csproj"
RUN dotnet restore "CardGame.Contracts/CardGame.Contracts.csproj"

COPY . .
RUN dotnet publish "CardGameServer/CardGameServer.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "CardGameServer.dll"]