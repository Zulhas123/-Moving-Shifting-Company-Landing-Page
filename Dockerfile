# syntax=docker/dockerfile:1
# =============================================================================
# Pixel Pivot BD — production image
# Multi-stage: restore and publish on the SDK, run on the slim ASP.NET runtime.
# =============================================================================

# ----------------------------------------------------------------- build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project files first so `restore` is cached until dependencies change.
COPY ["PixelPivotBD.slnx", "./"]
COPY ["src/PixelPivotBD.Domain/PixelPivotBD.Domain.csproj", "src/PixelPivotBD.Domain/"]
COPY ["src/PixelPivotBD.Application/PixelPivotBD.Application.csproj", "src/PixelPivotBD.Application/"]
COPY ["src/PixelPivotBD.Infrastructure/PixelPivotBD.Infrastructure.csproj", "src/PixelPivotBD.Infrastructure/"]
COPY ["src/PixelPivotBD.Web/PixelPivotBD.Web.csproj", "src/PixelPivotBD.Web/"]

RUN dotnet restore "src/PixelPivotBD.Web/PixelPivotBD.Web.csproj"

COPY . .

RUN dotnet publish "src/PixelPivotBD.Web/PixelPivotBD.Web.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ----------------------------------------------------------------- runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl backs the HEALTHCHECK below.
RUN apt-get update \
 && apt-get install -y --no-install-recommends curl \
 && rm -rf /var/lib/apt/lists/*

# Run as a non-root user. The uploads directory must be writable by that user.
RUN groupadd --system --gid 1001 appgroup \
 && useradd --system --uid 1001 --gid appgroup --create-home appuser

COPY --from=build /app/publish .

RUN mkdir -p /app/wwwroot/uploads /app/wwwroot/documents \
 && chown -R appuser:appgroup /app

USER appuser

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_gcServer=1

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --retries=3 \
    CMD curl --fail --silent http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "PixelPivotBD.Web.dll"]
