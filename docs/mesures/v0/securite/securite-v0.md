# Mesures de sécurité v0 (état zéro) : FixIt

> **Famille de métriques :** qualité du code source (ISO 5055 : sécurité) et caractéristique ISO/IEC 25010 **Sécurité**.
> **Responsable :** Youssef (tâche `M8`, Phase 2 – Measure).
> **Référence mesurée :** tag `v0-baseline` (commit `dde70f7e97d6e8326bf6af3446cb759ecd88380c`), copie de référence `C:\work\fixit-v0`.
> **Date des mesures :** 7 décembre 2026.
> **Preuves brutes :** `docs/mesures/v0/securite/`.
> **Règles Gitleaks du projet :** `scripts/mesure-securite/gitleaks.toml`.

## En bref

- Les dépendances utilisées en production n'ont **aucune faille connue**. Les 20 failles npm sont toutes dans des outils de développement.
- Le vrai problème est la **gestion des secrets** : des mots de passe et une clé sont écrits en clair dans le code et la documentation.
- Les outils par défaut ne les voient pas (0 détection) ; seules les règles ajoutées par le projet les trouvent (6 détections).
- Le mot de passe accepté à l'inscription n'a qu'une règle : 6 caractères minimum.

---

## 1. Environnement et commandes

| Élément | Valeur |
|---|---|
| Système | Windows, PowerShell |
| Gitleaks (détecteur de secrets) | 8.30.1 |
| .NET SDK | 10.0.404 |
| Node / npm | v22.22.0 / 10.9.4 |
| Docker Desktop | Docker 29.10.1 |
| Trivy (scanner de failles) | série 0.77, image identifiée par son empreinte `sha256:6c905f47039ccead7e05e9c452b9a880e02d5a410d7eb6b70fa71fd9f7f54a36` |
| Semgrep (analyse du code) | 1.187.0, image identifiée par son empreinte `sha256:0c8dfa7aa1ca8c50233ec9110e8cd88d139dedd603d56507493f74c6f4b3e062` |

### Pourquoi Trivy et Semgrep passent par Docker

Gitleaks, `dotnet` et `npm` sont lancés directement sur le poste. Trivy et Semgrep sont lancés dans une image Docker, pour trois raisons :

- **Même version pour tout le monde.** L'empreinte `sha256` fixe la version exacte de l'outil. Sans elle, une mise à jour peut changer les résultats et la mesure ne serait plus rejouable.
- **Pas d'installation sur le poste.** Trivy pourrait être installé directement, mais Docker évite que chaque membre de l'équipe installe et mette à jour l'outil. Semgrep, lui, s'installe mal sous Windows.
- **Préparation de M9.** Le service `docker compose run analyse` doit rejouer les mesures sur un poste vierge : des outils déjà dans des images Docker s'y intègrent directement.

Le seul prérequis est donc Docker Desktop démarré avant de lancer les commandes 6 et 7.

Les commandes se lancent depuis la racine du dépôt `FixIt-PostgreSQL`.

```powershell
# 1. Failles des paquets .NET, y compris les paquets indirects
dotnet list "C:\work\fixit-v0\FixIt.API\FixIt.API.csproj" package --vulnerable --include-transitive

# 2. Failles des paquets npm utilisés en production
npm --prefix "C:\work\fixit-v0\fixit-frontend" audit --omit=dev

# 3. Failles de tous les paquets npm (seuil du contrat)
npm --prefix "C:\work\fixit-v0\fixit-frontend" audit --audit-level=high

# 4. Secrets, règles par défaut de Gitleaks (commande du contrat)
gitleaks detect --source "C:\work\fixit-v0" --log-opts="--all" --redact --report-format json --report-path docs\mesures\v0\securite\gitleaks-v0.json

# 5. Secrets, règles du projet, limité au tag v0-baseline
#    Ce rapport brut reste hors du dépôt et hors OneDrive (il contient des noms d'auteurs) : ne jamais le commiter.
gitleaks detect --source "C:\work\fixit-v0" --config scripts\mesure-securite\gitleaks.toml --log-opts="v0-baseline" --redact --report-format json --report-path C:\work\preuves\gitleaks-regles-fixit-v0.json

# 5 bis. Version nettoyée du rapport, sans valeur ni auteur : c'est elle qui est versionnée
(Get-Content C:\work\preuves\gitleaks-regles-fixit-v0.json -Raw -Encoding UTF8 | ConvertFrom-Json) | Select-Object RuleID, Description, StartLine, EndLine, StartColumn, EndColumn, File, Commit, Entropy, Fingerprint | ConvertTo-Json | Out-File -Encoding utf8 docs\mesures\v0\securite\gitleaks-regles-fixit-v0-redacted.json

# 6. Trivy : failles dans les fichiers du projet (commande du contrat)
docker run --rm -v "C:\work\fixit-v0:/src" -v "${PWD}\docs\mesures\v0\securite:/results" aquasec/trivy@sha256:6c905f47039ccead7e05e9c452b9a880e02d5a410d7eb6b70fa71fd9f7f54a36 fs --no-progress --output /results/trivy-fs-v0.txt /src

# 7. Semgrep : failles dans le code (règles OWASP Top Ten)
docker run --rm --volume "C:\work\fixit-v0:/src" --volume "${PWD}\docs\mesures\v0\securite:/results" semgrep/semgrep@sha256:0c8dfa7aa1ca8c50233ec9110e8cd88d139dedd603d56507493f74c6f4b3e062 semgrep scan --config p/owasp-top-ten --metrics=off --json --output /results/semgrep-owasp-top-ten-v0.json /src
```

