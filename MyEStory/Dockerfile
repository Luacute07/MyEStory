# Moi truong chay ASP.NET Core .NET 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

# Moi truong build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MyEStory.csproj", "./"]

RUN dotnet restore "MyEStory.csproj"

COPY . .

RUN dotnet publish "MyEStory.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Image chay chinh thuc
FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MyEStory.dll"]