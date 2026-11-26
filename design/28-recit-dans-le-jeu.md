# 28 · Le livre au cœur du jeu : la campagne en chapitres

*27 novembre 2026. Décisions de l'auteur : la partie avance par **chapitres du livre avec des objectifs de gestion**, le récit s'affiche en **scènes plein écran**, et il y a **quelques décisions clés** (4). Remplace la première version (récit dans le journal selon l'âge).*

## Le principe
- **La partie est le livre.** Elle est découpée en 15 chapitres jouables, du Prologue à l'Épilogue (`livre/SCENARIO-REVISE.md`).
- Un chapitre **s'ouvre** quand le précédent est clos **et** que Rafa a l'âge minimal (pas de chute de l'Armateur à 20 ans). Il montre ses **scènes plein écran** (titre, lieu, illustration, pages de texte).
- Il fixe des **objectifs de gestion** mesurés comme les objectifs existants du jeu (quartiers tenus, charbons, connaissance, caisse, quartiers verrouillés, opérateurs, territoire, flux). Ce sont eux qui font avancer l'histoire.
- Quand ils sont atteints (et après un nombre minimal de semaines), le chapitre **se clôt** : scènes de clôture, **récompense** (argent, capacité, **ouverture d'une zone**), puis le chapitre suivant s'ouvre la semaine d'après.
- Les scènes ont des **effets** sur les jauges de vie (foyer, usure, exposition des proches, casier, dette personnelle) et sur la pression : ce que la vie coûte, jamais comment on fait.
- **La victoire au territoire (60 %) n'est déclarée que si le joueur a pris la clé du Notaire** au chapitre 13 : c'est la fin « Le Dernier Royaume ». Le joueur qui laisse la clé finit autrement (retraite, fin de vie).

## Les 15 chapitres jouables
| # | Titre | Âge min. | Objectifs | Récompense | Décision |
|---|---|---|---|---|---|
| 0 | Prologue · Le Vide | 18 | — (souvenirs) | — | — |
| 1 | Les comptes qui restent | 18 | Connaître 3 quartiers | 500 € | — |
| 2 | Le représentant | 18 | 2 charbons, 3 opérateurs | Capacité +1 | **Le Notaire** |
| 3 | L'homme qui connaissait Lucien | 19 | 8 000 €, verrouiller ta base | Une zone | — |
| 4 | Les deux Marseille | 20 | 10 % de la ville, 4 charbons | 3 000 € | — |
| 5 | Le premier royaume | 21 | 4 opérateurs, 4 quartiers à 50 % | Capacité +1 | **Nabil** |
| 6 | Les quatre hommes | 23 | Connaître 10 quartiers, 15 000 € | Une zone | — |
| 7 | Le sang sur les façades | 25 | 18 %, 3 quartiers verrouillés | 4 000 € | — |
| 8 | Le prix de la vérité | 25 | 20 000 €, 5 opérateurs | — | **L'avocat** |
| 9 | La chambre 214 | 26 | 1 flux, 25 % | Capacité +1 | — |
| 10 | La grande réunion | 30 | 35 %, 6 quartiers verrouillés | 8 000 € | — |
| 11 | Le dernier héritage | 33 | 40 000 €, 40 % | (héritage : 30 000 € ou 10 000 €) | — |
| 12 | Une seule ville | 35 | 50 % | 10 000 € | — |
| 13 | Le dernier royaume | 37 | — | — | **La clé** |
| 14 | Épilogue · Marseille n'oublie pas | 38 | — | — | — |

## Les 4 décisions clés
Le livre suit toujours l'option marquée **(livre)**. Le jeu laisse choisir, et les conséquences sont réelles : effets immédiats, puis des scènes différentes plus tard.

| Décision | Option | Conséquence |
|---|---|---|
| **Le Notaire** (ch. 2) | **Refuser (livre)** | Proches exposés, foyer abîmé ; la dette reste « normale » |
| | Payer une partie | −2 500 €, pression −5 ; au ch. 9, la dette a grossi plus vite (dette perso +2 000) |
| **Nabil** (ch. 5) | **Le retenir (livre)** | Pression −3 ; au ch. 7, Nabil trahit et donne le garage |
| | Le laisser faire | Pression +10, exposition, casier ; Nabil est arrêté ; au ch. 7, c'est un cousin qui trahit ; parloir différent au ch. 6 |
| **L'avocat** (ch. 8) | **Maître Benhamou (livre)** | Casier +5, dette perso +3 000 ; filiation rapide ; héritage de 30 000 € au ch. 11 |
| | Le Velours | Sortie immédiate, pression −5 ; « tu viens de changer de propriétaire » ; filiation retardée ; héritage de 10 000 € seulement |
| **La clé** (ch. 13) | **Prendre la clé (livre)** | +20 000 €, pression +10 ; **la victoire devient possible** ; épilogue « Marseille connaît ton nom » |
| | Laisser la clé | Pression −10, foyer +10 ; pas de victoire au territoire ; épilogue sans bureau |

Tant qu'une décision attend, **le cycle ne peut pas être validé** : le bouton du tableau de bord affiche « Décide d'abord (le livre) ».

## Où c'est dans le code
| Fichier | Rôle |
|---|---|
| `unity/Assets/Resources/Data/chapitres.json` | Les 15 chapitres : scènes (avec conditions et effets), objectifs, récompense, décision. **Généré** par `tools/chapitres.py` (`python3 tools/chapitres.py unity/Assets/Resources/Data/chapitres.json`) : modifier le script, puis régénérer. |
| `Scripts/Data/StoryData.cs` | `StoryState` (sauvegarde : chapitre, drapeaux, scènes en attente, décision en attente) et les classes du JSON. |
| `Scripts/Systems/StoryRules.cs` | Chargement, ouverture et clôture, objectifs (via `QuestRules.Progress`), conditions, effets, décisions, résumé du tableau de bord, victoire autorisée. |
| `Scripts/Systems/StorySystem.cs` | Système du cycle (après `QuestSystem`). |
| `Scripts/UI/StoryOverlay.cs` | Scènes plein écran : titre et lieu, illustration `Resources/Illustrations/<id du chapitre>` (facultative), pages une par une, puis la décision. |
| `Scripts/UI/DashboardPanel.cs` | Section **« Le livre »** en haut du tableau de bord : chapitre en cours, objectifs avec leur avancement, bouton « Lire la suite du livre ». |
| `Scripts/Core/GameManager.cs` | Prologue ouvert dès la nouvelle partie ; `ChooseStory`, `AcknowledgeStory` ; validation bloquée pendant une décision. |
| `Scripts/Systems/EndRules.cs` | Victoire seulement avec la clé (`storyGatesVictory`). |
| `Scripts/Systems/QuestSystem.cs` | `UnlockZone` rendu public : le livre ouvre des zones. |
| `Scripts/Config/GameConfig.Story.cs` | `storyEnabled`, `storyGatesVictory`, `storyEffectScale`. |
| Sauvegarde | **Version 7**. Une ancienne partie reprend la campagne au Prologue. |

## Les conditions d'une scène (`si`)
Vide (toujours), `flag:x`, `!flag:x`, `detenu`, `libre`, `couple`, `territoire>=N`, `territoire<N`. Plusieurs conditions, séparées par des virgules, doivent toutes être vraies. Exemple : la mort de Dolorès a deux versions, `detenu` (sous escorte) et `libre`.

## Illustrations (prompts Gemini)
À déposer dans `unity/Assets/Resources/Illustrations/` sous le nom du chapitre (`c00.png` à `c14.png`, importés en *Sprite*). Style commun : *illustration de polar noir, Marseille, palette grise et ocre, lumière dure, aucun visage reconnaissable, aucune arme, aucun mineur, format portrait 3:4*.
- **c00** : un arrêt de bus à l'aube boulevard National, une fenêtre allumée, un mot posé sur une table de cuisine.
- **c01** : l'entrée du cimetière Saint-Pierre en été, des gerbes, une carte signée « A. ».
- **c02** : une brasserie de la Joliette à midi, deux tasses de café, une main posée sur l'addition.
- **c03** : un restaurant fermé des Goudes sous la pluie, des chaises retournées, des photos anciennes sur la table.
- **c04** : une marche blanche dans une rue de Saint-Mauront, des bougies, un portrait peint sur un mur (visage flou).
- **c05** : une cage d'escalier la nuit, une seule ampoule, deux silhouettes de dos.
- **c06** : un studio de La Rose en pleine canicule, un ventilateur, une enveloppe sur une table.
- **c07** : l'entrée des urgences de l'hôpital Nord la nuit, gyrophares en reflet sur le sol mouillé.
- **c08** : un couloir de l'Évêché, un banc en béton, une carte de visite posée sur une table.
- **c09** : une chambre de rééducation, la mer au loin par la fenêtre, une ardoise où est écrit « mer ».
- **c10** : une fête de mariage à l'Estaque au crépuscule, guirlandes, une feuille de chiffres sur une nappe blanche.
- **c11** : un salon ancien de Saint-Mauront, une vieille femme de dos qui sert un café, une boîte à biscuits pleine de quittances.
- **c12** : l'église de la Belle de Mai pendant des obsèques, vue du fond, deux silhouettes en uniforme près de la porte.
- **c13** : un bureau sans enseigne à la Joliette, une clé posée sur un bureau en bois, la mer derrière les stores.
- **c14** : Marseille la nuit depuis les hauteurs, la Bonne Mère allumée, le Vélodrome illuminé au loin.

## À faire ensuite
1. **Compiler dans Unity** (le code n'a pas été compilé ici) et jouer les chapitres 0 à 3.
2. Équilibrer les objectifs et les récompenses sur une vie entière.
3. Générer les 15 illustrations avec les prompts ci-dessus.
4. Écran de fin : un épilogue « Ce qu'ils sont devenus » qui tient compte des décisions.
