# Calcul du score SUS (état initial v0)

**Source :** `Évaluation_de_FixIt__application_de_signalement_d_incidents_techniques.csv` (19 répondants, export brut, aucune donnée personnelle : pas de nom ni d'e-mail, seul l'horodateur figure).

**Méthode (échelle SUS standard)**
- Questions impaires (S1, S3, S5, S7, S9) : contribution = réponse − 1
- Questions paires (S2, S4, S6, S8, S10) : contribution = 5 − réponse
- Somme des 10 contributions × 2,5 = score du répondant (0 à 100)
- Score SUS global = moyenne des 19 scores

Colonnes : S1..S10 = réponses brutes (1 à 5) ; c1..c10 = contributions ; Somme ; SUS du répondant.

| Rép. | S1 | S2 | S3 | S4 | S5 | S6 | S7 | S8 | S9 | S10 | c1 | c2 | c3 | c4 | c5 | c6 | c7 | c8 | c9 | c10 | Somme | SUS |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| R1 | 3 | 4 | 2 | 5 | 2 | 1 | 4 | 2 | 5 | 1 | 2 | 1 | 1 | 0 | 1 | 4 | 3 | 3 | 4 | 4 | 23 | 57.5 |
| R2 | 2 | 3 | 1 | 3 | 2 | 2 | 2 | 3 | 2 | 5 | 1 | 2 | 0 | 2 | 1 | 3 | 1 | 2 | 1 | 0 | 13 | 32.5 |
| R3 | 2 | 5 | 2 | 4 | 2 | 4 | 2 | 4 | 2 | 4 | 1 | 0 | 1 | 1 | 1 | 1 | 1 | 1 | 1 | 1 | 9 | 22.5 |
| R4 | 4 | 4 | 3 | 4 | 3 | 3 | 3 | 4 | 4 | 3 | 3 | 1 | 2 | 1 | 2 | 2 | 2 | 1 | 3 | 2 | 19 | 47.5 |
| R5 | 5 | 1 | 5 | 1 | 5 | 1 | 5 | 1 | 5 | 1 | 4 | 4 | 4 | 4 | 4 | 4 | 4 | 4 | 4 | 4 | 40 | 100 |
| R6 | 3 | 2 | 2 | 3 | 1 | 2 | 2 | 1 | 2 | 1 | 2 | 3 | 1 | 2 | 0 | 3 | 1 | 4 | 1 | 4 | 21 | 52.5 |
| R7 | 1 | 3 | 1 | 1 | 1 | 2 | 1 | 1 | 1 | 1 | 0 | 2 | 0 | 4 | 0 | 3 | 0 | 4 | 0 | 4 | 17 | 42.5 |
| R8 | 4 | 1 | 5 | 1 | 2 | 5 | 5 | 2 | 4 | 1 | 3 | 4 | 4 | 4 | 1 | 0 | 4 | 3 | 3 | 4 | 30 | 75 |
| R9 | 2 | 3 | 2 | 4 | 3 | 2 | 3 | 1 | 3 | 2 | 1 | 2 | 1 | 1 | 2 | 3 | 2 | 4 | 2 | 3 | 21 | 52.5 |
| R10 | 3 | 4 | 4 | 1 | 4 | 1 | 5 | 1 | 3 | 1 | 2 | 1 | 3 | 4 | 3 | 4 | 4 | 4 | 2 | 4 | 31 | 77.5 |
| R11 | 3 | 2 | 2 | 1 | 4 | 4 | 2 | 3 | 2 | 3 | 2 | 3 | 1 | 4 | 3 | 1 | 1 | 2 | 1 | 2 | 20 | 50 |
| R12 | 1 | 1 | 1 | 2 | 2 | 2 | 2 | 2 | 3 | 3 | 0 | 4 | 0 | 3 | 1 | 3 | 1 | 3 | 2 | 2 | 19 | 47.5 |
| R13 | 4 | 2 | 4 | 3 | 4 | 2 | 4 | 2 | 4 | 3 | 3 | 3 | 3 | 2 | 3 | 3 | 3 | 3 | 3 | 2 | 28 | 70 |
| R14 | 3 | 1 | 4 | 1 | 3 | 1 | 4 | 1 | 2 | 1 | 2 | 4 | 3 | 4 | 2 | 4 | 3 | 4 | 1 | 4 | 31 | 77.5 |
| R15 | 3 | 3 | 3 | 5 | 5 | 2 | 4 | 1 | 4 | 1 | 2 | 2 | 2 | 0 | 4 | 3 | 3 | 4 | 3 | 4 | 27 | 67.5 |
| R16 | 2 | 1 | 4 | 1 | 2 | 3 | 4 | 3 | 2 | 1 | 1 | 4 | 3 | 4 | 1 | 2 | 3 | 2 | 1 | 4 | 25 | 62.5 |
| R17 | 3 | 4 | 5 | 1 | 4 | 2 | 4 | 1 | 3 | 1 | 2 | 1 | 4 | 4 | 3 | 3 | 3 | 4 | 2 | 4 | 30 | 75 |
| R18 | 2 | 1 | 3 | 1 | 3 | 1 | 3 | 1 | 1 | 1 | 1 | 4 | 2 | 4 | 2 | 4 | 2 | 4 | 0 | 4 | 27 | 67.5 |
| R19 | 4 | 4 | 4 | 2 | 4 | 2 | 3 | 1 | 4 | 2 | 3 | 1 | 3 | 3 | 3 | 3 | 2 | 4 | 3 | 3 | 28 | 70 |

## Résultat

**Score SUS moyen = 60.39 / 100 (arrondi : 60.4)** — cohérent avec la valeur de la fiche de cadrage (60,4).

Lecture : 68 est la moyenne de référence du SUS ; 60,4 se situe sous cette moyenne (utilisabilité jugée « passable », à améliorer).
