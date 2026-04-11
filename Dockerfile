# =========================
# Base runtime
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

# =========================
# Build
# =========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar apenas csproj (melhor cache)
COPY ["src/SecureAuth.API/SecureAuth.API.csproj", "SecureAuth.API/"]

RUN dotnet restore "SecureAuth.API/SecureAuth.API.csproj"

# Copiar restante
COPY . .

WORKDIR "/src/src/SecureAuth.API"

# Publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# =========================
# Final
# =========================
FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SecureAuth.API.dll"]