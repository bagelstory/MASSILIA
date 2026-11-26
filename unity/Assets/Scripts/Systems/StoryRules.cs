// MARSEILLE — Systems/StoryRules.cs
// Règles de la campagne du livre (design/28-recit-dans-le-jeu.md) : chargement de chapitres.json,
// ouverture et clôture des chapitres, objectifs (mesurés comme les objectifs du jeu), conditions,
// effets, décisions clés. Aucun effet ne décrit une méthode : seulement ce que la vie coûte.

using System.Collections.Generic;
using Marseille.Config;
using Marseille.Data;
using Marseille.Utils;
using UnityEngine;

namespace Marseille.Systems
{
    /// <summary>Fonctions de la campagne.</summary>
    public static class StoryRules
    {
        /// <summary>Chemin dans Resources (sans extension).</summary>
        public const string ResourcePath = "Data/chapitres";

        /// <summary>Drapeau posé quand le joueur prend la clé du Notaire (fin « Le Dernier Royaume »).</summary>
        public const string KeyFlag = "cle";

        private static List<StoryChapter> cache;

        /// <summary>Chapitres de la campagne (chargés une fois).</summary>
        /// <returns>Liste, vide si le fichier manque.</returns>
        public static List<StoryChapter> Chapters()
        {
            if (cache != null) return cache;
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            cache = asset != null ? Parse(asset.text) : new List<StoryChapter>();
            if (asset == null) Debug.LogWarning("Resources/" + ResourcePath + ".json introuvable : pas de campagne.");
            return cache;
        }

        /// <summary>Lit chapitres.json.</summary>
        /// <param name="json">Contenu.</param>
        /// <returns>Chapitres.</returns>
        public static List<StoryChapter> Parse(string json)
        {
            try
            {
                StoryCampaign file = JsonUtility.FromJson<StoryCampaign>(json);
                return file != null && file.chapitres != null ? file.chapitres : new List<StoryChapter>();
            }
            catch (System.ArgumentException e)
            {
                Debug.LogError("chapitres.json illisible : " + e.Message);
                return new List<StoryChapter>();
            }
        }

        /// <summary>Chapitre en cours, ou null.</summary>
        /// <param name="data">Partie.</param>
        /// <returns>Le chapitre.</returns>
        public static StoryChapter Current(GameData data)
        {
            var list = Chapters();
            int i = data.story.chapter;
            return i >= 0 && i < list.Count ? list[i] : null;
        }

        /// <summary>Une décision bloque-t-elle la validation du cycle ?</summary>
        /// <param name="data">Partie.</param>
        /// <returns>Vrai si oui.</returns>
        public static bool IsBlocking(GameData data)
        {
            return data.story.pendingDecision >= 0;
        }

        /// <summary>La victoire est-elle permise par le livre ? (il faut avoir pris la clé du Notaire)</summary>
        /// <param name="data">Partie.</param>
        /// <param name="c">Configuration.</param>
        /// <returns>Vrai si la victoire peut être déclarée.</returns>
        public static bool AllowsVictory(GameData data, GameConfig c)
        {
            if (!c.storyEnabled || !c.storyGatesVictory || Chapters().Count == 0) return true;
            return data.story.HasFlag(KeyFlag);
        }

        /// <summary>Avance la campagne : ouvre le chapitre suivant si l'âge le permet, clôt le chapitre en cours
        /// si ses objectifs sont atteints. Au plus une étape par appel (une ouverture ou une clôture).</summary>
        /// <param name="data">Partie.</param>
        /// <param name="c">Configuration.</param>
        /// <param name="cycle">Cycle courant.</param>
        /// <param name="log">Écriture dans le journal.</param>
        public static void Tick(ref GameData data, GameConfig c, int cycle, System.Action<string> log)
        {
            if (!c.storyEnabled) return;
            if (data.story.flags == null) data.story = StoryState.Create();
            var list = Chapters();
            if (data.story.finished || list.Count == 0 || IsBlocking(data)) return;
            if (!data.story.chapterOpen)
            {
                int next = data.story.chapter + 1;
                if (next >= list.Count) { data.story.finished = true; return; }
                if (c.AgeAt(cycle) < list[next].ageMin) return;
                Open(ref data, c, next, cycle, log);
                return;
            }
            StoryChapter ch = list[data.story.chapter];
            if (cycle - data.story.openedCycle < Mathf.Max(0, ch.semainesMin)) return;
            if (!ObjectivesMet(data, ch, c)) return;
            Close(ref data, c, ch, log);
        }

