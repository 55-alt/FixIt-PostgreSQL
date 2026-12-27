# Couverture et tests — v1-final

- Date de mesure : 2026-12-27
- Commit : `v1-final` (`a22b4db`)
- Commande : `dotnet test FixIt.API.Tests --settings FixIt.API.Tests/coverlet.runsettings --collect:"XPlat Code Coverage"`

## Résultat

- Tests : **133** (unitaires + intégration PostgreSQL)
- Couverture lignes : **98,15 %**
- Couverture branches : **92,99 %**
- Périmètre : Controllers + Services (selon `coverlet.runsettings`)

## Comparaison v0 → v1

| Métrique | v0-baseline | v1-final |
|---|---|---|
| Tests backend | 0 | **133** |
| Couverture lignes | 0 % | **98,15 %** |
| Couverture branches | 0 % | **92,99 %** |
| Lizard C# — méthodes CCN ≥ 10 | 6 | **2** (DbSeeder, ValiderTokenJwt — hors périmètre / au seuil) |
| Lizard C# — SignalementsController | 4 warnings | **0** (les 4 méthodes refactorées en I5) |
| Lizard TS warnings | 1 | 2 (dashboard.ts, périmètre frontend Takoua) |
| `[Fact]` / `[Theory]` | 0 | 92 |
| Projets de test `.csproj` | 0 | 1 |
| Tests frontend (`it`) | 5 | 14 |