---

## 2. Résultats à l'état zéro (`v0-baseline`)

| # | Sous-caractéristique ISO 25010 | Mesure (outil) | Résultat v0 | Seuil du contrat | Preuve |
|---|---|---|---|---|---|
| 1 | Confidentialité | Paquets .NET vulnérables (`dotnet list package`) | **0 faille** | 0 | `dotnet-vulnerable-v0.txt` |
| 2 | Confidentialité | Paquets npm de production (`npm audit --omit=dev`) | **0 faille** | 0 | `npm-audit-prod-v0.txt` |
| 3 | Confidentialité | Tous les paquets npm (`npm audit --audit-level=high`) | **20 failles** : 15 modérées, 4 hautes, 1 critique (5 au-dessus du seuil) | 0 critique ou haute | `npm-audit-v0.txt` |
| 4 | Confidentialité | Secrets, Gitleaks règles par défaut | **0 détection** | 0 | `gitleaks-v0.json` |
| 5 | Confidentialité | Secrets, Gitleaks règles du projet | **6 détections** | 0 | `gitleaks-regles-fixit-v0-redacted.json` |
| 6 | Confidentialité | Failles de l'image Docker (Trivy) | **Pas d'image** (aucun Dockerfile). `trivy fs` : 0 faille dans `fixit-frontend/package-lock.json`, le seul fichier de dépendances qu'il lit | 0 (avec correctif disponible) | `trivy-fs-v0.txt` |
| 7 | Authenticité | Mots de passe faibles refusés à l'inscription | **Non respecté** : la seule règle est `MinLength(6)` (lecture du code, voir section 4) | 100 % refusés | lignes 16 et 63 de `FixIt.API/DTOs/AuthDtos.cs` |
| 8 | Intégrité | Failles de code, Semgrep `p/owasp-top-ten` | **0 finding**, 0 erreur, 78 fichiers analysés (dont 5 fichiers générés de `FixIt.API/obj/`) | 0 finding bloquant | `semgrep-owasp-top-ten-v0.json` |
| 9 | Intégrité | Note de sécurité et *Security Hotspots* (SonarCloud) | **Note C** : 1 vulnérabilité (mot de passe écrit en dur dans `appsettings.json`, ligne 3) ; 0 *Security Hotspot* | Note A | `docs/mesures/v0/sonarqube-iso5055-v0.md` (mesure M3, Nour) |

---

## 3. Détail des 6 détections de secrets (règles du projet)

Aucune valeur n'est reproduite. Le rapport versionné ne contient ni valeur, ni extrait de ligne, ni auteur, ni e-mail.

Une détection est un indice donné par un outil, pas la preuve qu'une valeur est réelle. La colonne « Nature » est une lecture à partir des positions dans le rapport et du contrat de qualité, jamais à partir des valeurs.

| # | Règle | Fichier | Ligne | Commit | Nature | Action prévue |
|---|---|---|---|---|---|---|
| 1 | Mot de passe dans une chaîne de connexion | `FixIt.API/appsettings.json` | 3 | `91a9725` | Mot de passe de la base de données | `I8` : variable d'environnement |
| 2 | Mot de passe dans une chaîne de connexion | `FixIt.API/Program.cs` | 13 | `1f4654e` | Même mot de passe, valeur de secours dans le code | `I8` : variable d'environnement |
| 3 | Secret de secours écrit après `??` | `FixIt.API/Program.cs` | 13 | `1f4654e` | Probablement la chaîne de connexion de secours : même ligne que la détection 2 (à confirmer en relisant le code) | `I8` : variable d'environnement |
| 4 | Mot de passe dans une chaîne de connexion | `README.md` | 113 | `5dc9d67` | Même mot de passe, dans la documentation | `I8` : exemple neutre |
| 5 | Secret de secours écrit après `??` | `FixIt.API/Services/AuthService.cs` | 20 | `1d7ec7a` | Valeur de secours de la clé qui signe les jetons de connexion (voir le contrat, annexe sur les secrets) | `I8` : nouvelle clé hors dépôt |
| 6 | Mot de passe dans une chaîne de connexion | `JOURNAL_DEVELOPPEMENT.md` | 477 | `5dc9d67` | Mot de passe dans la documentation, probablement une valeur différente des autres : à qualifier | `I8` : exemple neutre |

Ces 6 détections représentent environ **3 valeurs différentes** : le mot de passe de la base (détections 1, 2, 4 et probablement 3), une autre valeur dans le journal de développement (6) et la clé des jetons (5).