        /// <summary>Le joueur tranche la décision en attente.</summary>
        /// <param name="data">Partie.</param>
        /// <param name="c">Configuration.</param>
        /// <param name="option">Index de l'option.</param>
        /// <param name="log">Écriture dans le journal.</param>
        /// <returns>Vrai si la décision a été appliquée.</returns>
        public static bool Choose(ref GameData data, GameConfig c, int option, System.Action<string> log)
        {
            var list = Chapters();
            int i = data.story.pendingDecision;
            if (i < 0 || i >= list.Count) return false;
            StoryDecision d = list[i].decision;
            if (d == null || d.options == null || option < 0 || option >= d.options.Count) return false;
            StoryOption o = d.options[option];
            if (!string.IsNullOrEmpty(o.drapeau) && !data.story.HasFlag(o.drapeau)) data.story.flags.Add(o.drapeau);
            Apply(ref data, o.effets, c, log);
            data.story.pendingDecision = -1;
            data.story.pendingPages.Clear();
            if (!string.IsNullOrEmpty(o.texte)) data.story.pendingPages.Add(o.texte);
            log("Décision : " + o.libelle + ".");
            return true;
        }

        /// <summary>Le joueur a lu les pages en attente.</summary>
        /// <param name="data">Partie.</param>
        public static void Acknowledge(ref GameData data)
        {
            if (data.story.pendingPages != null) data.story.pendingPages.Clear();
        }

        /// <summary>Progression d'un objectif (même mesure que les objectifs du jeu).</summary>
        /// <param name="data">Partie.</param>
        /// <param name="o">Objectif.</param>
        /// <param name="c">Configuration.</param>
        /// <returns>Valeur actuelle.</returns>
        public static float Progress(GameData data, StoryObjective o, GameConfig c)
        {
            QuestObjectiveType type;
            if (o == null || !System.Enum.TryParse(o.type, out type))
            {
                if (o != null) Debug.LogWarning("chapitres.json : type d'objectif inconnu « " + o.type + " ».");
                return 0f;
            }
            return QuestRules.Progress(data, QuestObjective.Create(type, o.cible, o.seuil, Owners.None), c);
        }

        /// <summary>Tous les objectifs du chapitre sont-ils atteints ?</summary>
        /// <param name="data">Partie.</param>
        /// <param name="ch">Chapitre.</param>
        /// <param name="c">Configuration.</param>
        /// <returns>Vrai si oui (aucun objectif : vrai).</returns>
        public static bool ObjectivesMet(GameData data, StoryChapter ch, GameConfig c)
        {
            if (ch.objectifs == null) return true;
            for (int i = 0; i < ch.objectifs.Count; i++)
                if (Progress(data, ch.objectifs[i], c) < ch.objectifs[i].cible) return false;
            return true;
        }

        /// <summary>Condition d'une page : vide, « flag:x », « !flag:x », « detenu », « libre », « couple »,
        /// « territoire&gt;=N », « territoire&lt;N » ; plusieurs conditions séparées par des virgules (toutes requises).</summary>
        /// <param name="condition">Condition.</param>
        /// <param name="data">Partie.</param>
        /// <returns>Vrai si elle tient.</returns>
        public static bool Holds(string condition, GameData data)
        {
            if (string.IsNullOrEmpty(condition)) return true;
            string[] parts = condition.Split(',');
            for (int i = 0; i < parts.Length; i++) if (!HoldsOne(parts[i].Trim(), data)) return false;
            return true;
        }

        /// <summary>Texte du chapitre en cours pour le tableau de bord.</summary>
        /// <param name="data">Partie.</param>
        /// <param name="c">Configuration.</param>
        /// <returns>Texte multiligne.</returns>
        public static string Summary(GameData data, GameConfig c)
        {
            var list = Chapters();
            if (!c.storyEnabled || list.Count == 0) return "Pas de campagne.";
            if (data.story.finished) return "Le livre est terminé. La suite t'appartient.";
            var sb = new System.Text.StringBuilder();
            if (!data.story.chapterOpen)
            {
                int next = data.story.chapter + 1;
                if (next >= list.Count) return "Le livre est terminé. La suite t'appartient.";
                sb.Append("Prochain chapitre : ").Append(list[next].titre).Append('\n');
                sb.Append("S'ouvre à ").Append(list[next].ageMin).Append(" ans (tu as ").Append(c.AgeAt(data.currentCycle)).Append(" ans).");
                return sb.ToString();
            }
            StoryChapter ch = list[data.story.chapter];
            sb.Append(Label(ch)).Append('\n');
            if (IsBlocking(data)) sb.Append("Une décision t'attend.\n");
            if (ch.objectifs != null)
            {
                for (int i = 0; i < ch.objectifs.Count; i++)
                {
                    StoryObjective o = ch.objectifs[i];
                    float p = Progress(data, o, c);
                    bool done = p >= o.cible;
                    sb.Append(done ? "OK · " : "· ").Append(o.libelle);
                    if (!done) sb.Append(" (").Append(Format(p, o)).Append(" / ").Append(Format(o.cible, o)).Append(')');
                    sb.Append('\n');
                }
            }
            int left = Mathf.Max(0, ch.semainesMin) - (data.currentCycle - data.story.openedCycle);
            if (left > 0) sb.Append("Encore ").Append(left).Append(" semaine(s) avant la suite.");
            return sb.ToString().TrimEnd('\n');
        }

