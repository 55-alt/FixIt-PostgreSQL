# Analyse du questionnaire (D3) : performance et satisfaction (Takoua)

> Données : export CSV des 19 réponses (`docs/questionnaire/`). Méthode du SUS : `docs/questionnaire/calcul-sus.md`. Périmètre : Efficacité de performance (produit) et Satisfaction (qualité à l'utilisation).

## 1. Résultats

| Item | Résultat |
|---|---|
| « L'application a répondu rapidement » (1 à 5) | Moyenne **2,53** ; 1 : 7 répondants, 3 : 7, 4 : 5 ; aucune réponse 2 ni 5 |
| Page jugée trop lente à partir de… | 1 s : 3 · 3 s : 8 · 5 s : 6 · 10 s : 2 ; médiane **3 s** ; 11 répondants sur 19 à 3 s ou moins |
| Appareils utilisés | PC : 13 · smartphone : 11 (réponses multiples) |
| Lisibilité de l'interface (1 à 5) | Moyenne **2,63** |
| Score SUS | Moyenne **60,4** ; médiane 62,5 ; 61,6 en excluant 2 réponses douteuses ; repère usuel : 68 |
| Première amélioration demandée | Design / interface : 7 · version mobile : 1 · temps d'attente : 1 · navigation : 1 |
| Erreur rencontrée | 2 répondants sur 19 ; l'un signale une page trop chargée |

## 2. Lecture

1. **La vitesse est le défaut le plus mesurable.** Seuls 5 répondants sur 19 (26 %) la jugent bonne, et la moitié tolère au plus 3 secondes. D'où les seuils LCP ≤ 2,5 s et Performance Lighthouse ≥ 80.
2. **Le mobile compte.** 11 répondants sur 19 utiliseraient un smartphone : Lighthouse est exécuté en profil mobile.
3. **Le SUS de 60,4 est sous le repère de 68.** Une cible de 68 est réaliste sans refonte ; 75 ne l'est pas dans un périmètre gelé.
4. **Les demandes de « design » sont vagues.** Elles sont traduites en critères mesurables (accessibilité ≥ 90, lisibilité, libellés, rendu mobile). Le mode sombre est une fonctionnalité nouvelle : hors périmètre (action A7).

## 3. Limites

- Échantillon de 19 personnes, essentiellement des étudiants, dont 11 déclarent une aisance numérique maximale : les résultats ne se généralisent pas.
- Deux réponses sont douteuses (texte libre inexploitable ; échelles toutes à 1 accompagnées de « très satisfaite »).
- L'échelle des affirmations doit être confirmée sur le formulaire (1 = pas du tout d'accord, 5 = tout à fait d'accord).
- L'environnement du test initial (local) est la référence de l'état zéro.

## 4. Actions rattachées

| Action | Constat | Lien avec le contrat |
|---|---|---|
| A2 | Vitesse notée 2,53 ; tolérance médiane de 3 s | Lighthouse Performance ≥ 80, LCP ≤ 2,5 s (section 3.4) |
| A3 | 11 / 19 sur smartphone ; lisibilité 2,63 | Lighthouse Accessibilité ≥ 90 ; lisibilité ≥ 3,30 (sections 3.4 et 4.3) |
| A7 | Mode sombre, version mobile dédiée | Hors périmètre |
