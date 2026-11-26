# 28 · Le récit dans le jeu

*26 novembre 2026. Comment le scénario du livre (`livre/SCENARIO-REVISE.md`) affleure dans la partie, sans toucher à la gestion.*

## Le principe
- Le jeu reste **de la gestion pure** : aucun choix, aucun QCM, aucun dialogue.
- Les **temps forts du livre** arrivent dans le **journal**, à l'âge où ils se passent dans le livre, comme la vie qui continue autour du réseau : la mère, le frère, Toine, Lucien, les quatre manipulateurs, l'Armateur.
- Ils ont parfois un **petit effet** sur les jauges de vie déjà codées (foyer, usure, exposition des proches, casier, dette personnelle, pression). Ce que ça coûte, jamais comment on fait.
- Quand le livre suppose une situation que la partie n'a pas forcément produite, le temps fort a une **condition** et un **texte de rechange**. La partie et le livre ne se contredisent donc jamais.

## Où c'est dans le code
| Fichier | Rôle |
|---|---|
| `unity/Assets/Resources/Data/recit.json` | Les 56 temps forts : identifiant, chapitre, âge, semaine de l'année, condition, texte, texte de rechange, effets. |
| `Scripts/Data/StoryData.cs` | `StoryBeat`, `StoryFile` (lecture du JSON) et `StoryState` (ce qui a déjà été raconté, dans la sauvegarde). |
| `Scripts/Systems/StoryRules.cs` | Chargement, cycle cible, conditions, effets. |
| `Scripts/Systems/StorySystem.cs` | Système du cycle, enregistré après `QuestSystem`, avant la fin de partie. |
| `Scripts/Config/GameConfig.Story.cs` | Réglages : activé, nombre maximal par semaine (2), multiplicateur des effets. |
| `Data/Enums.cs` | `JournalType.Story = 13` (ajouté à la fin). |
| `Data/GameData.cs`, `Core/SaveManager.cs` | Sauvegarde **version 6** (`story`), migration des anciennes parties. |
| `UI/JournalPanel.cs`, `UI/ResultOverlay.cs` | Catégorie et filtre **« Récit »**, couleur d'alerte ; les lignes du récit s'affichent sur 3 lignes au plus dans l'écran de fin de semaine. |

## Le calendrier
- Cycle 1 = la semaine de ses 18 ans (`startWeek` = 37, mi-septembre), comme dans le livre.
- Un temps fort arrive au cycle : `(âge − 18) × 52 + (semaine − 37 mod 52) + 1`.
- Le prologue (17 ans) est raconté en **souvenirs** aux premières semaines.
- Au plus **2 temps forts par semaine** : les autres attendent la suivante.
- Un temps fort en retard de plus de **8 semaines** est sauté sans bruit (`storyStaleCycles`) : une ancienne sauvegarde reprise en cours de vie ne déverse pas tout le livre d'un coup.
- Le récit s'arrête à 38 ans. La partie peut continuer jusqu'à 58 ans : la vie après le livre appartient au joueur.

## Les conditions
| Condition | Vrai si | Utilisée pour |
|---|---|---|
| `detenu` | le joueur est en détention (`life.semainesDetention > 0`) | La mort de Dolorès : « pendant que tu étais dedans », sous escorte ; sinon, il est là |
| `couple` | le partenaire n'est pas déjà parti | « Lina est partie » n'arrive que si la vie privée tient encore |
| `territoire>=N` | le contrôle moyen atteint N % | La grande réunion (15 %) ; la chute de l'Armateur (30 %) : « Maintenant, c'est vous qu'on rembourse », sinon « ses dettes passent à d'autres mains, pas les tiennes » |
| `libre`, `territoire<N` | disponibles pour la suite | — |

C'est ainsi que la fin **« Le Dernier Royaume »** n'arrive qu'aux joueurs qui ont vraiment pris la ville ; les autres vivent la même histoire autour d'eux, sans la couronne.

## Les règles d'écriture des lignes
- Deuxième personne (« tu »), comme le reste du journal ; le héros est Rafa, ce sont les autres qui disent son nom.
- Une à trois phrases, une image concrète, pas de morale.
- Aucun mineur à l'écran, aucune méthode, aucune bande réelle, aucune année.

## À faire ensuite
1. **Compiler dans Unity** (le code n'a jamais été compilé ici) et vérifier en jeu les cycles 1 à 20.
2. Simuler une vie entière pour régler les effets (`storyEffectScale`).
3. Écrans de fin : un épilogue « Ce qu'ils sont devenus » qui reprend les visages du livre selon la fin de partie.
4. Quand les Canaux (`12`) seront codés : faire passer certains temps forts par le Fil (messages) plutôt que par le journal.
5. Faire exister les personnages du récit dans le jeu (Walid, Sab, le Notaire, Tigran) comme fiches consultables.
