// MARSEILLE — UI/DashboardPanel.cs
// Écran « Tableau de bord » (spec §12.3) : les 6 indicateurs, la prévision du prochain cycle,
// capacité et dette, les objectifs en cours, le bouton de validation du cycle.

using Marseille.Art;
using Marseille.Config;
using Marseille.Core;
using Marseille.Data;
using Marseille.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace Marseille.UI
{
    /// <summary>Tableau de bord.</summary>
    public partial class DashboardPanel : UIPanel
    {
        private IndicatorBar territory;
        private IndicatorBar treasury;
        private IndicatorBar effectifs;
        private IndicatorBar pressure;
        private IndicatorBar stability;
        private IndicatorBar exposure;
        private IndicatorBar ombre;
        private Text forecast;
        private Text network;
        private Text quests;
        private Text chapter;
        private Button readStory;
        private Button validate;
        private Button abandon;
        private Button retire;
        private bool confirmAbandon;
        private bool confirmRetire;

        /// <inheritdoc />
        public override string TabLabel { get { return "Bilan"; } }

        /// <inheritdoc />
        public override string TabIcon { get { return "tab_bilan"; } }

        /// <summary>Construit l'écran.</summary>
        /// <param name="config">Configuration.</param>
        protected override void Build(GameConfig config)
        {
            UiKit.Panel("Background", transform, config.uiBackground).raycastTarget = false;
            RectTransform col = UiKit.ScrollColumn(transform, config);
            UiKit.Label(col, "Le livre", config.uiFontSizes.x, config.uiWarning);
            chapter = MultiLine(col, 7, config);
            readStory = UiKit.MakeButton(col, "Lire", config.uiButton, OnReadStory, config);
            UiKit.Label(col, "Indicateurs", config.uiFontSizes.x, config.uiText);
            territory = IndicatorBar.Create(col, "Territoire", config, ArtLibrary.Indicator("territoire"));
            treasury = IndicatorBar.Create(col, "Trésorerie", config, ArtLibrary.Indicator("tresorerie"));
            effectifs = IndicatorBar.Create(col, "Effectifs", config, ArtLibrary.Indicator("effectifs"));
            pressure = IndicatorBar.Create(col, "Pression", config, ArtLibrary.Indicator("pression"));
            stability = IndicatorBar.Create(col, "Stabilité", config, ArtLibrary.Indicator("stabilite"));
            exposure = IndicatorBar.Create(col, "Exposition", config, ArtLibrary.Indicator("exposition"));
            ombre = IndicatorBar.Create(col, "Ombre", config, ArtLibrary.Indicator("ombre"));
            UiKit.Label(col, "Prochain cycle", config.uiFontSizes.x, config.uiText);
            forecast = MultiLine(col, 7, config);
            network = MultiLine(col, 3, config);
            BuildLife(col, config);
            UiKit.Label(col, "Objectifs", config.uiFontSizes.x, config.uiText);
            quests = MultiLine(col, 7, config);
            validate = UiKit.MakeButton(col, "Valider le cycle", config.uiAccent, OnValidate, config);
            retire = UiKit.MakeButton(col, "Se retirer", config.uiButton, OnRetire, config);
            abandon = UiKit.MakeButton(col, "Abandonner la partie", config.uiButton, OnAbandon, config);
        }

        /// <summary>Met à jour tout l'écran.</summary>
        public override void Refresh()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.HasGame || territory == null) return;
            GameConfig c = gm.Config;
            GameData d = gm.Data;
            IndicatorData ind = d.indicators;
            territory.Set(ind.territory / Mathf.Max(1f, c.victoryTerritory), ind.territory.ToString("0.0") + " % (victoire " + c.victoryTerritory.ToString("0") + " %)", false, c);
            treasury.Set(ind.treasury / Mathf.Max(1f, c.startingTreasury * 4f), UiText.Money(ind.treasury), false, c);
            int active = OperatorRules.ActiveCount(d);
            effectifs.Set(d.capacity > 0 ? (float)active / d.capacity : 0f, ind.effectifsAvailable + " dispo · " + active + "/" + d.capacity, false, c);
            pressure.Set(ind.pressure / 100f, ind.pressure.ToString("0"), true, c);
            stability.Set(ind.stability / 100f, ind.stability.ToString("0"), false, c);
            exposure.Set(ind.exposure / 100f, ind.exposure.ToString("0"), true, c);
            ombre.Set(d.shadow.ombre / 100f, ShadowRules.TierName(ShadowRules.Tier(d.shadow.ombre, c)) + " · " + d.shadow.ombre.ToString("0") + " · " + d.shadow.deaths + " mort(s)", true, c);
            forecast.text = ForecastText(d, c);
            network.text = NetworkText(d, c);
            quests.text = QuestsText(d, c);
            chapter.text = StoryRules.Summary(d, c);
            bool blocking = StoryRules.IsBlocking(d);
            if (readStory != null)
            {
                readStory.gameObject.SetActive(d.story.HasPending);
                UiKit.SetButtonText(readStory, blocking ? "Une décision t'attend" : "Lire la suite du livre");
                readStory.targetGraphic.color = blocking ? c.uiWarning : c.uiButton;
            }
            RefreshLife(d, c, gm.State == GameState.Planning);
            if (validate != null)
            {
                validate.interactable = gm.State == GameState.Planning && !blocking;
                UiKit.SetButtonText(validate, blocking ? "Décide d'abord (le livre)" : "Valider le cycle");
            }
            if (retire != null)
            {
                bool can = EndRules.CanRetire(d.currentCycle, c);
                retire.interactable = can && gm.State == GameState.Planning;
                UiKit.SetButtonText(retire, !can ? "Retraite possible à " + (c.lifeStartAge + c.lifeMinYears) + " ans" : confirmRetire ? "Confirmer la retraite" : "Se retirer à " + c.AgeAt(d.currentCycle) + " ans");
                retire.targetGraphic.color = confirmRetire ? c.uiAccent : c.uiButton;
            }
            if (abandon != null)
            {
                abandon.interactable = gm.State == GameState.Planning;
                UiKit.SetButtonText(abandon, confirmAbandon ? "Confirmer l'abandon" : "Abandonner la partie");
                abandon.targetGraphic.color = confirmAbandon ? c.uiNegative : c.uiButton;
            }
        }

        /// <summary>Texte sur plusieurs lignes, hauteur réservée.</summary>
        /// <param name="parent">Colonne.</param>
        /// <param name="lines">Nombre de lignes prévues.</param>
        /// <param name="config">Configuration.</param>
        /// <returns>Le texte.</returns>
        private static Text MultiLine(Transform parent, int lines, GameConfig config)
        {
            Text t = UiKit.Label(parent, string.Empty, config.uiFontSizes.z, config.uiText);
            t.alignment = TextAnchor.UpperLeft;
            UiKit.SetHeight(t.rectTransform, config.uiFontSizes.z * 1.25f * lines);
            return t;
        }

        /// <summary>Bouton « Abandonner » : il faut toucher deux fois.</summary>
        private void OnAbandon()
        {
            if (!confirmAbandon) { confirmAbandon = true; confirmRetire = false; Refresh(); return; }
            confirmAbandon = false;
            if (GameManager.Instance != null) GameManager.Instance.Abandon();
        }

        /// <summary>Bouton « Se retirer » : il faut toucher deux fois.</summary>
        private void OnRetire()
        {
            if (!confirmRetire) { confirmRetire = true; confirmAbandon = false; Refresh(); return; }
            confirmRetire = false;
            if (GameManager.Instance != null) GameManager.Instance.Retire();
        }

        /// <summary>Bouton « Lire » : rouvre la scène du livre en attente.</summary>
        private void OnReadStory()
        {
            StoryOverlay.ShowIfPending();
        }

        /// <summary>Bouton « Valider le cycle ».</summary>
        private void OnValidate()
        {
            confirmAbandon = false;
            confirmRetire = false;
            if (Manager != null) Manager.ValidateCycle();
        }
    }
}
