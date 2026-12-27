# Mesures DORA `v1-final` : FixIt

> **Famille de métriques :** Métriques de processus (les 4 indicateurs DORA – *DevOps Research and Assessment*).  
> **Responsable :** Nour Khemissi (tâche `C5`, Phase 5 – Control).  
> **Période mesurée :** du tag `v0-baseline` (`dde70f7`, 05/12/2026 14:15) au tag `v1-final` (`a22b4db`, 27/12/2026 01:06), soit **21,5 jours**.  
> **Référence de comparaison :** `docs/mesures/v0/dora-v0.md`.

---

## 1. Commandes reproductibles et données brutes (`v0-baseline..v1-final`)

```powershell
git rev-list --count v0-baseline..v1-final
git log --merges --oneline v0-baseline..v1-final | Select-String "Merge pull request"
git shortlog -sn v0-baseline..v1-final
```

| Donnée brute Git & CI/CD | `v0-baseline` | `v1-final` (05/12 → 27/12/2026) |
| :--- | :---: | :---: |
| Nombre de commits sur la période | 8 commits (sur 20 j) | **158 commits** (sur 21,5 j) |
| Nombre de contributeurs actifs | 1 (Nour seule) | **4 membres** (Nour, Takoua, Raja, Youssef) |
| Pull Requests fusionnées dans `develop` | **0 PR** | **49 PR fusionnées** *(~2,3 PR / jour)* |
| Exécutions automatisées du pipeline CI (`ci.yml`) | **0** | **125 exécutions** (`#1` à `#125`) |
| Pipelines automatisés actifs | Aucun | **3 workflows** (`ci.yml`, `cd.yml`, `security.yml`) + **Branch Protection** (`develop` & `main`) |

---

## 2. Comparatif des 4 indicateurs DORA (`v0-baseline` → `v1-final`)

| Indicateur DORA | État initial (`v0-baseline`) | État final (`v1-final`) | Niveau DORA | Preuve vérifiée |
| :--- | :--- | :--- | :---: | :--- |
| **1. Fréquence de déploiement / d'intégration** (*Deployment Frequency*) | 1 lancement manuel local sur 20 j (~0,05 / j) — *Low* | **49 PR intégrées** sur 21,5 j (**~2,3 / jour**) + pipeline **CD staging automatisé** (`cd.yml`, `I12`) | **High / Elite** | Historique Git `v0-baseline..v1-final` + `.github/workflows/cd.yml` (PR #38) + `scripts/deploy.sh` |
| **2. Délai de mise en production / détection** (*Lead Time for Changes*) | **7 jours 15 heures** (~183 h) avant détection d'erreur — *Low* | **~3 minutes** de validation complète CI (`#125` : **2 min 53 s**) ; PR fusionnées le jour même | **Elite** | GitHub Actions `ci.yml` (Build + 133 tests + SonarCloud + Lighthouse + Sécurité) |
| **3. Taux d'échec des changements** (*Change Failure Rate*) | **100 %** (1 livraison / 1 cassée à la compilation `CS0101`) — *Low* | **~4 %** d'incidents post-merge sur `develop` (1 revert accidentel PR #24 restauré par PR #25 ; 1 ajustement CI PR #36) — **0 régression applicative** bloquée par les 4 checks `Required` | **Elite** | 133/133 tests verts, Branch Protection (`C1`, PR #32) + seuils bloquants `C2`/`C3`/`I9` |
| **4. Temps moyen de rétablissement** (*Mean Time to Recovery – MTTR*) | **7 jours 15 heures** (détection manuelle) + aucun rollback — *Low* | **~15 à 30 minutes** *(incident PR #24 détecté et restauré par PR #25 en ~30 min)* + script de rollback automatisé (`scripts/infra/rollback-staging.sh`) + smoke test `/health` (`I6`/`I12`) | **Elite** | PR #24 → PR #25 (restauration intégrale de 94 fichiers) + `docs/infra-i13.md` + `GET /health` |

---

## 3. Analyse et limites méthodologiques

- **Gain majeur mesuré :** la mise en place du pipeline CI (`I3`, Nour) dès la Phase 2 puis du Quality Gate bloquant (`C1`, Nour), des seuils de couverture (`C2`, Raja), des contrôles sécurité (`I9`, Youssef) et de Lighthouse (`C3`, Takoua) a supprimé les livraisons monolithiques non vérifiées : chaque modification passe désormais un contrôle complet en **moins de 3 minutes** au lieu de 7 jours et 15 heures.
- **Honnêteté sur les limites :** sur un projet académique de 3 semaines sans trafic de production continu, la *fréquence de déploiement* reflète principalement le rythme d'intégration continue sur `develop` (49 PR vérifiées) complété par l'automatisation CD staging (`cd.yml`). Le *Change Failure Rate* et le *MTTR* sont mesurés sur l'historique réel des incidents Git/CI observés durant le sprint, y compris l'incident réel de la PR #24 qui a permis de tester concrètement la rapidité de restauration.
