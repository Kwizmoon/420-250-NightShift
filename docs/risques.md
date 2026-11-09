# Registre des risques - Night Shift

Échelles : P et I de 1 à 3. Criticité = P X I
(1-2 faible, 3-4 moyenne, 6-9 élevée). Revu à chaque sprint planning.

## Synthèse (de la criticité la plus haute à la plus basse)

| ID | Risque | Criticité | Responsable |
|----|--------|-----------|-------------|

## R1 - Conflits de conception sur l'interface d'inventaire

- **Risque :** Parce que l'inventaire de stockage d'objets (BF-04 de Bao) et la sélection d'items de défense (BF-10 de Mohamed) sont développés en parallèle, il est possible que la conception de l'interface du BF-10 soit bloquée si le BF-04 prend du retard, ce qui retarderait la finalisation d'un BF important.
- **BF touchés :** BF-04, BF-10
- **Catégorie :** Exigences
- **P =** 2 : L'équipe développe en parallèle l'inventaire de stockage (BF-04) et les items de défense (BF-10), créant un risque de désaccord sur l'interface (signe présent). · **I =** 2 : Un jour de retravail sur le design de l'UI pour un BF Important. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Mettre en place un contrat d'interface (Inventory) unifié pour valider des wireframes de l'UI en commun avant le codage effectif.
- **Déclencheur :** Désaccord persistant sur l'agencement visuel de l'inventaire et des items de défense lors de la revue de conception.
- **Contigence :** Utiliser un affichage séparé en deux menus distincts si l'intégration conjointe prend trop de retard.
- **Responsable :** Bao et Mohamed
- **Statut :** Ouvert

## R2 - Bug de collision et safe spots des cachettes

- **Risque :** Parce que le système de cachettes (BF-03 de Bao) et l'intelligence artificielle de l'ennemi (BF-16 d'Ezunu) n'ont pas de protocole de test de visibilité croisé, il est possible que la mise en place des cachettes soit bloquée ou buggée si l'IA de poursuite subit des retards, ce qui compromettrait un BF essentiel.
- **BF touchés :** BF-03, BF-16
- **Catégorie :** Technique/Exigences
- **P =** 3 : Le système de cachettes (BF-03) et l'IA de l'ennemi sont codés sans protocole de test de visibilité croisé (signe présent).· **I =** : 2 Deux jours de travail perdus à corriger des bugs de collision et des safe spots sur un BF Essentiel. Criticité 6, élevée.· **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Établir un protocole de test de visibilité croisé (line-of-sight) et valider l'interaction cachette/IA en binôme avant l'intégration finale.
- **Déclencheur :** Un ennemi continue d'attaquer ou traverse le décor lorsque le joueur est caché dans l'armoire ou sous le lit lors des playtests.
- **Contigence :** Retirer temporairement les cachettes complexes sous les lits pour ne garder que les armoires avec une animation de transition sécurisée.
- **Responsable :** Bao
- - **Statut :** Ouvert

## R3 - Détection de vision de la grand-mère

- **Risque :** Parce que BF-16 (la grand-mère voit et poursuit le joueur) dépend d'une détection par champ de vision et une poursuite qu’aucun membre de l’équipe n’a encore essayées, il est possible que la grand-mère reste bloquée dans les murs ou le décor de la maison, ce qui retirerait un BF Essentiel du jeu, car l'ennemi a pour but d'éliminer le joueur au final.
- **BF touchés :** BF-16
- **Catégorie :** Technique
- **P =** 3 : la détection par champ de vision et la poursuite n’ont jamais été essayées dans l’équipe et le prototype n’existe pas encore, donc la situation actuelle pourrait provoquer le blocage. · **I =** 2 : BF-16 est un BF essentiel, il doit être fait. · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Le prototype de la poursuite du joueur (la grand-mère suit le joueur dans une scène de test) est commité sur une branche du dépôt au plus tard le 16 novembre. Le résultat du test est noté dans l’issue de R1.
- **Déclencheur :** Dans le prototype, la grand-mère reste bloquée contre un mur ou un objet du décor pendant plus de 5 secondes alors que l’ennemi voit le joueur, ou le prototype ne fonctionne toujours pas le 16 novembre.
- **Contigence :**  À la place, remplacer la poursuite libre par un déplacement de la grand-mère entre des points de passage fixes placés dans la maison( un gameObject qui est placé dans la cuisine, comme point de passage pour l'ennemi). On pourra garder cette nouvelle version si le prototype subit ces déclencheurs.
- **Responsable :** Ezunu Kpalete
- **Statut :** En cours

## R4 - Conflits sur l'ennemie IA versus fin des tâches

- **Risque :** Parce que BF-20 (apparition de l’ennemi à la fin des tâches) dépend de BF-05 (liste des tâches de Bao Tran), il est possible que BF-20 soit bloqué ou n’apparaisse pas, car BF-05 n’a pas été codé comme il faut ou été terminé, ce qui peut déranger le déclenchement de la poursuite.
- **BF touchés :** BF-20, BF-05 (avec Bao)
- **Catégorie :** Planification
- **P =** 3 : BF-20 dépend de BF-05 et l’avancement de BF-05 n’est pas encore connu ou terminé. · **I =** 2 : BF-20 et BF-05 sont des BF essentiels aussi à faire, donc BF-05 est doit être fait. · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Établir un horaire de suivi pour l'avancement du code de Bao Tran et faire des commits réguliers au fur et à mesure que les tâches sont faites.
- **Déclencheur :** La poursuite ne se lance pas quand toutes les tâches sont finies, ou un bug bloque la connexion entre les deux scripts.
- **Contigence :** Activer la poursuite avec un bouton de test pour pouvoir tester et régler le comportement de la grand-mère sans fixer le bug.
- **Responsable :** Ezunu et Bao
- **Statut :** En cours

## R5 - Conflits sur les effets de sons

- **Risque :** Parce que BF-25 (bruits de pas, grincements et murmures orientés en 3D) demande de placer les sons dans l’espace selon la position de la grand-mère, et qu’aucun membre de l’équipe n’a encore essayé le son 3D dans Unity, il est possible que le joueur n’arrive pas à repérer d’où vient la menace, ce qui retirerait l’intérêt de BF-25 dans le jeu.
- **BF touchés :** BF-25
- **Catégorie :** Technique
- **P =** 2 : le son 3D n’a jamais été essayé dans l’équipe et aucun prototype n’existe encore, donc la situation actuelle pourrait provoquer le problème. · **I =** 2 : de 1 à 3 jours perdus sur un BF Important, aucun BF Essentiel touché. · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Un prototype où un objet qui se déplace joue un bruit de pas en 3D, dans une scène de test Unity, est commité sur une branche du dépôt au plus tard le 20 novembre. Le résultat du test est noté dans l’issue du registre.
- **Déclencheur :** 
- **Contigence :** 
- **Responsable :** Naomi
- **Statut :** Ouvert
