# ──────────────────────────────────────────────
#  Stage 1 – Build
# ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy .csproj files first so NuGet restore is cached as its own layer.
COPY src/EpicWorld.Api/EpicWorld.Api.csproj                       EpicWorld.Api/
COPY src/EpicWorld.Application/EpicWorld.Application.csproj       EpicWorld.Application/
COPY src/EpicWorld.Domain/EpicWorld.Domain.csproj                EpicWorld.Domain/
COPY src/EpicWorld.Infrastructure/EpicWorld.Infrastructure.csproj EpicWorld.Infrastructure/

RUN dotnet restore EpicWorld.Api/EpicWorld.Api.csproj

# Copy all remaining source and publish.
COPY src/ .

RUN dotnet publish EpicWorld.Api/EpicWorld.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# ──────────────────────────────────────────────
#  Stage 2 – Runtime
# ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy AS final
WORKDIR /app

COPY --from=build /app/publish .

# Run as non-root for security.
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "EpicWorld.Api.dll"]
