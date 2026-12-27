# Mesures SonarCloud ISO/IEC 5055 — `v1-final` : FixIt

> **Famille de métriques :** Analyse statique de qualité logicielle (ISO/IEC 5055 — Maintenabilité, Fiabilité, Sécurité).  
> **Responsable :** Nour Khemissi (tâche `C5`, Phase 5 – Control).  
> **Référence mesurée :** tag `v1-final` (`a22b4db`), exécuté le 27/12/2026 via le pipeline GitHub Actions (`CI – Build, Tests, Analyse Statique & Artefact #125`, `workflow_dispatch` avec `target_ref=v1-final`, durée 2 min 53 s).  
> **Preuves brutes archivées :** `docs/mesures/v1/sonar-metrics-v1.json` et `docs/mesures/v1/sonar-issues-v1.json`.

---

## 1. Synthèse comparative globale (`v0-baseline` → `v1-final`)

| Indicateur SonarCloud (ISO/IEC 5055) | `v0-baseline` (07/12/2026) | `v1-final` (27/12/2026) | Variation | Seuil contrat qualité | Statut |
| :--- | :---: | :---: | :---: | :---: | :---: |
| Lignes de code (NLOC) / Fichiers | 6 193 / 50 | **7 098 / 59** | +905 NLOC *(ajout services & tests)* | — | — |
| **Note Maintenabilité (`sqale_rating`)** | **A** (1.0) | **A** (1.0) | Maintenue A | **A** | ✅ Atteint |
| **Note Fiabilité (`reliability_rating`)** | **C** (3.0) | **A** (1.0) | **C → A** | **A** | ✅ Atteint |
| **Note Sécurité (`security_rating`)** | **C** (3.0) | **A** (1.0) | **C → A** | **A** | ✅ Atteint |
| **Défauts totaux ouverts (`issues`)** | **44** | **12** | **−72,7 %** | Baisse forte | ✅ Atteint |
| **Bugs** | **21** | **0** | **−100 %** | **0** | ✅ Atteint |
| **Vulnérabilités** | **1** | **0** | **−100 %** | **0** | ✅ Atteint |
| **Security Hotspots** | **0** | **0** | 0 | **0** | ✅ Atteint |
| **Code Smells majeurs / critiques** | **13** | **0** | **−100 %** | **0** | ✅ Atteint |
| **Code Smells totaux** | **22** *(13 Maj, 1 Min, 8 Info)* | **12** *(0 Maj, 1 Min, 11 Info)* | **−45,5 %** | Réduction | ✅ Atteint |
| **Dette technique (`sqale_index`)** | **67 min** | **2 min** | **−97,0 %** | Ratio ≤ 5 % | ✅ Atteint |
| **Ratio de dette (`sqale_debt_ratio`)** | 0,0 % | **0,0 %** | 0,0 % | ≤ 5 % | ✅ Atteint |
| **Duplication globale** | 0,0 % | **0,0 %** (0 ligne) | Maintenue 0 % | **< 3 %** | ✅ Atteint |
| **Couverture globale SonarCloud** | **0,0 %** | **72,7 %** | **+72,7 pts** | **≥ 60 %** | ✅ Atteint |

---

## 2. Zoom sur la modularité du backend (`SignalementsController.cs` et nouveaux Services)

Mesures individuelles extraites de l'API SonarCloud (`/api/measures/component_tree`) sur `v1-final` :

| Fichier backend | NLOC (`v0` → `v1`) | Complexité cognitive (`v0` → `v1`) | Couverture SonarCloud (`v1`) | Code Smells (`v1`) |
| :--- | :---: | :---: | :---: | :---: |
| `FixIt.API/Controllers/SignalementsController.cs` | 516 → **111** *(−78,5 %)* | 103 → **9** *(−91,3 %)* | **95,9 %** | 1 *(INFO `CA1859`)* |
| `FixIt.API/Services/SignalementService.cs` *(nouveau)* | — → **504** | — → **73** | **96,8 %** | 5 *(INFO `CA1862` SQL)* |
| `FixIt.API/Services/NotificationService.cs` *(nouveau)* | — → **103** | — → **13** | **100,0 %** | **0** |
| `FixIt.API/Services/SignalementResultat.cs` *(nouveau)* | — → **36** | — → **0** | **100,0 %** | **0** |

**Lecture :** la classe monolithique `SignalementsController.cs` a perdu **78,5 %** de ses lignes effectives (516 → 111 NLOC) et **91,3 %** de sa complexité cognitive (103 → 9). L'ensemble de la chaîne métier extraite (`SignalementService`, `NotificationService`, `SignalementResultat`, `SignalementsController`) atteint entre **95,9 % et 100,0 %** de couverture automatisée, confirmant les mesures Lizard indépendantes de Raja (`docs/mesures/v1/lizard-cs-ccn9.txt` : 0 méthode au-dessus de CCN 5 dans `SignalementsController.cs`).

---

## 3. Détail des 12 alertes résiduelles (0 Bug, 0 Vulnérabilité, 0 Majeur)

Sur les **12 alertes** restantes dans `sonar-issues-v1.json`, aucune n'est bloquante, critique ou majeure :
- **1 Mineur (2 min de dette) :** `typescript:S7773` dans `fixit-frontend/src/app/pages/detail-signalement/detail-signalement.ts` (ligne 75).
- **8 Info `CA1862` (0 min de dette) :** `.ToLower()` dans les requêtes LINQ EF Core (`SignalementService.cs` ×5, `AuthController.cs` ×2, `UtilisateursController.cs` ×1) — **volontairement conservés** car EF Core / PostgreSQL ne traduit pas `StringComparison.OrdinalIgnoreCase` de manière équivalente en SQL.
- **3 Info Roslyn (0 min de dette) :** `CA1859` (`SignalementsController.cs` L123), `CA1861` et `ASP0027` (`Program.cs` L55 et L101).

---

## 4. Reproductibilité

L'analyse peut être rejouée à l'identique via :
1. **GitHub Actions :** `CI – Build, Tests, Analyse Statique & Artefact` → `Run workflow` (`target_ref=v1-final`).
2. **Script local (`M10`) :** `SONAR_TOKEN=<votre_token> scripts/mesure-sonar.sh v1-final v1`.
3. **Tableau de bord public SonarCloud :** https://sonarcloud.io/project/overview?id=55-alt_FixIt-PostgreSQL
