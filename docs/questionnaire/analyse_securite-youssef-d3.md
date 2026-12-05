# Analyse du questionnaire de recueil – Volet Sécurité et Liberté vis-à-vis du risque (Youssef – D3)

> **Source :** `docs/questionnaire/Évaluation de FixIt, application de signalement d'incidents techniques.csv` (19 répondants).

## 1. Ce que disent les répondants

| Item | Résultat (n = 19) |
|---|---|
| « Première chose à améliorer » (réponse libre) | **2 répondants (10,5 %)** citent la sécurité : « Sécurité des données » et « Sécurité (mdp : même un simple mot de passe passe) » |
| Confiance dans l'enregistrement des informations (échelle 1 à 4) | Moyenne **2,68** ; **9 répondants (47 %)** à 1 ou 2 |
| S9 (SUS) : confiance en utilisant l'application (1 à 5) | Moyenne **2,95** ; 7 répondants à 4 ou 5 |
| Erreur ou comportement inattendu | 2 « Oui » sur 19, aucun lié à la sécurité |

## 2. Analyse

**Constat.** Un répondant a constaté qu'un mot de passe simple est accepté, et 2 sur 19 placent la sécurité en première amélioration. Près d'un répondant sur deux (47 %) n'est pas rassuré sur l'enregistrement de ses informations.

**Conséquence.** Le signal le plus net est le mot de passe faible : il est précis, testable et corrigeable sans nouvelle fonctionnalité (**A1**). Le manque de confiance est plus diffus (il touche aussi la fiabilité et la clarté de l'interface) : il alimente la qualité à l'utilisation « Liberté vis-à-vis du risque » mais ne prouve pas une faille.

## 3. Rattachement aux actions

| Réf. | Lien avec la Sécurité | Responsable |
|---|---|---|
| **A1** | Direct : mot de passe faible accepté, 2/19 citent la sécurité. Politique de mot de passe et test dédié | Youssef |
| A4 | Point de vigilance (pas un constat) : l'endpoint `/health` ne doit exposer aucune donnée sensible | Raja |
| A5 | Point de vigilance (pas un constat) : les messages d'erreur ne doivent pas révéler de détail interne | Raja |
| A6 | Point de vigilance (pas un constat) : les contrôles d'autorisation doivent être conservés après refactoring | Nour |
| A7 | La demande d'« envoi de mail » est une fonctionnalité nouvelle : hors périmètre | Personne |

Les autres actions de sécurité (secrets en variables d'environnement, Gitleaks, audit des dépendances, Trivy) viennent de l'audit de l'état zéro et du sujet (§ 4.7), pas du questionnaire.

## 4. Limites

Échantillon réduit et à l'aise avec le numérique (11/19 à 5/5). Un seul répondant décrit le mot de passe faible : à confirmer par un test reproductible (A1). La question de confiance porte sur l'enregistrement des données, pas sur la sécurité au sens ISO 25010.
