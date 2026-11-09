# Registre des risques - Night Shift

Échelles : P et I de 1 à 3. Criticité = P X I
(1-2 faible, 3-4 moyenne, 6-9 élevée). Revu à chaque sprint planning.

## Synthèse (de la criticité la plus haute à la plus basse)

| ID | Risque | Criticité | Responsable |
|----|--------|-----------|-------------|
| R13 | Conflits de fusion dans le fichier de scène principal | 6 (élevée) | Mohamed |
| R15 | Perte de la traçabilité des commits individuels | 6 (élevée) | Bao |
| R12 | Suppression accidentelle lors de la fusion sur la scène partagée | 6 (élevée) | Bao |
| R8 | Conflit d'échéances entre le TP UML et le projet Unity | 6 (élevée) | Mohamed |
| R4 | Conflits sur l'ennemie IA versus fin des tâches | 6 (élevée) | Ezunu |
| R3 | Détection de vision de la grand-mère | 6 (élevée) | Ezunu |
| R9 | Comportement physique imprévisible des objets | 6 (élevée) | Markel |
| R2 | Bug de collision et safe spots des cachettes | 6 (élevée) | Bao |
| R11 | Création des modèles 3D de l'ennemi | 4 (moyenne) | Ezunu |
| R1 | Conflits de conception sur l'interface d'inventaire | 4 (moyenne) | Bao |
| R7 | Duplication du système d'inventaire entre membres | 4 (moyenne) | Mohamed |
| R10 | Manque d'expérience avec les systèmes d'événements paranormaux | 4 (moyenne) | Markel |
| R6 | Conflits sur la distance de l'ennemie et l'adaption de la musique | 4 (moyenne) | Naomi |
| R5 | Conflits sur les effets de sons | 4 (moyenne) | Naomi |
| R14 | Absence de menu principal au démarrage | 1 (faible) | Ezunu |



## R1 - Conflits de conception sur l'interface d'inventaire

- **Risque :** Parce que l'inventaire de stockage d'objets (BF-04 de Bao) et la sélection d'items de défense (BF-10 de Mohamed) sont développés en parallèle, il est possible que la conception de l'interface du BF-10 soit bloquée si le BF-04 prend du retard, ce qui retarderait la finalisation d'un BF important.
- **BF touchés :** BF-04, BF-10
- **Catégorie :** Exigences
- **P =** 2 : L'équipe développe en parallèle l'inventaire de stockage (BF-04) et les items de défense (BF-10), créant un risque de désaccord sur l'interface (signe présent). · **I =** 2 : Un jour de retravail sur le design de l'UI pour un BF Important. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Mettre en place un contrat d'interface (Inventory) unifié pour valider des wireframes de l'UI en commun avant le codage effectif.
- **Déclencheur :** -
- **Contigence :** -
- **Responsable :** Bao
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
- **Responsable :** Ezunu
- **Statut :** En cours

## R4 - Conflits sur l'ennemie IA versus fin des tâches

- **Risque :** Parce que BF-20 (apparition de l’ennemi à la fin des tâches) dépend de BF-05 (liste des tâches de Bao), il est possible que BF-20 soit bloqué ou n’apparaisse pas, car BF-05 n’a pas été codé comme il faut ou été terminé, ce qui peut déranger le déclenchement de la poursuite.
- **BF touchés :** BF-20, BF-05 (avec Bao)
- **Catégorie :** Planification
- **P =** 3 : BF-20 dépend de BF-05 et l’avancement de BF-05 n’est pas encore connu ou terminé. · **I =** 2 : BF-20 et BF-05 sont des BF essentiels aussi à faire, donc BF-05 est doit être fait. · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Établir un horaire de suivi pour l'avancement du code de Bao Tran et faire des commits réguliers au fur et à mesure que les tâches sont faites.
- **Déclencheur :** La poursuite ne se lance pas quand toutes les tâches sont finies, ou un bug bloque la connexion entre les deux scripts.
- **Contigence :** Activer la poursuite avec un bouton de test pour pouvoir tester et régler le comportement de la grand-mère sans fixer le bug.
- **Responsable :** Ezunu
- **Statut :** En cours

## R5 - Conflits sur les effets de sons

