using System.Collections.Generic;
using DiscoverHumanBody.AR;
using DiscoverHumanBody.Audio;
using DiscoverHumanBody.Core;
using DiscoverHumanBody.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI.Screens
{
    public class ARScreen : AppScreen
    {
        ChapterData _chapter;

        TextMeshProUGUI _title;
        TextMeshProUGUI _pageLabel;
        TextMeshProUGUI _statusLabel;
        Image _statusDot;
        Image _statusPill;

        RectTransform _searchOverlay;
        RectTransform _chipContent;
        RectTransform _sheet;
        TextMeshProUGUI _organName;
        TextMeshProUGUI _organFunction;
        TextMeshProUGUI _organDescription;
        TextMeshProUGUI _organFact;
        TextMeshProUGUI _narrationLabel;
        RectTransform _skinButton;
        TextMeshProUGUI _skinLabel;

        OrganData _currentOrgan;

        protected override void Build()
        {
            // Root stays transparent: the AR camera renders behind the HUD.
            var topBar = UIFactory.Rect(Root, "TopBar");
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 250f);
            topBar.anchoredPosition = Vector2.zero;

            var topRow = UIFactory.Rect(topBar, "Row");
            UIFactory.Stretch(topRow, 28f, 28f, 18f, 150f);
            UIFactory.HLayout(topRow, UITheme.Space2, null, TextAnchor.MiddleLeft);

            UIFactory.IconButton(topRow, "\u2039", () => Shell.Back(), 88f);

            var titles = UIFactory.Rect(topRow, "Titles");
            UIFactory.VLayout(titles, 0f);
            UIFactory.Flexible(titles, 1f, 1f);
            _title = UIFactory.Text(titles, "Chapter", 36f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            _pageLabel = UIFactory.Text(titles, "Page 1", 22f, UITheme.TextSecondary);

            UIFactory.IconButton(topRow, "RESET", () =>
            {
                Shell.Presenter?.ActiveModel?.ResetPose();
            }, 96f, null, 20f);

            // ------------------------------------------------ status pill
            _statusPill = UIFactory.Panel(topBar, "Status", new Color(0.96f, 0.92f, 0.86f, 0.10f), 999f);
            var prt = _statusPill.rectTransform;
            prt.anchorMin = new Vector2(0.5f, 0f);
            prt.anchorMax = new Vector2(0.5f, 0f);
            prt.pivot = new Vector2(0.5f, 0f);
            prt.sizeDelta = new Vector2(520f, 56f);
            prt.anchoredPosition = new Vector2(0f, 6f);
            UIFactory.HLayout(_statusPill.transform, 12f, new RectOffset(22, 22, 0, 0), TextAnchor.MiddleCenter);

            _statusDot = UIFactory.Panel(_statusPill.transform, "Dot", UITheme.Warning, 0f);
            _statusDot.sprite = UISprites.Circle();
            UIFactory.Size(_statusDot, 18f, 18f);
            _statusDot.gameObject.AddComponent<PulseUI>().amplitude = 0.22f;

            _statusLabel = UIFactory.Text(_statusPill.transform, "SEARCHING FOR PAGE", 22f, UITheme.TextPrimary,
                TextAlignmentOptions.Center, FontStyles.Bold);
            _statusLabel.characterSpacing = 6f;

            // ------------------------------------------------ search overlay
            _searchOverlay = UIFactory.Rect(Root, "SearchOverlay");
            _searchOverlay.anchorMin = new Vector2(0.5f, 0.5f);
            _searchOverlay.anchorMax = new Vector2(0.5f, 0.5f);
            _searchOverlay.sizeDelta = new Vector2(760f, 700f);
            _searchOverlay.anchoredPosition = new Vector2(0f, 40f);
            UIFactory.AddGroup(_searchOverlay.gameObject);
            var overlayEntrance = _searchOverlay.gameObject.AddComponent<UIEntrance>();
            overlayEntrance.rise = 24f;
            overlayEntrance.duration = 0.30f;

            var overlayCard = UIFactory.Card(_searchOverlay, UITheme.RadiusLarge);
            // Card() returns the inner surface; its holder is the layout child and
            // must be stretched to the overlay, otherwise the card stays 100x100
            // and every label inside wraps to one character per line.
            UIFactory.Stretch((RectTransform)overlayCard.transform.parent);
            UIFactory.Stretch(overlayCard.rectTransform);

            var overlayBody = UIFactory.Rect(overlayCard.rectTransform, "Body");
            UIFactory.Stretch(overlayBody, 40f, 40f, 40f, 40f);
            UIFactory.VLayout(overlayBody, UITheme.Space3, null, TextAnchor.UpperCenter);

            var icon = UIFactory.Panel(overlayBody, "Icon", new Color(0.89f, 0.33f, 0.25f, 0.14f));
            icon.sprite = UISprites.SoftCircle();
            UIFactory.Size(icon, 148f, 148f);
            icon.rectTransform.SetParent(overlayBody, false);
            icon.gameObject.AddComponent<PulseUI>().amplitude = 0.045f;
            var iconText = UIFactory.Text(icon.transform, "\u25a1", 64f, UITheme.Accent, TextAlignmentOptions.Center);
            UIFactory.Stretch(iconText.rectTransform);
            iconText.verticalAlignment = VerticalAlignmentOptions.Middle;

            var heading = UIFactory.Text(overlayBody, "Point the camera at the page", 38f, UITheme.TextPrimary,
                TextAlignmentOptions.Center, FontStyles.Bold);
            UIFactory.Flexible(heading, 0f);

            var body = UIFactory.Text(overlayBody,
                "Hold the phone about 30 cm above the printed page and keep the whole illustration in frame. " +
                "Tracking starts automatically once the page is recognised.",
                26f, UITheme.TextSecondary, TextAlignmentOptions.Center);
            UIFactory.Flexible(body, 0f);

            // No preview/fallback path: the model appears only once the printed
            // page is recognised by Vuforia.

            // ------------------------------------------------ bottom chips
            var bottom = UIFactory.Rect(Root, "Bottom");
            bottom.anchorMin = new Vector2(0f, 0f);
            bottom.anchorMax = new Vector2(1f, 0f);
            bottom.pivot = new Vector2(0.5f, 0f);
            bottom.sizeDelta = new Vector2(0f, 210f);
            bottom.anchoredPosition = new Vector2(0f, 24f);

            var hint = UIFactory.Text(bottom, "Tap an organ  \u2022  drag to rotate  \u2022  pinch to zoom",
                22f, UITheme.TextSecondary, TextAlignmentOptions.Center);
            var hrt = hint.rectTransform;
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.sizeDelta = new Vector2(-56f, 40f);
            hrt.anchoredPosition = Vector2.zero;

            _chipContent = BuildChipStrip(bottom, out ScrollRect chipScroll);
            var csrt = chipScroll.GetComponent<RectTransform>();
            csrt.anchorMin = new Vector2(0f, 0f);
            csrt.anchorMax = new Vector2(1f, 0f);
            csrt.pivot = new Vector2(0.5f, 0f);
            csrt.sizeDelta = new Vector2(-56f, 96f);
            csrt.anchoredPosition = new Vector2(0f, 44f);

            _skinButton = BuildPillButton(bottom, "Skin on",
                () =>
                {
                    var model = Shell.Presenter?.ActiveModel;
                    if (model == null) return;
                    model.SetSkinVisible(!model.SkinVisible);
                    Refresh();
                }, out _skinLabel);
            _skinButton.gameObject.SetActive(false);
            var srt = _skinButton;
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(0f, 0f);
            srt.pivot = new Vector2(0f, 0f);
            srt.anchoredPosition = new Vector2(-2000f, 0f); // hidden until a skin mesh exists

            // ------------------------------------------------ learning sheet
            BuildSheet();
        }

        // ------------------------------------------------------------------ sheet

        void BuildSheet()
        {
            _sheet = UIFactory.Rect(Root, "LearningSheet");
            _sheet.anchorMin = new Vector2(0f, 0f);
            _sheet.anchorMax = new Vector2(1f, 0f);
            _sheet.pivot = new Vector2(0.5f, 0f);
            _sheet.sizeDelta = new Vector2(0f, 940f);
            _sheet.anchoredPosition = new Vector2(0f, -1000f);
            UIFactory.AddGroup(_sheet.gameObject);

            var card = UIFactory.Card(_sheet, UITheme.RadiusLarge, UITheme.Surface);
            var holder = (RectTransform)card.transform.parent;
            UIFactory.Stretch(holder);
            UIFactory.Stretch(card.rectTransform);

            var body = UIFactory.Rect(card.rectTransform, "Body");
            UIFactory.Stretch(body, 36f, 36f, 28f, 28f);
            UIFactory.VLayout(body, UITheme.Space2);

            var headerRow = UIFactory.Rect(body, "HeaderRow");
            UIFactory.HLayout(headerRow, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.Size(headerRow, height: 92f);

            var dot = UIFactory.Panel(headerRow, "Dot", UITheme.Accent, 0f);
            dot.sprite = UISprites.Circle();
            UIFactory.Size(dot, 22f, 22f);

            _organName = UIFactory.Text(headerRow, "Organ", 44f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            UIFactory.Flexible(_organName, 0f, 1f);

            UIFactory.IconButton(headerRow, "\u00d7", CloseSheet, 76f, null, 34f);

            UIFactory.Divider(body);

            var scroll = UIFactory.ScrollList(body, out RectTransform content);
            UIFactory.Flexible(scroll, 1f);
            UIFactory.VLayout(content, UITheme.Space3);

            _organFunction = Section(content, "FUNCTION");
            _organDescription = Section(content, "WHAT IT DOES");
            _organFact = Section(content, "DID YOU KNOW?");

            UIFactory.Spacer(body, UITheme.Space1);

            var narrate = UIFactory.Button(body, "Play narration", ToggleNarration, 86f, true, 28f);
            _narrationLabel = narrate.label;

            UIFactory.Button(body, "Close", CloseSheet, 80f, false, 26f);

            _sheet.gameObject.SetActive(false);
        }

        TextMeshProUGUI Section(Transform parent, string label)
        {
            var wrap = UIFactory.Rect(parent, "Section_" + label);
            UIFactory.VLayout(wrap, 6f);

            var l = UIFactory.Text(wrap, label, 20f, UITheme.AccentDim,
                TextAlignmentOptions.Left, FontStyles.Bold);
            l.characterSpacing = 8f;
            UIFactory.Size(l, height: 28f);

            var t = UIFactory.Text(wrap, "", 28f, UITheme.TextPrimary);
            t.textWrappingMode = TextWrappingModes.Normal;
            UIFactory.Flexible(t, 1f);
            return t;
        }

        // ------------------------------------------------------------------ helpers

        RectTransform BuildPillButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick,
            out TextMeshProUGUI labelText)
        {
            var root = UIFactory.Rect(parent, "Pill_" + label);
            var bg = UIFactory.Panel(root, "Bg", new Color(1f, 1f, 1f, 0.12f), 999f);
            UIFactory.Stretch(bg.rectTransform);

            var h = UIFactory.HLayout(root, 0f, new RectOffset(24, 24, 0, 0), TextAnchor.MiddleCenter);
            h.childControlWidth = false;

            labelText = UIFactory.Text(root, label, 24f, UITheme.TextPrimary,
                TextAlignmentOptions.Center, FontStyles.Bold);
            labelText.verticalAlignment = VerticalAlignmentOptions.Middle;

            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 76f;
            le.minHeight = 76f;

            var fitter = root.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(onClick);
            btn.onClick.AddListener(() => AudioManager.Instance?.PlaySfx(SfxId.Button));
            root.gameObject.AddComponent<UIButtonFeedback>().Bind(btn);

            return root;
        }

        RectTransform BuildChipStrip(Transform parent, out ScrollRect scroll)
        {
            var root = UIFactory.Rect(parent, "ChipStrip");
            scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.elasticity = 0.1f;
            scroll.inertia = true;
            scroll.scrollSensitivity = 30f;

            var viewport = UIFactory.Panel(root, "Viewport", new Color(0f, 0f, 0f, 0f));
            UIFactory.Stretch(viewport.rectTransform);
            viewport.raycastTarget = true;
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = UIFactory.Rect(viewport.transform, "Content");
            content.anchorMin = new Vector2(0f, 0f);
            content.anchorMax = new Vector2(0f, 1f);
            content.pivot = new Vector2(0f, 0.5f);
            content.sizeDelta = new Vector2(0f, 0f);
            content.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            var h = UIFactory.HLayout(content, 12f, new RectOffset(4, 4, 0, 0), TextAnchor.MiddleLeft);
            h.childForceExpandWidth = false;

            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport.rectTransform;
            scroll.content = content;
            return content;
        }

        void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
                Object.Destroy(parent.GetChild(i).gameObject);
        }

        // ------------------------------------------------------------------ lifecycle

        public override void OnShow()
        {
            // Let the Vuforia camera feed show through on the AR screen.
            Shell.SetBackgroundVisible(false);

            var presenter = Shell.Presenter;
            if (presenter != null)
            {
                presenter.ChapterChanged += OnChapterChanged;
                presenter.TrackingChanged += OnTrackingChanged;
                presenter.OrganTapped += OnOrganTapped;
            }
            Refresh();
        }

        public override void OnHide()
        {
            Shell.SetBackgroundVisible(true);

            var presenter = Shell.Presenter;
            if (presenter != null)
            {
                presenter.ChapterChanged -= OnChapterChanged;
                presenter.TrackingChanged -= OnTrackingChanged;
                presenter.OrganTapped -= OnOrganTapped;
            }
            CloseSheet();
            CloseSearchOverlay();
        }

        void OnChapterChanged(ChapterData chapter) => Refresh();

        void OnTrackingChanged(bool found)
        {
            UpdateStatus();
            if (found) CloseSearchOverlay();
            else OpenSearchOverlay();
        }

        void OnOrganTapped(OrganData organ) => OpenOrgan(organ);

        // ------------------------------------------------------------------ refresh

        public void Refresh()
        {
            var presenter = Shell.Presenter;
            _chapter = presenter != null ? presenter.ActiveChapter : null;
            if (_chapter == null) return;

            _title.text = _chapter.title;
            _pageLabel.text = "Page " + _chapter.pageNumber + "  \u2022  " + _chapter.organs.Count + " organs";

            UpdateStatus();
            RebuildChips();

            var model = presenter.ActiveModel;
            bool hasSkin = model != null && model.HasSkin;
            if (_skinButton != null)
            {
                _skinButton.gameObject.SetActive(hasSkin);
                if (hasSkin)
                {
                    _skinLabel.text = model.SkinVisible ? "Skin on" : "Skin off";
                    var srt = _skinButton;
                    srt.anchorMin = new Vector2(1f, 0.5f);
                    srt.anchorMax = new Vector2(1f, 0.5f);
                    srt.pivot = new Vector2(1f, 0.5f);
                    srt.anchoredPosition = new Vector2(-24f, -140f);
                }
            }

            if (!presenter.IsTracking) OpenSearchOverlay();
        }

        void UpdateStatus()
        {
            var presenter = Shell.Presenter;
            if (presenter == null) return;

            bool tracking = presenter.IsTracking;

            if (tracking)
            {
                _statusLabel.text = "PAGE TRACKED";
                _statusDot.color = UITheme.Success;
            }
            else
            {
                _statusLabel.text = "SEARCHING FOR PAGE";
                _statusDot.color = UITheme.Warning;
            }
        }

        void RebuildChips()
        {
            if (_chipContent == null || _chapter == null) return;
            ClearChildren(_chipContent);

            for (int i = 0; i < _chapter.organs.Count; i++)
            {
                OrganData organ = _chapter.organs[i];
                string id = organ.id;
                var chip = MakeChip(_chipContent, organ.displayName, () => SelectOrgan(id));
            }
        }

        RectTransform MakeChip(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            var root = UIFactory.Rect(parent, "Chip_" + label);
            var bg = UIFactory.Panel(root, "Bg", new Color(1f, 1f, 1f, 0.10f), 999f);
            UIFactory.Stretch(bg.rectTransform);

            var text = UIFactory.Text(root, label, 24f, UITheme.TextPrimary, TextAlignmentOptions.Center);
            text.verticalAlignment = VerticalAlignmentOptions.Middle;

            var h = UIFactory.HLayout(root, 0f, new RectOffset(26, 26, 0, 0), TextAnchor.MiddleCenter);
            h.childControlWidth = false;
            h.childControlHeight = false;

            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 84f;
            le.minHeight = 84f;

            var fitter = root.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(onClick);
            btn.onClick.AddListener(() => AudioManager.Instance?.PlaySfx(SfxId.Button));
            root.gameObject.AddComponent<UIButtonFeedback>().Bind(btn);
            return root;
        }

        // ------------------------------------------------------------------ organ sheet

        void SelectOrgan(string organId)
        {
            var model = Shell.Presenter?.ActiveModel;
            if (model == null || _chapter == null) return;
            OrganData organ = _chapter.GetOrgan(organId);
            if (organ == null) return;
            model.Select(organ);
        }

        void OpenOrgan(OrganData organ)
        {
            if (organ == null) return;
            _currentOrgan = organ;

            _organName.text = organ.displayName;
            _organFunction.text = organ.function;
            _organDescription.text = organ.description;
            _organFact.text = organ.fact;

            _sheet.gameObject.SetActive(true);
            _sheet.anchoredPosition = new Vector2(0f, -90f);
            var group = UIFactory.AddGroup(_sheet.gameObject);
            group.alpha = 0f;
            Shell.StartCoroutine(AnimateSheetIn(group));

            Shell.NoteOrganVisited(_chapter, organ);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.NarrationStateChanged -= OnNarrationState;
                AudioManager.Instance.NarrationStateChanged += OnNarrationState;
                if (!string.IsNullOrEmpty(organ.narration))
                    AudioManager.Instance.PlayNarration(organ.narration);
            }
            UpdateNarrationLabel();
        }

        System.Collections.IEnumerator AnimateSheetIn(CanvasGroup group)
        {
            const float duration = 0.26f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                float ease = 1f - (1f - k) * (1f - k) * (1f - k);
                _sheet.anchoredPosition = new Vector2(0f, Mathf.Lerp(-90f, 0f, ease));
                group.alpha = ease;
                yield return null;
            }
            _sheet.anchoredPosition = Vector2.zero;
            group.alpha = 1f;
        }

        void CloseSheet()
        {
            if (_sheet != null) _sheet.gameObject.SetActive(false);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopNarration();
                AudioManager.Instance.NarrationStateChanged -= OnNarrationState;
            }
            _currentOrgan = null;
            Shell.Presenter?.ActiveModel?.ClearSelection();
        }

        void ToggleNarration()
        {
            var audio = AudioManager.Instance;
            if (audio == null || _currentOrgan == null) return;

            if (audio.IsNarrating)
            {
                audio.StopNarration();
            }
            else
            {
                audio.PlayNarration(_currentOrgan.narration, true);
            }
            UpdateNarrationLabel();
        }

        void OnNarrationState(bool playing) => UpdateNarrationLabel();

        void UpdateNarrationLabel()
        {
            if (_narrationLabel == null) return;
            bool playing = AudioManager.Instance != null && AudioManager.Instance.IsNarrating;
            _narrationLabel.text = playing ? "Stop narration" : "Play narration";
        }

        void OpenSearchOverlay()
        {
            if (_searchOverlay != null) _searchOverlay.gameObject.SetActive(true);
        }

        void CloseSearchOverlay()
        {
            if (_searchOverlay != null) _searchOverlay.gameObject.SetActive(false);
        }
    }
}