Les 4 commits concernés (`91a9725`, `1f4654e`, `5dc9d67`, `1d7ec7a`) font tous partie de `v0-baseline` (vérifié avec `git merge-base --is-ancestor`). Par prudence, chaque valeur sera changée ou retirée en `I8`, sans chercher à prouver si elle était réelle.

---

## 4. Lecture et interprétation

1. **Les dépendances de production sont saines.** .NET et npm production donnent 0 faille. `trivy fs` ne lit que le fichier de dépendances npm et y trouve 0 faille : il ne regarde pas le projet .NET, déjà couvert par `dotnet list` (ligne 1).
2. **Les 20 failles npm sont dans les outils de développement** (Angular CLI, Karma, tar...) : l'audit de production n'en trouve aucune, donc elles ne sont pas livrées avec l'application. Le seuil du contrat (0 critique ou haute) n'est tout de même pas atteint sur l'audit complet : 1 critique (`cross-spawn`) et 4 hautes. Le rapport annonce un correctif simple pour `cross-spawn`, `engine.io`, `tar` et `ws`, à tester sur une branche en `I9`. Les 15 failles modérées demandent `npm audit fix --force`, qui change de version majeure d'Angular CLI : cette commande **n'est pas utilisée**.
3. **Le défaut principal est la gestion des secrets.** Les règles par défaut de Gitleaks ne trouvent rien (0), alors que les règles du projet en trouvent 6. SonarCloud (mesure M3, Nour) n'en signale qu'une : le mot de passe de `appsettings.json` ligne 3. Si la valeur de `AuthService.cs` ligne 20 sert bien de clé, quiconque la connaît peut fabriquer un faux jeton de connexion.
4. **Semgrep ne trouve rien, et SonarCloud presque rien, alors que des secrets sont écrits en clair.** Une analyse du code seule ne suffit donc pas : il faut aussi une recherche de secrets avec des règles adaptées au projet (Gitleaks, prévu en `I9`).
5. **La politique de mot de passe est trop faible.** Le code n'exige que 6 caractères, sans autre règle : `123456` est accepté. Le stockage du mot de passe est correct (haché avec un sel). Cette mesure vient de la lecture du code ; le test xUnit de `I14` la rendra automatique.
6. **Périmètre à fixer pour le tableau de bord.** La ligne « Vulnérabilités critiques » vaut 0 en production et 1 sur l'audit complet : le périmètre retenu sera écrit dans `docs/tableau-de-bord.md`.

---

## 5. Actions liées (Phase 4 – Improve)

| Défaut constaté | Métrique témoin | Action | Responsable |
|---|---|---|---|
| Secrets et mots de passe en dur dans le code et la documentation | Gitleaks, règles du projet : 6 détections | `I8` : secrets en variables d'environnement, `.env.example` | Youssef |
| Mot de passe trivial accepté | Validation limitée à `MinLength(6)` | `I8` : politique de mot de passe + test xUnit (`I14`) | Youssef |
| Aucun contrôle de sécurité automatisé | Aucun contrôle dans le pipeline | `I9` : Gitleaks, audit NuGet et npm, Trivy de l'image | Youssef |
| Failles des outils de développement | `npm audit` : 1 critique, 4 hautes | `I9` : audit npm suivi dans le pipeline ; test de `npm audit fix` (sans `--force`) sur une branche dédiée | Youssef |

---

## 6. Limites

- Un résultat à 0 ne prouve pas l'absence de faille : ces outils lisent le code sans l'exécuter. Ils ne remplacent ni les tests, ni la revue des accès, ni un test d'intrusion.
- Les secrets détectés restent dans l'historique Git du tag `v0-baseline`, qui ne doit jamais être réécrit. Les retirer plus tard ne les efface pas : il faut changer les valeurs.
- **Écart avec le contrat.** Le contrat demande `--log-opts="--all"` avec un seuil de 0. Cette option lit aussi les commits postérieurs à la baseline et retrouvera toujours les 6 détections figées de `v0-baseline`. La mesure officielle de l'état zéro est donc celle limitée à `v0-baseline`. La formulation du seuil pour la re-mesure sur `v1-final` reste à fixer avec l'équipe.
- Les règles du projet (`Password=` suivi d'au moins 3 caractères) peuvent aussi détecter des exemples dans la documentation : ces cas seront traités par une exception dans `gitleaks.toml` lors de l'intégration au pipeline (`I9`).
- **Semgrep.** Les 78 fichiers analysés comprennent 5 fichiers générés de `FixIt.API/obj/` (un avertissement Git a probablement empêché l'outil de lister uniquement les fichiers suivis). Le résultat reste valable : ce sont des fichiers de configuration. De plus, Semgrep a tourné dans sa version gratuite, qui analyse chaque fichier isolément : elle repère moins de problèmes que la version payante. La re-mesure extraira la référence avec `git archive` pour éviter ces fichiers.
- **Trivy.** Il ne lit que le fichier de dépendances npm (pas le projet .NET) et ignore les dépendances de développement : les 20 failles npm de développement ne sont donc couvertes que par `npm audit`.
- Re-mesure prévue sur `v1-final` (Phase 5 – Control), avec les mêmes outils et les mêmes paramètres, pour `docs/tableau-de-bord.md`.