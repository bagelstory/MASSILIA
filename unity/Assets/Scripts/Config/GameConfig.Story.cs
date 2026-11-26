// MARSEILLE — Config/GameConfig.Story.cs
// Section « récit » de GameConfig (design/28-recit-dans-le-jeu.md).

using UnityEngine;

namespace Marseille.Config
{
    public partial class GameConfig
    {
        [Header("Récit")]
        [Tooltip("Campagne du livre : la partie avance de chapitre en chapitre (Resources/Data/chapitres.json).")]
        public bool storyEnabled = true;
        [Tooltip("La victoire au territoire n'est déclarée que si le joueur a pris la clé du Notaire (fin « Le Dernier Royaume »).")]
        public bool storyGatesVictory = true;
        [Tooltip("Multiplicateur des effets du livre sur les jauges de vie et la pression (0 = sans effet). L'argent et la capacité ne sont pas multipliés.")]
        [Range(0f, 2f)] public float storyEffectScale = 1f;
    }
}