- **Risque :** Parce que BF-25 (bruits de pas, grincements et murmures orientés en 3D) demande de placer les sons dans l’espace selon la position de la grand-mère, et qu’aucun membre de l’équipe n’a encore essayé le son 3D dans Unity, il est possible que le joueur n’arrive pas à repérer d’où vient la menace, ce qui retirerait l’intérêt de BF-25 dans le jeu.
- **BF touchés :** BF-25
- **Catégorie :** Technique
- **P =** 2 : le son 3D n’a jamais été essayé dans l’équipe et aucun prototype n’existe encore, donc la situation actuelle pourrait provoquer le problème. · **I =** 2 : de 1 à 3 jours perdus sur un BF Important, aucun BF Essentiel touché. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Un prototype où un objet qui se déplace joue un bruit de pas en 3D, dans une scène de test Unity, est commité sur une branche du dépôt au plus tard le 20 novembre. Le résultat du test est noté dans l’issue du registre.
- **Déclencheur :** Le 20 novembre, le prototype de bruit de pas en 3D n’est pas commité sur la branche, ou, dans la scène de test, on n’arrive pas à entendre d’où vient le son quand l’objet se déplace autour du joueur.
- **Contigence :** Remplacer le son 3D par un son simple dont le volume augmente quand la grand-mère s’approche du joueur (sans direction). BF-25 reste dans le jeu, avec les bruits de pas, les grincements et les murmures, mais sans orientation dans l’espace.
- **Responsable :** Naomi
- **Statut :** Ouvert

## R6 - Conflits sur la distance de l'ennemie et l'adaption de la musique

- **Risque :** Parce que BF-22 (adaptation de la musique quand le joueur est proche de la grand-mère) dépend de la position de l’ennemi, programmée par un autre membre dans BF-16, et que la distance à partir de laquelle la musique change n’est pas encore définie entre nous, il est possible que la musique ne réagisse pas au bon moment, ce qui m’obligerait à refaire BF-22.
- **BF touchés :** BF-22, BF-16 (Ezunu)
- **Catégorie :** Communication
- **P =** 2 : la distance de déclenchement n’est écrite nulle part et deux membres travaillent chacun de leur côté, donc la situation actuelle pourrait provoquer le problème. · **I =** 2 : de 1 à 3 jours perdus sur BF-22, un BF Important. BF-16 est Essentiel, mais il n’est pas retiré, seulement lié. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :**  La distance de déclenchement de la musique (par exemple 10 mètres) est écrite dans l’issue de BF-22, et le responsable de BF-16 confirme par un commentaire dans cette issue . Cela se vérifie en lisant l’issue : le commentaire est là ou il ne l’est pas.
- **Déclencheur :** -
- **Contigence :** -
- **Responsable :** Naomi
- **Statut :** Ouvert

## R7 - Duplication du système d'inventaire entre membres

- **Risque :** Parce que BF-08 (l'ouverture de l'inventaire sans pause) dépend du système d'inventaire de base (BF-04 géré par Bao), il est possible que Mohamed crée son propre système d'inventaire en double si celui de Bao prend du retard, ce qui entraînerait une duplication des efforts et un manque de coordination dans l'équipe.
- **BF touchés :** BF-04(Bao), BF-08(Mohamed)
- **Catégorie :** Communication
- **P =** 2 : Un manque de synchronisation est déjà survenu dans un projet précédent · **I =** 2 : Une redondance mineure sans impact lourd sur l'échéance. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :**  Une réunion de coordination est planifiée et la répartition exacte des tâches d'inventaire est formalisée.
- **Déclencheur :** -
- **Contigence :** -
- **Responsable :** Mohamed
- **Statut :** Ouvert

## R8 - Conflit d'échéances entre le TP UML et le projet Unity

- **Risque :** Parce que le TP UML (24 novembre) et le projet Unity (29 novembre) tombent la même semaine, il est possible que l'équipe surcharge son planning de fin de session et reporte le développement à la dernière minute, ce qui entraînerait un retard critique sur la livraison finale du jeu.
- **BF touchés :** Tout le projet
- **Catégorie :** Planification
- **P =** 2 : Une mauvaise estimation des charges de fin de session est fréquente. · **I =** 3 : Une compromission des dates de remise affecte directement la note finale. · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :**  Planifier la finalisation du TP UML au plus tard le 20 novembre pour libérer entièrement la dernière semaine au projet Unity, validé lors du point d'équipe.
- **Déclencheur :** Le travail sur le prototype Unity est mis en pause pendant plus de 3 jours consécutifs en raison de la charge du TP UML après le 20 novembre.
- **Contigence :** Retirer les fonctionnalités optionnelles du jeu (BF Optionnels) pour se concentrer exclusivement sur les BF Essentiels et respecter la date limite.
- **Responsable :** Mohamed
- **Statut :** Ouvert

