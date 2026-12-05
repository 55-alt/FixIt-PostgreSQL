# Analyse du questionnaire de recueil – Volet Maintenabilité & Efficience (Nour – D3)

> **Source des données brutes :** `docs/questionnaire/Évaluation de FixIt, application de signalement d'incidents techniques.csv`  
> **Échantillon :** 19 répondants (16 étudiants, 2 enseignants ou administratifs, 1 ingénieur ; aisance numérique moyenne : **4,26 / 5**, dont 11 répondants à 5/5).  
> **Périmètre analysé :** items liés à la **Maintenabilité** (qualité produit, ISO/IEC 25010), à l'**Efficience** (qualité à l'utilisation) et rattachement aux actions **A1 à A7**.

---

## 1. Besoin initial exprimé sur les méthodes actuelles (question 4 & 5)

Avant d'évaluer FixIt, les répondants ont décrit les limites de leur canal actuel de signalement (e-mail : 7/19, outil de ticketing : 4/19, appel/déplacement : 3/19, aucun signalement : 3/19, messagerie instantanée : 2/19). Les principales gênes citées (réponses multiples) sont :

| Gêne signalée (méthode actuelle) | Nombre de répondants (sur 19) | Part (%) |
|---|---:|---:|
| Pas de suivi de ma demande | 11 | 58 % |
| Délai de traitement trop long | 9 | 47 % |
| Demandes perdues | 6 | 32 % |
| Je ne sais pas à qui m'adresser | 6 | 32 % |
| Pas de priorisation de l'urgence | 5 | 26 % |

Ce constat confirme l'intérêt fonctionnel de FixIt et justifie que l'application reste **rapide à utiliser (Efficience)** et **facile à faire évoluer sans régression (Maintenabilité)**.

---

## 2. Analyse des items liés à l'Efficience (Qualité à l'utilisation)

L'efficience évalue l'effort (aide requise, complexité perçue, cohérence des parcours) dépensé par l'utilisateur pour accomplir les 3 tâches guidées.

### 2.1 Effort supplémentaire et blocages sur les 3 tâches guidées (questions 6, 7 et 8)

| Tâche guidée | Réussi seul(e) | Réussi avec aide | Échec | Part nécessitant une aide ou en échec |
|---|---:|---:|---:|---:|
| Tâche 1 : Déclarer un incident | 14 (74 %) | 5 (26 %) | 0 (0 %) | **26 % (5/19)** |
| Tâche 2 : Consulter le détail et ajouter un commentaire | 11 (58 %) | 6 (32 %) | 2 (11 %) | **42 % (8/19)** |
| Tâche 3 : Retrouver son incident (filtres) et voir les notifications | 12 (63 %) | 5 (26 %) | 2 (11 %) | **37 % (7/19)** |
| **Total (57 essais = 3 tâches × 19 répondants)** | **37 (65 %)** | **16 (28 %)** | **4 (7 %)** | **35 % (20/57)** |

**Interprétation :** alors que l'échantillon est majoritairement très à l'aise avec le numérique (4,26/5), **plus d'un tiers des essais (35 %)** a nécessité une intervention externe ou s'est soldé par un échec, en particulier sur les tâches 2 et 3. Cela révèle une friction d'efficience sur la navigation entre le tableau de bord, le détail d'un signalement et le panneau des notifications.

### 2.2 Perceptions liées à la complexité, à la clarté et à l'intégration (échelles de 1 à 5)

| Item du questionnaire | Moyenne (/5) | Répartition notable | Lecture Efficience / Maintenabilité |
|---|---:|---|---|
| **COL 11** – Réactivité perçue (*« a répondu rapidement »*) | **2,53** | 7 répondants à 1/5, 7 à 3/5, 5 à 4/5 | Temps de réaction perçu insuffisant, dégradant l'efficience (lié à A2). |
| **COL 12** – Clarté des informations (*statuts, priorités*) | **2,95** | 5 répondants en désaccord (1–2/5), 8 neutres (3/5) | Marge d'amélioration sur la lisibilité des badges et libellés (lié à A3, A5). |
| **S2** – *« Application inutilement complexe »* (inversé : bas = mieux) | **2,58** | **6 répondants (32 %)** d'accord (4–5/5) | Près d'un tiers juge le parcours trop complexe par rapport au besoin. |
| **S5** – *« Fonctions bien intégrées »* (haut = mieux) | **2,95** | **8 répondants (42 %)** en désaccord (1–2/5) | Indice d'un manque de cohérence entre les vues (navigation, filtres, détail). |
| **S6** – *« Trop d'incohérences »* (bas = mieux) | **2,21** | 3 répondants (16 %) d'accord (4–5/5) | Quelques incohérences perçues entre écrans (CSS et structure dupliqués). |
| **S8** – *« Très lourde à utiliser »* (bas = mieux) | **1,84** | 14 répondants (74 %) en désaccord (1–2/5) | Point rassurant : l'outil n'est pas jugé lourd sur le fond. |
| **S10** – *« Beaucoup à apprendre avant de l'utiliser »* (bas = mieux) | **1,89** | 13 répondants (68 %) en désaccord (1–2/5) | Prise en main initiale rapide ; la friction vient surtout des tâches secondaires (2 et 3). |

