# Dockerfile MULTI-STAGE (mesure "après").
# Étape 1 (build) : image SDK, compile et publie l'API.
# Étape 2 (final) : image d'exécution minimale ASP.NET, utilisateur non-root.
# Sources :
# - https://learn.microsoft.com/dotnet/core/docker/build-container
# - https://learn.microsoft.com/dotnet/core/docker/container-images (utilisateur "app" intégré depuis .NET 8)
# - https://docs.docker.com/build/building/multi-stage/
# - https://learn.microsoft.com/dotnet/core/docker/build-container#non-root-user (--chown, USER app)

FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS build
WORKDIR /src
COPY FixIt.API/FixIt.API.csproj FixIt.API/
RUN dotnet restore FixIt.API/FixIt.API.csproj
COPY FixIt.API/ FixIt.API/
RUN dotnet publish FixIt.API/FixIt.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.15 AS final
WORKDIR /app

# curl sert uniquement au healthcheck de compose.yaml (installé avant de basculer sur "app").
USER root
RUN apt-get update \
    && apt-get install -y --only-upgrade libc6 libc-bin login passwd \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build --chown=app:app /app/publish .
ENV ASPNETCORE_URLS=http://+:5012
EXPOSE 5012
USER app
ENTRYPOINT ["dotnet", "FixIt.API.dll"]
