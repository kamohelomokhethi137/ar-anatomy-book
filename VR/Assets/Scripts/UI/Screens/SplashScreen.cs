using System.Collections;
using DiscoverHumanBody.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI.Screens
{
    public class SplashScreen : AppScreen
    {
        CanvasGroup _group;
        bool _leaving;

        protected override void Build()
        {
            UIFactory.Background(Root, UITheme.BackgroundTop, UITheme.Background);
            _group = UIFactory.AddGroup(Root.gameObject);

            var center = UIFactory.Rect(Root, "Center");
            center.anchorMin = new Vector2(0f, 0f);
            center.anchorMax = new Vector2(1f, 1f);
            center.offsetMin = new Vector2(72f, 120f);
            center.offsetMax = new Vector2(-72f, -120f);
            UIFactory.VLayout(center, UITheme.Space3, null, TextAnchor.MiddleCenter);

            var badge = UIFactory.Panel(center, "Badge", UITheme.Accent, 0f);
            badge.sprite = UISprites.Circle();
            UIFactory.Size(badge, 168f, 168f);
            badge.rectTransform.SetParent(center, false);

            var glyph = UIFactory.Text(badge.transform, "DHB", 52f, UITheme.OnAccent,
                TextAlignmentOptions.Center, FontStyles.Bold);
            UIFactory.Stretch(glyph.rectTransform);
            glyph.verticalAlignment = VerticalAlignmentOptions.Middle;

            UIFactory.Spacer(center, UITheme.Space4);

            var title = UIFactory.Text(center, "Discover the\nHuman Body", 76f, UITheme.TextPrimary,
                TextAlignmentOptions.Center, FontStyles.Bold);
            UIFactory.Flexible(title, 0f);

            var subtitle = UIFactory.Text(center, "An augmented reality anatomy book", 32f,
                UITheme.TextSecondary, TextAlignmentOptions.Center);
            UIFactory.Flexible(subtitle, 0f);

            UIFactory.Spacer(center, UITheme.Space3);

            var hint = UIFactory.Text(center, "Scan the page to begin", 26f, UITheme.AccentDim,
                TextAlignmentOptions.Center);
            UIFactory.Flexible(hint, 0f);

            var tap = Root.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(Leave);
        }

        public override void OnShow()
        {
            _leaving = false;
            if (_group != null) _group.alpha = 1f;
            Shell.StartCoroutine(AutoAdvance());
        }

        IEnumerator AutoAdvance()
        {
            yield return new WaitForSecondsRealtime(2.2f);
            Leave();
        }

        void Leave()
        {
            if (_leaving) return;
            _leaving = true;
            Shell.GoTo("menu", false);
        }
    }
}