## R9 - Comportement physique imprévisible des objets

- **Risque :** Parce que le système de déplacement automatique et de chute d'objets (BF-11 et BF-12 de Markel) repose sur le comportement physique de moteur sans contraintes strictes, il est possible que les objets traversent les murs ou se retrouvent dans des positions non prévues ou irréalistes lors des tests, ce qui peut compromettre l'immersion d'un BF essentiel.
- **BF touchés :** BF-11, BF-12
- **Catégorie :** Technique
- **P =** 2 : Les objets physiques de la maison (BF-11 et BF-12) utilisent le moteur physique sans contraintes de trajectoire strictes et n'ont pas encore été testés en conditions réelles, donc la situation actuelle pourrait provoquer des comportements aberrants. · **I =** 3 : Les objets qui traversent les murs ou tombent de façon irréaliste brisent directement l'immersion d'un BF essentiel lié à l'ambiance paranormale et aux événements terrifiants.  · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :**  Ajouter des collisions rigides et des limites de déplacement par scripts sur les objets dynamiques pour empêcher le clipping à travers les murs de la maison.
- **Déclencheur :** Durant les tests. certains objets traversent un mur, tombent de manière irréaliste ou se déplacent dans des positions imprévisibles.
- **Contigence :** Remplacer temporairement les interactions physiques problématiques par des animations de transition ou des déplacements prédéfinis.
- **Responsable :** Markel
- **Statut :** Ouvert

## R10 - Manque d'expérience avec les systèmes d'événements paranormaux

- **Risque :** Parce que les systèmes de déplacements d'objets et d'événements paranormaux (BF-11 et BF-15) n'ont jamais été développés auparavant par le responsable, il est possible que la complexité technique ralentisse l'implémentation, ce qui retarderait des fonctionnalités importantes du jeu.
- **BF touchés :** BF-11, BF-12, BF-15
- **Catégorie :** Technique
- **P =** 2 : Le système de déplacement automatique d'objets et d'événements paranormaux (BF-11, BF-12 et BF-15) n'a jamais été développé auparavant par le responsable, donc la situation actuelle pourrait entraîner des difficultés techniques imprévues. · **I =** 2 : Cela pourrait retarder l'implémentation et faire perdre de 1 à 3 jours de travail sur des fonctionnalités importantes du jeu sans bloquer entièrement le projet. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Réaliser un mini-prototype isolé de déplacement d'objet paranormal en amont du sprint pour valider la faisabilité technique avant l'intégration dans la scène principale.
- **Déclencheur :** -
- **Contigence :** -
- **Responsable :** Markel
- **Statut :** Ouvert

## R11 - Création des modèles 3D de l'ennemi

- **Risque :** Parce que l'équipe ne possède pas les compétences en modélisation 3D avancée nécessaires pour concevoir et texturer le modèle de l'ennemi (la grand-mère), il est possible que la création interne de cet actif graphique prenne un retard considérable, ce qui entraînerait une perte de temps de développement sur la programmation des mécaniques de jeu.
- **BF touchés :** Tout le projet
- **Catégorie :** Technique
- **P =** 2 : l'absence de compétences en modélisation 3D est un constat avéré dans l'équipe. · **I =** 2 : s'obstiner à modéliser en interne ferait perdre plusieurs jours de travail précieux.  · **Criticité :** 4 (moyenne)
- **Stratégie :** Transférer
- **Mitigation :**  Télécharger et intégrer un modèle 3D de personnage gratuit et prêt à l'emploi depuis l'Unity Asset Store ou autre site au lieu de le modéliser en interne.
- **Déclencheur :** -
- **Contigence :** -
- **Responsable :** Ezunu
- **Statut :** Ouvert

## R12 - Suppression accidentelle lors de la fusion sur la scène partagée

