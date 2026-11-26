// MARSEILLE — Systems/StorySystem.cs
// Le récit du livre dans la partie (design/28-recit-dans-le-jeu.md) : chaque semaine, les temps forts dont
// l'âge est atteint sont racontés dans le journal (catégorie Récit), dans l'ordre du livre, sans choix.
// Certains dépendent de la partie (détention, couple, territoire) et ont un texte de rechange.

using Marseille.Config;
using Marseille.Core;
using Marseille.Data;

namespace Marseille.Systems
{
    /// <summary>Système du récit.</summary>
    public sealed class StorySystem : ICycleSystem
    {
        /// <inheritdoc />
        public string Name { get { return "Story"; } }

        /// <summary>Raconte les temps forts arrivés à échéance.</summary>
        /// <param name="data">Partie.</param>
        /// <param name="context">Contexte du cycle.</param>
        public void Resolve(ref GameData data, CycleContext context)
        {
            GameConfig c = context.Config;
            if (!c.storyEnabled) return;
            if (data.story.fired == null) data.story = StoryState.Create();
            var beats = StoryRules.Beats();
            int told = 0;
            for (int i = 0; i < beats.Count && told < c.storyMaxPerCycle; i++)
            {
                StoryBeat beat = beats[i];
                if (beat == null || string.IsNullOrEmpty(beat.id) || data.story.Has(beat.id)) continue;
                int target = StoryRules.TargetCycle(beat, c);
                if (target > context.Cycle) continue;
                data.story.fired.Add(beat.id);
                if (context.Cycle - target > c.storyStaleCycles) continue;
                if (StoryRules.Holds(beat, data))
                {
                    context.Log(beat.texte, JournalType.Story);
                    StoryRules.Apply(ref data, beat, c);
                    told++;
                }
                else if (!string.IsNullOrEmpty(beat.texteSinon))
                {
                    context.Log(beat.texteSinon, JournalType.Story);
                    told++;
                }
            }
        }
    }
}
