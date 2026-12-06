# Contribuer à FixIt

Ce document explique les règles qui empêchent la qualité de se dégrader. Un nouveau contributeur doit les comprendre en dix minutes.

## 1. Principe

FixIt est une application **sans fonctionnalité nouvelle** : on mesure, on corrige, on teste, on industrialise. Toute modification doit être reliée à une ligne du plan d'action (`docs/`) et à une métrique du contrat de qualité (`docs/contrat-qualite.md`).

## 2. Branches

| Branche | Rôle | Règle |
|---|---|---|
| `main` | Stable, référence de production | Protégée : aucun push direct, fusion par pull request avec pipeline vert et 1 relecture approuvée |
| `develop` | Intégration | Toutes les pull requests visent `develop` |
| `feature/*`, `refactor/*`, `fix/*`, `test/*`, `ci/*`, `build/*`, `infra/*`, `docs/*`, `chore/*` | Une branche par action du plan d'action | Créée depuis `develop`, supprimée après fusion |

Exemples : `refactor/maintenabilite-signalements`, `fix/securite-secrets-mdp`, `ci/pipeline-build-test-analyse`.

## 3. Messages de commit

Format : `type: description courte à l'impératif`

| Type | Usage |
|---|---|
| `feat:` | Fonctionnalité (interdit sauf outillage : le périmètre fonctionnel ne change pas) |
| `fix:` | Correction d'un défaut |
| `refactor:` | Restructuration sans changement de comportement |
| `test:` | Ajout ou modification de tests |
| `ci:` | Pipeline, workflows |
| `docs:` | Documentation, contrat de qualité, rapports de mesure |
| `chore:` | Maintenance, configuration |

Exemples :
- `refactor: découpe la méthode de création de signalement (plan d'action ligne 3)`
- `test: ajoute les tests de transition de statut`
- `docs: relève le seuil de couverture à 60 % car la baseline mesure 0 %`

Toute modification d'un seuil dans `docs/contrat-qualite.md` doit avoir sa **justification dans le message de commit**.

## 4. Pull requests

1. Mettre à jour sa branche : `git pull origin develop`.
2. Lancer les tests et l'analyse en local (voir le README).
3. Ouvrir la pull request vers `develop` avec le gabarit fourni.
4. Demander la relecture du membre désigné dans le planning des PR. Rotation : Raja relit Nour, Takoua relit Raja, Youssef relit Takoua, Nour relit Youssef. Chacun relit au moins 2 PR.
5. Une relecture utile contient au moins un commentaire argumenté (pas seulement « OK »).
6. Corriger, puis fusionner **uniquement si le pipeline est vert**.

## 5. Règles non négociables

- **Aucun secret dans le dépôt**, à aucun moment : mots de passe, clés JWT, jetons. Ils vivent dans des variables d'environnement ; `.env.example` documente les noms attendus, sans valeur réelle.
- **Aucune fonctionnalité métier nouvelle.**
- **Un commit ou une PR ne fait pas baisser une métrique du Quality Gate** : le pipeline refuse la fusion.
- **Les tests ne sont pas décoratifs** : un test vérifie un comportement réel du code.
- **L'IA est déclarée** dans `docs/IA.md` (outil, tâche, ce qui a été conservé, modifié ou rejeté).
- **Les sources sont citées** : tout pipeline, Dockerfile ou configuration repris d'une source publique est cité en commentaire dans le fichier.

## 6. Avant d'ouvrir une PR (liste de contrôle)

- [ ] La branche est à jour avec `develop`
- [ ] Les tests passent en local
- [ ] Aucun secret, aucun fichier `.env`
- [ ] La PR traite une ligne du plan d'action et cite la métrique visée
- [ ] La documentation concernée est mise à jour
- [ ] Mon usage de l'IA est consigné dans `docs/IA.md`

## 7. Lancer le projet

Voir le `README.md` : lancement en local, exécution des tests, lancement par Docker Compose, fonctionnement du pipeline et seuils du Quality Gate.
