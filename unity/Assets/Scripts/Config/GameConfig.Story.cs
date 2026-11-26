// MARSEILLE — Config/GameConfig.Story.cs
// Section « récit » de GameConfig (design/28-recit-dans-le-jeu.md).

using UnityEngine;

namespace Marseille.Config
{
    public partial class GameConfig
    {
        [Header("Récit")]
        [Tooltip("Raconter les temps forts du livre dans le journal.")]
        public bool storyEnabled = true;
        [Tooltip("Nombre maximal de temps forts racontés par semaine (les autres attendent la suivante).")]
        [Min(1)] public int storyMaxPerCycle = 2;
        [Tooltip("Un temps fort en retard de plus de N semaines est sauté sans bruit (ancienne sauvegarde reprise en cours de vie).")]
        [Min(1)] public int storyStaleCycles = 8;
        [Tooltip("Multiplicateur des effets du récit sur les jauges (0 = récit sans effet).")]
        [Range(0f, 2f)] public float storyEffectScale = 1f;
    }
}
