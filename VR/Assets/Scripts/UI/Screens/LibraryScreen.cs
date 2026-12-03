using DiscoverHumanBody.Core;
using DiscoverHumanBody.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI.Screens
{
    public class LibraryScreen : AppScreen
    {
        RectTransform _list;
        TextMeshProUGUI _header;
        readonly System.Collections.Generic.List<CanvasGroup> _cards = new System.Collections.Generic.List<CanvasGroup>();

        protected override void Build()
        {
            UIFactory.Background(Root, UITheme.BackgroundTop, UITheme.Background);

            var header = UIFactory.Rect(Root, "Header");
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(0f, 210f);
            header.anchoredPosition = Vector2.zero;

            var headerRow = UIFactory.Rect(header, "Row");
            UIFactory.Stretch(headerRow, 40f, 40f, 20f, 100f);
            UIFactory.HLayout(headerRow, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.IconButton(headerRow, "\u2039", () => Shell.Back(), 88f);

            var titleCol = UIFactory.Rect(headerRow, "Titles");
            UIFactory.VLayout(titleCol, 2f);
            UIFactory.Flexible(titleCol, 1f, 1f);
            UIFactory.Text(titleCol, "Chapter Library", 46f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            _header = UIFactory.Text(titleCol, "3 augmented chapters", 26f, UITheme.TextSecondary);

            var scroll = UIFactory.ScrollList(Root, out _list);
            var srt = scroll.GetComponent<RectTransform>();
            UIFactory.Stretch(srt, 40f, 40f, 210f, 40f);
            UIFactory.VLayout(_list, UITheme.Space3);

            BuildCards();
        }

        void BuildCards()
        {
            var chapters = Shell.Database.chapters;
            for (int i = 0; i < chapters.Count; i++)
            {
                ChapterData chapter = chapters[i];
                var card = UIFactory.Card(_list, UITheme.RadiusLarge);
                UIFactory.Size(card.transform.parent, height: 300f);
                var group = UIFactory.AddGroup(card.transform.parent.gameObject);
                _cards.Add(group);

                Color accent = string.IsNullOrEmpty(chapter.accent) ? UITheme.Accent : UITheme.Hex(chapter.accent);

                // Thin colour spine, like a tab on an anatomy atlas.
                var spine = UIFactory.Panel(card.transform.parent, "AccentSpine", accent, 4f);
                var sprt = spine.rectTransform;
                sprt.anchorMin = new Vector2(0f, 0f);
                sprt.anchorMax = new Vector2(0f, 1f);
                sprt.pivot = new Vector2(0f, 0.5f);
                sprt.sizeDelta = new Vector2(8f, -44f);
                sprt.anchoredPosition = new Vector2(2f, 0f);
                spine.raycastTarget = false;

                var body = UIFactory.Rect(card.rectTransform, "Body");
                UIFactory.Stretch(body, 28f, 28f, 26f, 26f);
                UIFactory.HLayout(body, UITheme.Space3, null, TextAnchor.UpperLeft);

                // thumbnail
                var thumb = UIFactory.Panel(body, "Thumb", UITheme.Hex("1D1512"), UITheme.RadiusMedium);
                UIFactory.Size(thumb, 200f, 200f);
                thumb.raycastTarget = false;

                Sprite thumbSprite = Resources.Load<Sprite>("UI/chapter_" + chapter.id);
                if (thumbSprite != null)
                {
                    thumb.sprite = thumbSprite;
                    thumb.type = Image.Type.Simple;
                }
                else
                {
                    var circle = UIFactory.Panel(thumb.transform, "Dot", new Color(accent.r, accent.g, accent.b, 0.18f));
                    circle.sprite = UISprites.Circle();
                    var crt = circle.rectTransform;
                    crt.anchorMin = new Vector2(0.5f, 0.5f);
                    crt.anchorMax = new Vector2(0.5f, 0.5f);
                    crt.sizeDelta = new Vector2(120f, 120f);
                    circle.raycastTarget = false;

                    var num = UIFactory.Text(circle.transform, (i + 1).ToString("00"), 48f, accent,
                        TextAlignmentOptions.Center, FontStyles.Bold);
                    UIFactory.Stretch(num.rectTransform);
                    num.verticalAlignment = VerticalAlignmentOptions.Middle;
                }

                // text column
                var col = UIFactory.Rect(body, "Col");
                UIFactory.VLayout(col, 8f);
                UIFactory.Flexible(col, 1f, 1f);

                var meta = UIFactory.Rect(col, "Meta");
                UIFactory.HLayout(meta, 10f, null, TextAnchor.MiddleLeft);
                UIFactory.Size(meta, height: 44f);

                UIFactory.Chip(meta, "PAGE " + chapter.pageNumber, UITheme.AccentDim, 20f);
                var status = UIFactory.Text(meta, AppSettings.IsChapterComplete(chapter.id) ? "EXPLORED" : "NEW",
                    20f, AppSettings.IsChapterComplete(chapter.id) ? UITheme.Success : UITheme.TextSecondary,
                    TextAlignmentOptions.Right, FontStyles.Bold);
                UIFactory.Flexible(status, 0f, 1f);

                UIFactory.Text(col, chapter.title, 40f, UITheme.TextPrimary,
                    TextAlignmentOptions.Left, FontStyles.Bold);

                var desc = UIFactory.Text(col, chapter.description, 24f, UITheme.TextSecondary);
                desc.textWrappingMode = TextWrappingModes.Normal;
                desc.maxVisibleLines = 3;
                UIFactory.Flexible(desc, 1f);

                var cta = UIFactory.Text(col, "Open in AR  \u203a", 26f, UITheme.Accent,
                    TextAlignmentOptions.Left, FontStyles.Bold);

                var btn = card.transform.parent.gameObject.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                btn.targetGraphic = card;
                string id = chapter.id;
                btn.onClick.AddListener(() => Shell.OpenChapter(id));
                card.transform.parent.gameObject.AddComponent<UIButtonFeedback>().Bind(btn);
            }
        }

        public override void OnShow()
        {
            if (_header != null)
                _header.text = Shell.Database.chapters.Count + " augmented chapters \u2022 scan the matching page";
        }
    }
}