- **Risque :** Parce que plusieurs membres modifient en même temps des objets interactifs de la maison (BF-11, BF-17, BF-24) sans utiliser les prefabs ni faire de revue de code rigoureuse, il est possible qu'une erreur de manipulation lors d'un merge entraîne la suppression accidentelle des contributions d'un coéquipier, ce qui ferait perdre du temps de développement.
- **BF touchés :** BF-11, BF-17, BF-24
- **Catégorie :** Humain
- **P =** 2 : L'équipe travaille en parallèle sur la même scène et l'utilsation des prefabs n'est pas encore systématique chez tous les membres (signe présent), ce qui peut provoquer une mauvaise manipulation humaine lors des fusions. · **I =** 2 : Cela entraînera la perte d'éléments configurés et 1 à 2 jours de retravail pour réintégrer les objets interactifs touchés(BF important) · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Imposer l'utilisation de prefabs pour tous les objets interactifs et exiger qu'aucune Pull Request modifiant la scène principale ne soit fusionnée sans la validation préalable d'au moins un autre membre de l'équipe.
- **Déclencheur :** Détection de modifications directes sur le fichier de scène .unity plutôt que sur des prefabs lors de l'ouverture d'une Pull Request.
- **Contigence :** Récupérer la version précédente de la scène via l'historique Git et réappliquer manuellement les prefabs isolés des membres impactés.
- **Responsable :** Bao
- **Statut :** Ouvert

## R13 - Conflits de fusion dans le fichier de scène principal

- **Risque :** Parce que plusieurs membres modifient simultanément le même fichier de scène Unity, il est possible qu'un conflit de fusion irréversible survienne lors du git merge, ce qui entraînerait la corruption du fichier de scène et la perte de plusieurs heures de travail.
- **BF touchés :** Tout le projet
- **Catégorie :** Technique
- **P =** 3 : Des modifications concurrentes sur le même fichier de scène sont déjà présentes dans l'équipe · **I =** 2 : un conflit de scène peut corrompre le fichier et faire perdre du travail de développement. · **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Diviser le projet en créant des dossiers et des scènes distinctes pour chaque membre, afin que chacun développe ses fonctionnalités dans sa propre scène isolée et évite de modifier le même fichier de scène, validé au début du projet.
- **Déclencheur :** Un conflit de fusion Git apparaît explicitement sur un fichier de scène .unity lors d'une tentative de git pull ou de fusion.
- **Contigence :** Revenir au dernier commit de main où la scène s'ouvre sans erreur, puis réassembler proprement les scènes individuelles des membres dans une scène principale unique via des Prefabs.
- **Responsable :** Mohamed
- **Statut :** Survenue

## R14 - Absence de menu principal au démarrage

- **Risque :** Parce que le développement de BF-18 (le menu du jeu) prend du retard, il est possible que le menu principal ne soit pas prêt à temps pour la livraison, ce qui entraînerait un démarrage direct du jeu sans interface de menu initiale.
- **BF touchés :** BF-18
- **Catégorie :** Planification
- **P =** 1 : Des modifications concurrentes sur le même fichier de scène sont déjà présentes dans l'équipe · **I =** 1 : moins d'une journée perdue, aucun BF essentiel retiré et le jeu reste entièrement jouable. · **Criticité :** 1 (faible)
- **Stratégie :** Accepter
- **Mitigation :** -
- **Déclencheur :** -
- **Contigence :** -
- **Responsable :** Ezunu
- **Statut :** Fermée

## R15 -  Perte de la traçabilité des commits individuels

- **Risque :** Parce que l'équipe risque d'utiliser l'option de fusion « Squash and merge » sur GitHub au lieu de conserver l'historique détaillé, il est possible que tous les commits individuels de chaque membre soient écrasés en un seul, ce qui entraînerait la perte des auteurs des commits et pénaliserait l'évaluation individuelle dans le cours.
- **BF touchés :** Tout le projet
- **Catégorie :** Technique
- **P =** 2 : une mauvaise habitude de fusion sur GitHub peut survenir.  · **I =** 3 : le cours évalue les commits de chaque membre, ce qui compromet directement la notation si l'historique est écrasé. · **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Exiger et vérifier l'utilisation exclusive de l'option « Create a merge commit » (et jamais Squash and merge) lors de la fusion des pull requests.
- **Déclencheur :** Une pull request est fusionnée sur GitHub en utilisant par erreur « Squash and merge » ou « Rebase and merge ».
- **Contigence :** Rappeler la règle stricte au réviseur et s'assurer que toutes les fusions ultérieures utilisent le commit de fusion classique pour préserver les auteurs des commits dans le dépôt.
- **Responsable :** Bao
- **Statut :** Ouvert


