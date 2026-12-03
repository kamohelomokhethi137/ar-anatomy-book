using System;
using DiscoverHumanBody.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI
{
    /// <summary>
    /// Small declarative UI toolkit: every screen is composed from these helpers so
    /// spacing, radius, colour and touch targets stay consistent across the app.
    /// </summary>
    public static class UIFactory
    {
        public const int ReferenceWidth = 1080;
        public const int ReferenceHeight = 1920;

        static TMP_FontAsset _font;

        public static TMP_FontAsset Font
        {
            get
            {
                if (_font != null) return _font;
                _font = TMP_Settings.defaultFontAsset;
                if (_font == null)
                    Debug.LogError("[UIFactory] No default TMP font asset. Import TMP Essential Resources.");
                return _font;
            }
        }

        // ---------------------------------------------------------------- canvas

        public static Canvas CreateCanvas(string name = "UICanvas", bool withEventSystem = true)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (withEventSystem) EnsureEventSystem();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
#if UNITY_2023_1_OR_NEWER
            var moduleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (moduleType != null) go.AddComponent(moduleType);
            else go.AddComponent<StandaloneInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
#pragma warning disable 0162
            if (go.GetComponent<BaseInputModule>() == null) go.AddComponent<StandaloneInputModule>();
#pragma warning restore 0162
        }

        /// <summary>Full-screen background with a subtle vertical gradient and drifting cells.</summary>
        public static Image Background(Transform parent, Color? top = null, Color? bottom = null)
        {
            var img = Panel(parent, "Background", top ?? UITheme.BackgroundTop);
            var rt = img.rectTransform;
            Stretch(rt);
            img.sprite = UISprites.VerticalGradient(top ?? UITheme.BackgroundTop, bottom ?? UITheme.Background);
            img.type = Image.Type.Simple;
            img.raycastTarget = false;
            BackdropCells.Attach(rt);
            return img;
        }

        public static void Stretch(RectTransform rt, float left = 0, float right = 0, float top = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        // ---------------------------------------------------------------- primitives

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static Image Panel(Transform parent, string name, Color? color = null, float radius = 0f)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color ?? Color.white;
            if (radius > 0f)
            {
                img.sprite = UISprites.RoundedRect(radius);
                img.type = Image.Type.Sliced;
            }
            return img;
        }

        /// <summary>Rounded surface card with a hairline border and optional soft shadow.</summary>
        public static Image Card(Transform parent, float radius = UITheme.RadiusLarge, Color? fill = null, bool shadow = true)
        {
            var holder = Rect(parent, "Card");
            if (shadow)
            {
                var sh = Panel(holder, "Shadow", new Color(0f, 0f, 0f, 0.28f), radius);
                var srt = sh.rectTransform;
                Stretch(srt, 0, 0, 6, -6);
                sh.raycastTarget = false;
            }
            var card = Panel(holder, "Surface", fill ?? UITheme.Surface, radius);
            Stretch(card.rectTransform);
            card.raycastTarget = true;

            var border = Panel(card.rectTransform, "Border", UITheme.Border, radius);
            Stretch(border.rectTransform);
            border.sprite = UISprites.RoundedRect(radius, 2, UITheme.Border);
            border.type = Image.Type.Sliced;
            border.raycastTarget = false;
            return card;
        }

        public static TextMeshProUGUI Text(
            Transform parent,
            string content,
            float size = 34f,
            Color? color = null,
            TextAlignmentOptions align = TextAlignmentOptions.TopLeft,
            FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.font = Font;
            tmp.text = content;
            tmp.fontSize = size;
            tmp.color = color ?? UITheme.TextPrimary;
            tmp.alignment = align;
            tmp.fontStyle = style;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static TextMeshProUGUI Label(Transform parent, string content, float size = 28f, Color? color = null)
        {
            var t = Text(parent, content, size, color ?? UITheme.TextSecondary);
            t.alignment = TextAlignmentOptions.Left;
            return t;
        }

        public static TextMeshProUGUI Title(Transform parent, string content, float size = 46f)
        {
            var t = Text(parent, content, size, UITheme.TextPrimary, TextAlignmentOptions.Left, FontStyles.Bold);
            return t;
        }

        // ---------------------------------------------------------------- layout

        public static VerticalLayoutGroup VLayout(Transform parent, float spacing = UITheme.Space2,
            RectOffset padding = null, TextAnchor align = TextAnchor.UpperLeft, bool controlHeight = true)
        {
            var go = parent.gameObject;
            var v = go.GetComponent<VerticalLayoutGroup>();
            if (v == null) v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = padding ?? new RectOffset(0, 0, 0, 0);
            v.childAlignment = align;
            v.childControlWidth = true;
            v.childControlHeight = controlHeight;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HLayout(Transform parent, float spacing = UITheme.Space2,
            RectOffset padding = null, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var go = parent.gameObject;
            var h = go.GetComponent<HorizontalLayoutGroup>();
            if (h == null) h = go.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.padding = padding ?? new RectOffset(0, 0, 0, 0);
            h.childAlignment = align;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            return h;
        }

        public static LayoutElement Size(Component target, float width = -1, float height = -1,
            float minHeight = -1, float flexibleWidth = -1)
        {
            var le = target.GetComponent<LayoutElement>();
            if (le == null) le = target.gameObject.AddComponent<LayoutElement>();
            if (width >= 0) { le.preferredWidth = width; le.minWidth = width; }
            if (height >= 0) { le.preferredHeight = height; le.minHeight = height; }
            if (minHeight >= 0) le.minHeight = minHeight;
            if (flexibleWidth >= 0) le.flexibleWidth = flexibleWidth;
            return le;
        }

        public static LayoutElement Flexible(Component target, float flexibleHeight = -1, float flexibleWidth = -1)
        {
            var le = target.GetComponent<LayoutElement>();
            if (le == null) le = target.gameObject.AddComponent<LayoutElement>();
            if (flexibleHeight >= 0) le.flexibleHeight = flexibleHeight;
            if (flexibleWidth >= 0) le.flexibleWidth = flexibleWidth;
            return le;
        }

        public static void Spacer(Transform parent, float height)
        {
            var rt = Rect(parent, "Spacer");
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleWidth = 1;
        }

        // ---------------------------------------------------------------- buttons

        public struct ButtonHandle
        {
            public RectTransform rect;
            public Image background;
            public TextMeshProUGUI label;
            public Button button;
            public CanvasGroup group;
        }

        public static ButtonHandle Button(
            Transform parent,
            string label,
            UnityAction onClick,
            float height = UITheme.ButtonHeight,
            bool primary = true,
            float fontSize = 32f)
        {
            var root = Rect(parent, "Button_" + label);
            var bg = Panel(root, "Bg", primary ? UITheme.Accent : UITheme.SurfaceRaised, UITheme.RadiusMedium);
            Stretch(bg.rectTransform);
            bg.raycastTarget = true;

            if (!primary)
            {
                var border = Panel(bg.rectTransform, "Border", new Color(1f, 1f, 1f, 0.14f), UITheme.RadiusMedium);
                Stretch(border.rectTransform);
                border.sprite = UISprites.RoundedRect(UITheme.RadiusMedium, 2, new Color(1f, 1f, 1f, 0.14f));
                border.type = Image.Type.Sliced;
                border.raycastTarget = false;
            }

            var txt = Text(root, label, fontSize,
                primary ? UITheme.OnAccent : UITheme.TextPrimary,
                TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(txt.rectTransform, 24, 24, 6, 6);
            txt.verticalAlignment = VerticalAlignmentOptions.Middle;

            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;

            var press = root.gameObject.AddComponent<UIButtonFeedback>();
            press.Bind(btn);
            if (onClick != null) btn.onClick.AddListener(onClick);
            btn.onClick.AddListener(() => AudioManager.Instance?.PlaySfx(SfxId.Button));

            Size(root, height: height);
            root.GetComponent<LayoutElement>().flexibleWidth = 1;

            return new ButtonHandle { rect = root, background = bg, label = txt, button = btn, group = root.GetComponent<CanvasGroup>() };
        }

        /// <summary>Circular icon-ish button (uses a text glyph or short label) for HUD controls.</summary>
        public static ButtonHandle IconButton(Transform parent, string glyph, UnityAction onClick,
            float diameter = 96f, Color? tint = null, float fontSize = 38f)
        {
            var root = Rect(parent, "IconButton_" + glyph);
            var bg = Panel(root, "Bg", tint ?? new Color(1f, 1f, 1f, 0.10f), 0f);
            bg.sprite = UISprites.Circle();
            Stretch(bg.rectTransform);

            var txt = Text(root, glyph, fontSize, UITheme.TextPrimary, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(txt.rectTransform);
            txt.verticalAlignment = VerticalAlignmentOptions.Middle;

            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;
            root.gameObject.AddComponent<UIButtonFeedback>().Bind(btn);
            btn.onClick.AddListener(onClick);
            btn.onClick.AddListener(() => AudioManager.Instance?.PlaySfx(SfxId.Button));

            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = diameter;
            le.preferredHeight = diameter;
            le.minWidth = diameter;
            le.minHeight = diameter;

            return new ButtonHandle { rect = root, background = bg, label = txt, button = btn };
        }

        /// <summary>Pill chip used for tags and progress states.</summary>
        public static TextMeshProUGUI Chip(Transform parent, string text, Color tint, float fontSize = 22f)
        {
            var bg = Panel(parent, "Chip", new Color(tint.r, tint.g, tint.b, 0.16f), 999f);
            var le = bg.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 52f;
            le.minHeight = 52f;
            le.flexibleWidth = 0;
            var h = HLayout(bg.transform, 0, new RectOffset(20, 20, 0, 0), TextAnchor.MiddleCenter);
            h.childControlWidth = false;

            var t = Text(bg.transform, text, fontSize, tint, TextAlignmentOptions.Center, FontStyles.Bold);
            t.verticalAlignment = VerticalAlignmentOptions.Middle;
            var tle = t.gameObject.AddComponent<LayoutElement>();
            tle.preferredHeight = 52f;

            var fitter = bg.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            return t;
        }

        // ---------------------------------------------------------------- composite widgets

        public static Slider MakeSlider(Transform parent, float value, UnityAction<float> onChanged, string name = "Slider")
        {
            var root = Rect(parent, name);
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 64f;
            le.minHeight = 64f;

            var track = Panel(root, "Track", new Color(1f, 1f, 1f, 0.10f), 999f);
            var trt = track.rectTransform;
            trt.anchorMin = new Vector2(0f, 0.5f);
            trt.anchorMax = new Vector2(1f, 0.5f);
            trt.sizeDelta = new Vector2(0f, 14f);
            trt.anchoredPosition = Vector2.zero;
            track.raycastTarget = false;

            var fillArea = Rect(root, "FillArea");
            fillArea.anchorMin = new Vector2(0f, 0.5f);
            fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.sizeDelta = new Vector2(-28f, 14f);
            fillArea.anchoredPosition = Vector2.zero;

            var fill = Panel(fillArea, "Fill", UITheme.Accent, 999f);
            Stretch(fill.rectTransform);
            fill.raycastTarget = false;

            var handleArea = Rect(root, "HandleArea");
            Stretch(handleArea);

            var handle = Panel(handleArea, "Handle", UITheme.TextPrimary, 0f);
            handle.sprite = UISprites.Circle();
            var hrt = handle.rectTransform;
            hrt.sizeDelta = new Vector2(40f, 40f);
            handle.raycastTarget = true;

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = hrt;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = Mathf.Clamp01(value);
            slider.transition = Selectable.Transition.None;
            if (onChanged != null) slider.onValueChanged.AddListener(onChanged);
            return slider;
        }

        public static ScrollRect ScrollList(Transform parent, out RectTransform content, float spacing = UITheme.Space2)
        {
            var root = Rect(parent, "Scroll");
            var sr = root.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.elasticity = 0.08f;
            sr.scrollSensitivity = 40f;
            sr.inertia = true;
            sr.decelerationRate = 0.12f;

            var viewport = Panel(root, "Viewport", new Color(0f, 0f, 0f, 0f));
            Stretch(viewport.rectTransform);
            viewport.raycastTarget = true;
            var mask = viewport.gameObject.AddComponent<RectMask2D>();
            mask.padding = Vector4.zero;

            var contentRt = Rect(viewport.transform, "Content");
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.sizeDelta = new Vector2(0f, 0f);
            content = contentRt;

            VLayout(contentRt, spacing);
            var fitter = contentRt.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = viewport.rectTransform;
            sr.content = contentRt;
            return sr;
        }

        public static Toggle Toggle(Transform parent, string label, bool value, UnityAction<bool> onChanged)
        {
            var root = Rect(parent, "Toggle_" + label);
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 76f;
            le.minHeight = 76f;

            var box = Panel(root, "Box", new Color(1f, 1f, 1f, 0.08f), UITheme.RadiusSmall);
            var brt = box.rectTransform;
            brt.anchorMin = new Vector2(0f, 0.5f);
            brt.anchorMax = new Vector2(0f, 0.5f);
            brt.pivot = new Vector2(0f, 0.5f);
            brt.anchoredPosition = new Vector2(0f, 0f);
            brt.sizeDelta = new Vector2(56f, 56f);

            var check = Panel(box.transform, "Check", UITheme.Accent, UITheme.RadiusSmall);
            Stretch(check.rectTransform, 10, 10, 10, 10);
            check.raycastTarget = false;

            var txt = Text(root, label, 30f, UITheme.TextPrimary, TextAlignmentOptions.Left);
            Stretch(txt.rectTransform, 78, 0, 0, 0);
            txt.verticalAlignment = VerticalAlignmentOptions.Middle;

            var toggle = root.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = box;
            toggle.graphic = check;
            toggle.isOn = value;
            toggle.transition = Selectable.Transition.None;
            if (onChanged != null) toggle.onValueChanged.AddListener(onChanged);
            toggle.onValueChanged.AddListener(_ => AudioManager.Instance?.PlaySfx(SfxId.Button));
            return toggle;
        }

        public static Image Divider(Transform parent, float alpha = 0.08f)
        {
            var img = Panel(parent, "Divider", new Color(1f, 1f, 1f, alpha));
            var le = img.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 2f;
            le.minHeight = 2f;
            return img;
        }

        // ---------------------------------------------------------------- safe area

        /// <summary>Insets a full-screen rect by the device safe area (notches, nav bars).</summary>
        public static void ApplySafeArea(RectTransform target, bool top = true, bool bottom = true)
        {
            Rect safe = Screen.safeArea;
            Vector2 min = safe.position;
            Vector2 max = safe.position + safe.size;
            min.x /= Screen.width; min.y /= Screen.height;
            max.x /= Screen.width; max.y /= Screen.height;

            target.anchorMin = new Vector2(min.x, bottom ? min.y : 0f);
            target.anchorMax = new Vector2(max.x, top ? max.y : 1f);
            target.offsetMin = Vector2.zero;
            target.offsetMax = Vector2.zero;
        }

        public static CanvasGroup AddGroup(GameObject go)
        {
            var g = go.GetComponent<CanvasGroup>();
            if (g == null) g = go.AddComponent<CanvasGroup>();
            return g;
        }
    }
}