---

## 3. Analyse des réponses libres (question 29) : lien direct avec la Maintenabilité (`A6`)

La question ouverte *« Quelle est la première chose à améliorer ? »* (19 réponses) fait ressortir quatre thèmes :

1. **Dette backend et maintenabilité (1 réponse explicite, profil technique) :** *« interface - refactoring backend »*. Ce retour rejoint exactement notre audit de `v0-baseline` (`SignalementsController.cs` de 650 lignes sans tests unitaires ni analyse statique) et justifie directement **l'action A6** attribuée à **Nour**.
2. **Navigation, ergonomie et design (7 réponses) :** *« PROBELEME de naviagtion »*, *« le design »*, *« Design de l'application »*, *« UI »*, *« améliorer le design ui/ux »*, *« Améliorer le temps d'attente »*. Sans ajouter de fonctionnalité, ces retours alimentent l'amélioration des libellés, des contrastes et de la cohérence CSS (`A2`, `A3`, `A5`, ainsi que la réduction de la duplication CSS en `I4` / `I7`).
3. **Sécurité (2 réponses) :** *« Sécurité (mdp meme quand je mets un simple pdp il passe ) »*, *« Sécurité des données »* (action `A1`, Youssef).
4. **Demandes de nouvelles fonctionnalités (3 réponses) :** *« ajouter dark mode »*, *« envoie de mail »*, *« version mobile plus ergonomique »*, *« historique plus détaillé des changements de statut »* → classées **hors périmètre (`A7`)** conformément à la règle *zéro fonctionnalité métier nouvelle*.

---

## 4. Rattachement complet aux actions A1 à A7

| Réf. | Constat issu du questionnaire (19 répondants) | Action retenue | Caractéristique principale | Responsable |
|---|---|---|---|---|
| **A1** | Mots de passe faibles acceptés à l'inscription (COL 29) | Renforcer la politique de mot de passe + test unitaire dédié | Sécurité | Youssef |
| **A2** | Réactivité notée 2,53/5 (COL 11) ; 11/19 jugent une page lente dès 3 s (COL 17) | Audit Lighthouse et optimisation des causes principales de lenteur | Efficacité de performance | Takoua |
| **A3** | Lisibilité notée 2,63/5 (COL 15) et usage mobile fréquent (COL 18) | Améliorer accessibilité (`aria-label`), contrastes et rendu mobile | Efficacité de performance / Efficience | Takoua |
| **A4** | 13/19 (68 %) jugent une panne importante ou bloquante (COL 16) | Ajouter l'endpoint `/health` et un smoke test post-déploiement | Fiabilité | Raja |
| **A5** | 42 % d'aides/échecs sur la tâche 2 et 37 % sur la tâche 3 ; *« problème de navigation »* | Identifier les points de blocage et clarifier libellés et messages | Efficacité / Efficience | Raja |
| **A6** | Demande explicite de *« refactoring backend »* (COL 29), 42 % jugeant les fonctions peu intégrées (S5 = 2,95/5) et 0 test à l'état zéro | **Analyser via SonarCloud (M3), identifier les points chauds (A5), refactorer `SignalementsController.cs` et la duplication (I4) avec 2 tests unitaires (I14) et un Quality Gate bloquant (C1)** | **Maintenabilité / Efficience** | **Nour** |
| **A7** | Demandes de mode sombre, e-mails SMTP, historique des statuts, app mobile dédiée | **Écarté (hors périmètre : gel fonctionnel imposé)** | — | Personne |

---

## 5. Limite méthodologique relevée pour l'Efficience

Le questionnaire initial (`v0`) n'incluait pas de chronomètre automatique en secondes pour chacune des 3 tâches : l'efficience initiale est donc objectivée à partir du **taux de tâches ayant exigé une aide ou échoué (35 %)** et des indicateurs de complexité/intégration (**S2 = 2,58/5**, **S5 = 2,95/5**, **COL 12 = 2,95/5**). Lors de la re-mesure sur l'environnement de **staging** (phase Control `C6`), le protocole conservera exactement ces mêmes indicateurs et pourra y ajouter un chronométrage simple par tâche.
