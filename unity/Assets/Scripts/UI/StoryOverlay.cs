// MARSEILLE — UI/StoryOverlay.cs
// Scènes plein écran du livre (design/28-recit-dans-le-jeu.md) : titre du chapitre et lieu, illustration
// facultative (Resources/Illustrations/<id>), pages de texte une par une, puis la décision clé s'il y en a une.
// S'ouvre au lancement d'une partie, au rechargement et au retour en planification quand une scène attend.

using Marseille.Config;
using Marseille.Core;
using Marseille.Data;
using Marseille.Systems;
using UnityEngine;

namespace Marseille.UI
{
    /// <summary>Fenêtre des scènes du livre.</summary>
    public class StoryOverlay : UIOverlay
    {
        [Tooltip("Hauteur de l'illustration, en multiples de la hauteur d'un bouton.")]
        [SerializeField, Min(1f)] private float imageHeightInButtons = 5f;

        private static StoryOverlay current;
        private int page;

        /// <summary>Ouvre la fenêtre si une scène ou une décision attend (bouton « Lire » du tableau de bord).</summary>
        public static void ShowIfPending()
        {
            if (current != null) current.TryShow();
        }

        /// <summary>Abonnements.</summary>
        protected override void OnInitialized()
        {
            current = this;
            EventBus.OnGameLoaded += TryShow;
            EventBus.OnStateChanged += OnStateChanged;
        }

        /// <summary>Désabonnements.</summary>
        private void OnDestroy()
        {
            EventBus.OnGameLoaded -= TryShow;
            EventBus.OnStateChanged -= OnStateChanged;
            if (current == this) current = null;
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Planning) TryShow();
        }

        private void TryShow()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.HasGame || gm.State == GameState.GameOver || !gm.Data.story.HasPending) return;
            page = 0;
            Open();
            Render();
        }

        private void Render()
        {
            GameManager gm = GameManager.Instance;
            GameConfig c = Config;
            if (gm == null || c == null) { Close(); return; }
            StoryState s = gm.Data.story;
            int count = s.pendingPages != null ? s.pendingPages.Count : 0;
            ClearContent();
            if (!string.IsNullOrEmpty(s.pendingTitle)) UiKit.Flow(Body, s.pendingTitle, c.uiFontSizes.x, c.uiWarning);
            if (!string.IsNullOrEmpty(s.pendingImage))
                UiKit.Picture(Body, Resources.Load<Sprite>("Illustrations/" + s.pendingImage), c.uiButtonHeight * imageHeightInButtons);
            if (page < count)
            {
                UiKit.Flow(Body, s.pendingPages[page], c.uiFontSizes.y, c.uiText);
                bool last = page == count - 1;
                if (!last || StoryRules.IsBlocking(gm.Data)) FooterButton("Suite", c.uiAccent, Next);
                else FooterButton("Fermer", c.uiAccent, Finish);
                return;
            }
            StoryDecision d = PendingDecision(gm.Data);
            if (d == null) { Finish(); return; }
            UiKit.Flow(Body, d.question, c.uiFontSizes.y, c.uiWarning);
            for (int i = 0; i < d.options.Count; i++)
            {
                int index = i;
                FooterButton(d.options[i].libelle, i == 0 ? c.uiAccent : c.uiButton, () => Choose(index));
            }
        }

        private void Next()
        {
            page++;
            Render();
        }

        private void Choose(int option)
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.ChooseStory(option)) return;
            page = 0;
            if (gm.Data.story.HasPending) Render();
            else Close();
        }

        private void Finish()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null) gm.AcknowledgeStory();
            Close();
        }

        private static StoryDecision PendingDecision(GameData data)
        {
            int i = data.story.pendingDecision;
            var list = StoryRules.Chapters();
            if (i < 0 || i >= list.Count) return null;
            StoryDecision d = list[i].decision;
            return d != null && d.options != null && d.options.Count > 0 ? d : null;
        }
    }
}