        /// <summary>« Prologue · titre » ou « Chapitre N · titre ».</summary>
        /// <param name="ch">Chapitre.</param>
        /// <returns>Libellé.</returns>
        public static string Label(StoryChapter ch)
        {
            return (ch.numero <= 0 ? "Prologue" : "Chapitre " + ch.numero) + " · " + ch.titre;
        }

        private static void Open(ref GameData data, GameConfig c, int index, int cycle, System.Action<string> log)
        {
            StoryChapter ch = Chapters()[index];
            data.story.chapter = index;
            data.story.chapterOpen = true;
            data.story.openedCycle = cycle;
            Queue(ref data, ch, ch.ouverture, c, log);
            if (ch.decision != null && !string.IsNullOrEmpty(ch.decision.id) && ch.decision.options != null && ch.decision.options.Count > 0)
                data.story.pendingDecision = index;
            log(Label(ch) + ".");
        }

        private static void Close(ref GameData data, GameConfig c, StoryChapter ch, System.Action<string> log)
        {
            data.story.chapterOpen = false;
            Queue(ref data, ch, ch.cloture, c, log);
            Apply(ref data, ch.recompense, c, log);
            log("Fin : " + Label(ch) + ".");
            if (data.story.chapter + 1 >= Chapters().Count) data.story.finished = true;
        }

        private static void Queue(ref GameData data, StoryChapter ch, List<StoryScene> scenes, GameConfig c, System.Action<string> log)
        {
            data.story.pendingTitle = Label(ch) + (string.IsNullOrEmpty(ch.lieu) ? "" : "\n" + ch.lieu);
            data.story.pendingImage = ch.illustration ?? string.Empty;
            if (scenes == null) return;
            for (int i = 0; i < scenes.Count; i++)
            {
                StoryScene s = scenes[i];
                if (s == null || string.IsNullOrEmpty(s.texte) || !Holds(s.si, data)) continue;
                data.story.pendingPages.Add(s.texte);
                Apply(ref data, s.effets, c, log);
            }
        }

        private static void Apply(ref GameData data, StoryEffects e, GameConfig c, System.Action<string> log)
        {
            if (e == null) return;
            float k = c.storyEffectScale;
            data.life.foyer = MathHelper.Clamp100(data.life.foyer + e.foyer * k);
            data.life.usure = MathHelper.Clamp100(data.life.usure + e.usure * k);
            data.life.expositionProches = MathHelper.Clamp100(data.life.expositionProches + e.exposition * k);
            data.life.casier = MathHelper.Clamp100(data.life.casier + e.casier * k);
            data.life.dettePersonnelle = Mathf.Max(0f, data.life.dettePersonnelle + e.dettePerso * k);
            data.indicators.pressure = MathHelper.Clamp100(data.indicators.pressure + e.pression * k);
            data.indicators.treasury += e.argent;
            if (e.capacite > 0)
            {
                data.capacity += e.capacite;
                log("Capacité +" + e.capacite + " (" + data.capacity + ").");
            }
            if (e.argent > 0f) log("+" + e.argent.ToString("0") + " €.");
            else if (e.argent < 0f) log("−" + (-e.argent).ToString("0") + " €.");
            if (e.ouvrirZone) OpenNextZone(ref data, c, log);
        }

        private static void OpenNextZone(ref GameData data, GameConfig c, System.Action<string> log)
        {
            foreach (int zoneId in QuestRules.ProposableZones(data))
            {
                int zi = data.IndexOfZone(zoneId);
                if (zi < 0) continue;
                string name = data.zones[zi].name;
                QuestSystem.UnlockZone(ref data, zoneId, c, log);
                QuestRules.EnsureZoneQuests(ref data, c);
                log("Une zone s'ouvre : " + name + ".");
                return;
            }
        }

        private static bool HoldsOne(string cond, GameData data)
        {
            if (cond.Length == 0) return true;
            if (cond.StartsWith("!flag:")) return !data.story.HasFlag(cond.Substring(6));
            if (cond.StartsWith("flag:")) return data.story.HasFlag(cond.Substring(5));
            if (cond == "detenu") return data.life.semainesDetention > 0;
            if (cond == "libre") return data.life.semainesDetention <= 0;
            if (cond == "couple") return !data.life.partenaireParti;
            float territory = data.indicators.territory;
            if (cond.StartsWith("territoire>=")) return territory >= Number(cond.Substring(12));
            if (cond.StartsWith("territoire<")) return territory < Number(cond.Substring(11));
            Debug.LogWarning("chapitres.json : condition inconnue « " + cond + " ».");
            return true;
        }

        private static string Format(float v, StoryObjective o)
        {
            if (o.type == "Treasury") return UiMoney(v);
            if (o.type == "Territory") return v.ToString("0.0") + " %";
            return v.ToString("0");
        }

        private static string UiMoney(float v)
        {
            return v.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(',', ' ') + " €";
        }

        private static float Number(string s)
        {
            float v;
            return float.TryParse(s.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : 0f;
        }
    }
}
