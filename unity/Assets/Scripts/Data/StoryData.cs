// MARSEILLE — Data/StoryData.cs
// Le récit dans le jeu (design/28-recit-dans-le-jeu.md) : les temps forts du livre (design/livre/SCENARIO-REVISE.md)
// arrivent dans le journal à l'âge prévu, sans choix. Lus depuis Resources/Data/recit.json.

using System.Collections.Generic;

namespace Marseille.Data
{
    /// <summary>Ce que la partie a déjà raconté (version 6 de la sauvegarde).</summary>
    [System.Serializable]
    public struct StoryState
    {
        /// <summary>Identifiants des temps forts déjà passés (racontés ou sautés).</summary>
        public List<string> fired;

        /// <summary>État vide.</summary>
        /// <returns>L'état initialisé.</returns>
        public static StoryState Create()
        {
            return new StoryState { fired = new List<string>() };
        }

        /// <summary>Le temps fort est-il déjà passé ?</summary>
        /// <param name="id">Identifiant.</param>
        /// <returns>Vrai si déjà passé.</returns>
        public bool Has(string id)
        {
            return fired != null && fired.Contains(id);
        }
    }

    /// <summary>Un temps fort du récit (une entrée de recit.json).</summary>
    [System.Serializable]
    public class StoryBeat
    {
        /// <summary>Identifiant unique (ex. « ch08-refus »).</summary>
        public string id;

        /// <summary>Chapitre du livre (0 = prologue).</summary>
        public int chapitre;

        /// <summary>Âge du personnage (17 = souvenir du prologue, raconté au premier cycle).</summary>
        public int age;

        /// <summary>Semaine de l'année (1-52).</summary>
        public int semaine;

        /// <summary>Condition : vide, « detenu », « libre », « couple », « territoire&gt;=N », « territoire&lt;N ».</summary>
        public string condition;

        /// <summary>Texte si la condition tient.</summary>
        public string texte;

        /// <summary>Texte sinon (vide : le temps fort est sauté sans bruit).</summary>
        public string texteSinon;

        /// <summary>Variations appliquées quand le texte principal est raconté.</summary>
        public float foyer, usure, exposition, casier, pression, dettePerso;
    }

    /// <summary>Racine de recit.json.</summary>
    [System.Serializable]
    public class StoryFile
    {
        /// <summary>Temps forts, dans l'ordre du livre.</summary>
        public List<StoryBeat> temps;
    }
}
