using DiscoverHumanBody.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI.Screens
{
    public class MainMenuScreen : AppScreen
    {
        TextMeshProUGUI _progressLabel;
        Image _progressFill;

        protected override void Build()
        {
            UIFactory.Background(Root, UITheme.BackgroundTop, UITheme.Background);

            var content = UIFactory.Rect(Root, "Content");
            UIFactory.Stretch(content, 56f, 56f, 72f, 56f);

            var glow = UIFactory.Panel(Root, "Glow", new Color(0.89f, 0.33f, 0.25f, 0.10f));
            glow.sprite = UISprites.SoftCircle();
            var grt = glow.rectTransform;
            grt.anchorMin = new Vector2(1f, 1f);
            grt.anchorMax = new Vector2(1f, 1f);
            grt.sizeDelta = new Vector2(900f, 900f);
            grt.anchoredPosition = new Vector2(240f, -200f);
            glow.raycastTarget = false;
            glow.gameObject.AddComponent<PulseUI>().amplitude = 0.05f;

            UIFactory.VLayout(content, UITheme.Space3);

            var chipRow = UIFactory.Rect(content, "ChipRow");
            UIFactory.HLayout(chipRow, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.Chip(chipRow, "AR ANATOMY", UITheme.Accent);

            var title = UIFactory.Text(content, "Discover the\nHuman Body", 68f, UITheme.TextPrimary,
                TextAlignmentOptions.TopLeft, FontStyles.Bold);
            title.lineSpacing = 4f;

            var subtitle = UIFactory.Text(content,
                "Point your phone at a page and the anatomy model rises off the paper.",
                30f, UITheme.TextSecondary);

            UIFactory.Spacer(content, UITheme.Space2);

            // ------------------------------------------------ progress card
            var card = UIFactory.Card(content, UITheme.RadiusLarge);
            var cardRect = card.rectTransform;
            UIFactory.Size(card.transform.parent, height: 210f);
            var cardCol = UIFactory.Rect(cardRect, "Body");
            UIFactory.Stretch(cardCol, 32f, 32f, 28f, 28f);
            UIFactory.VLayout(cardCol, UITheme.Space2);

            var row = UIFactory.Rect(cardCol, "Row");
            UIFactory.HLayout(row, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.Size(row, height: 40f);

            _progressLabel = UIFactory.Text(row, "0 of 3 chapters explored", 28f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            UIFactory.Flexible(_progressLabel, 0f, 1f);

            var pct = UIFactory.Text(row, "0%", 28f, UITheme.Accent, TextAlignmentOptions.Right, FontStyles.Bold);
            UIFactory.Size(pct, width: 90f);

            var track = UIFactory.Panel(cardCol, "Track", new Color(1f, 1f, 1f, 0.08f), 999f);
            UIFactory.Size(track, height: 16f);

            _progressFill = UIFactory.Panel(track.transform, "Fill", UITheme.Accent, 999f);
            var frt = _progressFill.rectTransform;
            frt.anchorMin = new Vector2(0f, 0f);
            frt.anchorMax = new Vector2(0f, 1f);
            frt.offsetMin = Vector2.zero;
            frt.offsetMax = Vector2.zero;
            frt.sizeDelta = new Vector2(0f, 0f);

            var hint = UIFactory.Text(cardCol, "Your progress is saved on this device.", 24f, UITheme.TextSecondary);

            UIFactory.Spacer(content, UITheme.Space2);

            UIFactory.Button(content, "Start Exploring", () => Shell.GoTo("library"));
            UIFactory.Button(content, "Quick Scan", () => Shell.OpenChapter(AppSettings.LastChapterId), primary: false);
            UIFactory.Button(content, "Take the Quiz", () => Shell.GoTo("quiz"), primary: false);

            UIFactory.Flexible(UIFactory.Rect(content, "Filler"), 1f);

            var footer = UIFactory.Rect(content, "Footer");
            UIFactory.HLayout(footer, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.Size(footer, height: 96f);

            UIFactory.IconButton(footer, "\u2026", () => Shell.GoTo("settings"), 88f);
            var credit = UIFactory.Text(footer, "3D models: Grab3D (CC0)", 22f, UITheme.TextSecondary,
                TextAlignmentOptions.Right);
            UIFactory.Flexible(credit, 0f, 1f);
        }

        public override void OnShow()
        {
            int done = Shell.CompletedChapters;
            int total = Mathf.Max(1, Shell.TotalChapters);
            if (_progressLabel != null)
            {
                _progressLabel.text = done + " of " + total + " chapters explored";
            }
            if (_progressFill != null)
            {
                float ratio = Mathf.Clamp01(done / (float)total);
                var rt = _progressFill.rectTransform;
                rt.anchorMax = new Vector2(ratio, 1f);
            }
            _ = Shell.Database; // keep the database warm
        }
    }
}
