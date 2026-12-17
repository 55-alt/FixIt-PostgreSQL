# Mesures DORA v0 (état zéro) : FixIt

> **Famille de métriques :** Métriques de processus (les 4 indicateurs DORA – *DevOps Research and Assessment*).  
> **Responsable :** Nour Khemissi (tâche `M4`, Phase 2 – Measure).  
> **Référence mesurée :** tag `v0-baseline` (commit `dde70f7`) et historique du dépôt d'origine (`JOURNAL_DEVELOPPEMENT.md`).  
> **Preuve brute archivée :** `docs/mesures/v0/git-log-v0.txt`.

---

## 1. Environnement et commandes exactes utilisées

Toutes les commandes ci-dessous sont rejouables depuis la racine du dépôt sur le tag `v0-baseline` :

```powershell
# 1. Historique complet des commits jusqu'au tag v0-baseline (ordre chronologique)
git log v0-baseline --format="%h | %ai | %an | %s" --reverse

# 2. Nombre total de commits à l'état zéro
git rev-list --count v0-baseline

# 3. Nombre d'auteurs et de branches/tags à l'état zéro
git shortlog -sn v0-baseline
git tag -l
```

### Données brutes observées sur `v0-baseline`

| Élément | Valeur observée |
|---|---|
| Période de développement initial (local + import GitHub) | 15/11/2026 (`InitialCreate` SQLite) → 27/11/2026 (import `FixIt-PostgreSQL`) → 05/12/2026 (fix `dde70f7` = `v0-baseline`), soit **20 jours** |
| Nombre de commits dans `v0-baseline` | **8 commits** (`a26290d` à `dde70f7`) |
| Auteurs dans `v0-baseline` | **1 seule auteure** (`Nour Khemissi`) |
| Workflow initial | 1 seule branche `main`, 0 Pull Request, 0 pipeline CI/CD, 0 déploiement automatisé |
| Commits de correctif immédiat après import initial | **1 commit (`dde70f7`)** corrigeant 2 défauts bloquants/majeurs (DTOs dupliqués bloquant `dotnet build` + relations non rechargées après `PUT`) |

---

## 2. Les 4 indicateurs DORA à l'état zéro (`v0-baseline`)

| Indicateur DORA | Valeur estimée (`v0-baseline`) | Niveau DORA (référentiel) | Méthode de calcul et preuve |
|---|---|---|---|
| **1. Fréquence de déploiement** (*Deployment Frequency*) | **1 mise en service manuelle locale** sur 20 jours (~0,05 / jour ; aucune mise en production/staging automatisée) | **Low** | Aucun script de déploiement, aucun Docker ni pipeline CD dans `v0-baseline`. L'application est lancée manuellement (`dotnet run` + `npm start`) sur le poste de développement. |
| **2. Délai de mise en production** (*Lead Time for Changes*) | **~7 jours et 15 heures (~183 h)** dans Git *(du 27/11/2026 22:57 au 05/12/2026 14:15)* ; **~12 jours** depuis le début du code local (15/11/2026) | **Medium / Low** | Calculé via `git log v0-baseline` : les 7 commits d'import du 27/11 (`a26290d`..`5dc9d67`) n'ont atteint un état réellement compilable et vérifié qu'au commit `dde70f7` le 05/12/2026 à 14h15. |
| **3. Taux de déploiements problématiques** (*Change Failure Rate*) | **100 % (1 livraison sur 1)** ayant nécessité un correctif immédiat | **Low** | La première livraison poussée sur GitHub (`5dc9d67`, 27/11) échouait à la compilation (`CS0101` : DTOs dupliqués dans `AuthDtos.cs` et `SignalementDtos.cs`) et ne rechargeait pas les commentaires après `PUT`, imposant le fix `dde70f7`. |
| **4. Temps moyen de rétablissement** (*Mean Time to Recovery – MTTR*) | **7 jours et 15 heures** (détection + correction, faute de CI) ; **~10 minutes** de correction effective une fois le bug repéré manuellement | **Low** *(détection)* / **Medium** *(correction)* | Sans pipeline CI, l'erreur de compilation de `5dc9d67` est restée invisible pendant 7,6 jours jusqu'à une vérification manuelle le 05/12/2026. Une fois vue, la correction et le push ont pris ~10 min, sans mécanisme de rollback. |

---

## 3. Interprétation et lien avec les actions de la Phase 4 (*Improve*)

1. **Absence de boucle de rétroaction automatique (cause racine principale) :** le délai de 7 jours et 15 heures avant détection d'une simple erreur de compilation C# (`CS0101`) est la démonstration directe de ce que coûte l'absence de pipeline CI (constat de l'Annexe B du contrat de qualité).
2. **Livraisons manuelles rares et risquées :** travailler en bloc sur une seule branche `main` sans tests ni conteneurisation entraîne une fréquence de déploiement quasi nulle (1 livraison) et un taux d'échec de 100 % sur la première tentative.
3. **Actions DevOps directement reliées (Phase 4 – Improve) :**
   - **Pipeline CI GitHub Actions (`I3`, Nour)** : exécute `dotnet build`, `npm run build`, les tests et SonarCloud à chaque `push` / PR → ramène la détection d'erreur de **7,6 jours à < 5 minutes**.
   - **Workflow Git + Pull Requests relues (`I1`, Takoua & tous)** : petites livraisons fréquentes sur `develop` avec relecture croisée obligatoire → réduit le *Lead Time* et le *Change Failure Rate*.
   - **Conteneurisation Docker + déploiement staging + smoke test `/health` (`I10`, `I12`, Youssef & Raja)** : permet des déploiements reproductibles fréquents et une détection immédiate des pannes en staging (baisse du *MTTR*).

---

## 4. Limites méthodologiques

- **Taille d'échantillon réduite ($n = 1$ livraison initiale) :** sur un projet étudiant avant industrialisation, il n'existe pas d'environnement de production ni de journal d'incidents automatisé. Le taux d'échec de 100 % reflète fidèlement le fait que l'unique import initial a requis un correctif, mais ne constitue pas une moyenne statistique sur des dizaines de mises en production.
- **Re-mesure prévue sur `v1-final` (Phase 5 – Control) :** les 4 mêmes indicateurs DORA seront recalculés à partir de l'historique réel des Pull Requests fusionnées, des exécutions du pipeline CI/CD GitHub Actions et des déploiements staging entre `v0-baseline` et `v1-final`, afin d'alimenter `docs/tableau-de-bord.md`.
