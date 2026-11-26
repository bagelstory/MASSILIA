// MARSEILLE — Systems/StorySystem.cs
// La campagne du livre dans le cycle (design/28-recit-dans-le-jeu.md) : ouvre le chapitre suivant quand
// l'âge le permet, clôt le chapitre en cours quand ses objectifs de gestion sont atteints.

using Marseille.Core;
using Marseille.Data;

namespace Marseille.Systems
{
    /// <summary>Système de la campagne.</summary>
    public sealed class StorySystem : ICycleSystem
    {
        /// <inheritdoc />
        public string Name { get { return "Story"; } }

        /// <summary>Avance la campagne d'une étape au plus.</summary>
        /// <param name="data">Partie.</param>
        /// <param name="context">Contexte du cycle.</param>
        public void Resolve(ref GameData data, CycleContext context)
        {
            StoryRules.Tick(ref data, context.Config, context.Cycle, t => context.Log(t, JournalType.Story));
        }
    }
}
