# =============================================================================
# Multi-stage build — .NET 8 Minimal API
# Stage 1 (build): SDK completo para compilar y publicar
# Stage 2 (runtime): Solo runtime — imagen final pequeña y segura
# =============================================================================

# --- Stage 1: Build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar solo el .csproj primero para aprovechar cache de capas Docker
COPY apps/modern-net8/src/ModernApi/ModernApi.csproj ./ModernApi/
RUN dotnet restore ./ModernApi/ModernApi.csproj

# Copiar el resto del código y compilar
COPY apps/modern-net8/src/ModernApi/. ./ModernApi/
WORKDIR /src/ModernApi
RUN dotnet publish ModernApi.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# --- Stage 2: Runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Usuario no-root por seguridad
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "ModernApi.dll"]
