// MARSEILLE — Data/StoryData.cs
// La campagne du livre (design/28-recit-dans-le-jeu.md) : la partie avance de chapitre en chapitre.
// Un chapitre s'ouvre à un âge minimal, montre ses scènes, fixe des objectifs de gestion, peut poser une
// décision clé, puis se clôt quand les objectifs sont atteints. Contenu : Resources/Data/chapitres.json.

using System.Collections.Generic;

namespace Marseille.Data
{
    /// <summary>Où en est la campagne (sauvegarde version 7).</summary>
    [System.Serializable]
    public struct StoryState
    {
        /// <summary>Index du chapitre en cours dans chapitres.json (-1 : rien d'ouvert encore).</summary>
        public int chapter;

        /// <summary>Le chapitre en cours est-il ouvert (scènes montrées, objectifs actifs) ?</summary>
        public bool chapterOpen;

        /// <summary>Cycle d'ouverture du chapitre en cours.</summary>
        public int openedCycle;

        /// <summary>Le livre est-il terminé ?</summary>
        public bool finished;

        /// <summary>Drapeaux posés par les décisions (ex. « cle », « benhamou »).</summary>
        public List<string> flags;

        /// <summary>Titre de la scène en attente d'affichage.</summary>
        public string pendingTitle;

        /// <summary>Illustration de la scène en attente (Resources/Illustrations/…), vide si aucune.</summary>
        public string pendingImage;

        /// <summary>Pages de texte en attente d'affichage.</summary>
        public List<string> pendingPages;

        /// <summary>Index du chapitre dont la décision attend le joueur (-1 : aucune). Bloque la validation du cycle.</summary>
        public int pendingDecision;

        /// <summary>État de départ.</summary>
        /// <returns>L'état initialisé.</returns>
        public static StoryState Create()
        {
            return new StoryState
            {
                chapter = -1,
                flags = new List<string>(),
                pendingPages = new List<string>(),
                pendingTitle = string.Empty,
                pendingImage = string.Empty,
                pendingDecision = -1
            };
        }

        /// <summary>Le drapeau est-il posé ?</summary>
        /// <param name="flag">Drapeau.</param>
        /// <returns>Vrai si posé.</returns>
        public bool HasFlag(string flag)
        {
            return flags != null && flags.Contains(flag);
        }

        /// <summary>Une scène attend-elle d'être lue ?</summary>
        public bool HasPending { get { return (pendingPages != null && pendingPages.Count > 0) || pendingDecision >= 0; } }
    }

    /// <summary>Effets communs (scène, option de décision, récompense).</summary>
    [System.Serializable]
    public class StoryEffects
    {
        /// <summary>Variations des jauges de vie (0-100).</summary>
        public float foyer, usure, exposition, casier;

        /// <summary>Variation de la pression policière (0-100).</summary>
        public float pression;

        /// <summary>Variation de la dette personnelle (€).</summary>
        public float dettePerso;

        /// <summary>Variation de la trésorerie (€).</summary>
        public float argent;

        /// <summary>Capacité d'opérateurs gagnée.</summary>
        public int capacite;

        /// <summary>Ouvre une zone voisine verrouillée.</summary>
        public bool ouvrirZone;
    }

    /// <summary>Une page de texte, éventuellement conditionnelle, avec ses effets.</summary>
    [System.Serializable]
    public class StoryScene
    {
        /// <summary>Texte (deuxième personne, comme le journal).</summary>
        public string texte;

        /// <summary>Condition (vide : toujours). Voir StoryRules.Holds.</summary>
        public string si;

        /// <summary>Effets quand la page est retenue.</summary>
        public StoryEffects effets;
    }

    /// <summary>Un objectif de gestion d'un chapitre (mesuré par QuestRules.Progress).</summary>
    [System.Serializable]
    public class StoryObjective
    {
        /// <summary>Nom d'une valeur de QuestObjectiveType (ex. « Territory », « OpenCharbons »).</summary>
        public string type;

        /// <summary>Valeur à atteindre.</summary>
        public float cible;

        /// <summary>Seuil (contrôle ou connaissance) selon le type.</summary>
        public float seuil;

        /// <summary>Libellé affiché.</summary>
        public string libelle;
    }

    /// <summary>Une option d'une décision clé.</summary>
    [System.Serializable]
    public class StoryOption
    {
        /// <summary>Bouton.</summary>
        public string libelle;

        /// <summary>Ce qui se passe (affiché après le choix).</summary>
        public string texte;

        /// <summary>Drapeau posé.</summary>
        public string drapeau;

        /// <summary>Vrai pour l'option suivie par le livre.</summary>
        public bool livre;

        /// <summary>Effets.</summary>
        public StoryEffects effets;
    }

    /// <summary>Une décision clé.</summary>
    [System.Serializable]
    public class StoryDecision
    {
        /// <summary>Identifiant (vide : pas de décision).</summary>
        public string id;

        /// <summary>Question.</summary>
        public string question;

        /// <summary>Options (2).</summary>
        public List<StoryOption> options;
    }

    /// <summary>Un chapitre jouable.</summary>
    [System.Serializable]
    public class StoryChapter
    {
        public string id;
        public int numero;
        public string titre;
        public string partie;
        public string lieu;
        public string illustration;

        /// <summary>Âge minimal pour ouvrir le chapitre.</summary>
        public int ageMin;

        /// <summary>Semaines minimales avant de pouvoir clore le chapitre.</summary>
        public int semainesMin;

        /// <summary>Pages montrées à l'ouverture.</summary>
        public List<StoryScene> ouverture;

        /// <summary>Décision posée après l'ouverture (id vide : aucune).</summary>
        public StoryDecision decision;

        /// <summary>Objectifs à atteindre pour clore.</summary>
        public List<StoryObjective> objectifs;

        /// <summary>Pages montrées à la clôture.</summary>
        public List<StoryScene> cloture;

        /// <summary>Récompense de clôture.</summary>
        public StoryEffects recompense;
    }

    /// <summary>Racine de chapitres.json.</summary>
    [System.Serializable]
    public class StoryCampaign
    {
        public List<StoryChapter> chapitres;
    }
}
