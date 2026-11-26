// MARSEILLE — Systems/StoryRules.cs
// Règles du récit : chargement de recit.json, cycle cible d'un temps fort, condition, effets.
// Aucun effet ne décrit une méthode : seulement ce que la vie coûte (foyer, usure, proches, casier, pression).

using System.Collections.Generic;
using Marseille.Config;
using Marseille.Data;
using Marseille.Utils;
using UnityEngine;

namespace Marseille.Systems
{
    /// <summary>Fonctions pures du récit.</summary>
    public static class StoryRules
    {
        /// <summary>Chemin dans Resources (sans extension).</summary>
        public const string ResourcePath = "Data/recit";

        private static List<StoryBeat> cache;

        /// <summary>Temps forts du livre (chargés une fois).</summary>
        /// <returns>Liste, vide si le fichier manque.</returns>
        public static List<StoryBeat> Beats()
        {
            if (cache != null) return cache;
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            cache = asset != null ? Parse(asset.text) : new List<StoryBeat>();
            if (asset == null) Debug.LogWarning("Resources/" + ResourcePath + ".json introuvable : pas de récit.");
            return cache;
        }

        /// <summary>Lit le texte de recit.json.</summary>
        /// <param name="json">Contenu.</param>
        /// <returns>Temps forts.</returns>
        public static List<StoryBeat> Parse(string json)
        {
            try
            {
                StoryFile file = JsonUtility.FromJson<StoryFile>(json);
                return file != null && file.temps != null ? file.temps : new List<StoryBeat>();
            }
            catch (System.ArgumentException e)
            {
                Debug.LogError("recit.json illisible : " + e.Message);
                return new List<StoryBeat>();
            }
        }

        /// <summary>Cycle où le temps fort arrive (âge et semaine de l'année ; un souvenir arrive au cycle 1).</summary>
        /// <param name="beat">Temps fort.</param>
        /// <param name="c">Configuration.</param>
        /// <returns>Cycle, au moins 1.</returns>
        public static int TargetCycle(StoryBeat beat, GameConfig c)
        {
            int weeks = Mathf.Max(1, c.weeksPerYear);
            int week = Mathf.Clamp(beat.semaine, 1, weeks);
            int offset = ((week - c.startWeek) % weeks + weeks) % weeks;
            int cycle = (beat.age - c.lifeStartAge) * weeks + offset + 1;
            return Mathf.Max(1, cycle);
        }

        /// <summary>La condition du temps fort tient-elle ?</summary>
        /// <param name="beat">Temps fort.</param>
        /// <param name="data">Partie.</param>
        /// <returns>Vrai si oui (condition vide : toujours).</returns>
        public static bool Holds(StoryBeat beat, GameData data)
        {
            string cond = string.IsNullOrEmpty(beat.condition) ? "" : beat.condition.Trim();
            if (cond.Length == 0) return true;
            if (cond == "detenu") return data.life.semainesDetention > 0;
            if (cond == "libre") return data.life.semainesDetention <= 0;
            if (cond == "couple") return !data.life.partenaireParti;
            float territory = data.indicators.territory;
            if (cond.StartsWith("territoire>=")) return territory >= Number(cond.Substring(12));
            if (cond.StartsWith("territoire<")) return territory < Number(cond.Substring(11));
            Debug.LogWarning("recit.json : condition inconnue « " + cond + " » (" + beat.id + ").");
            return true;
        }

        /// <summary>Applique les effets du texte principal.</summary>
        /// <param name="data">Partie.</param>
        /// <param name="beat">Temps fort.</param>
        /// <param name="c">Configuration.</param>
        public static void Apply(ref GameData data, StoryBeat beat, GameConfig c)
        {
            float k = c.storyEffectScale;
            data.life.foyer = MathHelper.Clamp100(data.life.foyer + beat.foyer * k);
            data.life.usure = MathHelper.Clamp100(data.life.usure + beat.usure * k);
            data.life.expositionProches = MathHelper.Clamp100(data.life.expositionProches + beat.exposition * k);
            data.life.casier = MathHelper.Clamp100(data.life.casier + beat.casier * k);
            data.life.dettePersonnelle = Mathf.Max(0f, data.life.dettePersonnelle + beat.dettePerso * k);
            data.indicators.pressure = MathHelper.Clamp100(data.indicators.pressure + beat.pression * k);
        }

        private static float Number(string s)
        {
            float v;
            return float.TryParse(s.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : 0f;
        }
    }
}
