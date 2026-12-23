# I10 : taille de l'image Docker de l'API (avant / après multi-stage)

> **Famille de métriques :** efficacité de performance (ISO/IEC 25010), empreinte de l'artefact livré.
> **Responsable :** Youssef (tâche I10, phase Improve).
> **Date des mesures :** 23 décembre 2026.

## Comparaison

| Image | Base d'exécution | Utilisateur | Taille |
|---|---|---|---|
| `fixit-api:simple` (mono-étape, mesure avant) | `mcr.microsoft.com/dotnet/sdk:10.0.404` | root | 1,79 GB |
| `fixit-api:multi` (multi-stage, mesure après) | `mcr.microsoft.com/dotnet/aspnet:10.0.15` | app (non-root, uid 1654) | 371 MB |

**Réduction : 79 %** (1,79 GB vers 371 MB).

## Pourquoi

- L'image simple embarquait le SDK .NET complet (compilateur, MSBuild, NuGet, outils CLI), qui ne sert qu'à la compilation.
- L'image multi-stage ne conserve que le runtime ASP.NET et les DLL publiées.
- L'utilisateur final est `app` (non-root), pas `root`.
- `curl` est installé pour le healthcheck de `compose.yaml`, puis l'utilisateur bascule sur `app`.

## Commandes de mesure

```powershell
docker images fixit-api:simple --format "{{.Repository}}:{{.Tag}} -> {{.Size}}"
docker images fixit-api:multi  --format "{{.Repository}}:{{.Tag}} -> {{.Size}}"
```

## Sources

- `Dockerfile` (multi-stage) : versionné dans le dépôt.
- `Dockerfile.simple` (mesure avant) : voir la remarque ci-dessous.
