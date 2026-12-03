using DiscoverHumanBody.Audio;
using DiscoverHumanBody.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI.Screens
{
    public class SettingsScreen : AppScreen
    {
        TextMeshProUGUI _musicValue;
        TextMeshProUGUI _voiceValue;
        TextMeshProUGUI _sfxValue;
        TextMeshProUGUI _qualityLabel;
        TextMeshProUGUI _resetLabel;
        bool _confirmReset;

        protected override void Build()
        {
            UIFactory.Background(Root, UITheme.BackgroundTop, UITheme.Background);

            var header = UIFactory.Rect(Root, "Header");
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(0f, 170f);

            var row = UIFactory.Rect(header, "Row");
            UIFactory.Stretch(row, 40f, 40f, 24f, 40f);
            UIFactory.HLayout(row, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.IconButton(row, "\u2039", () => Shell.Back(), 88f);

            var titles = UIFactory.Rect(row, "Titles");
            UIFactory.VLayout(titles, 0f);
            UIFactory.Flexible(titles, 1f, 1f);
            UIFactory.Text(titles, "Settings", 44f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            UIFactory.Text(titles, "Audio, performance and progress", 24f, UITheme.TextSecondary);

            var scroll = UIFactory.ScrollList(Root, out RectTransform content);
            UIFactory.Stretch(scroll.GetComponent<RectTransform>(), 40f, 40f, 190f, 40f);
            UIFactory.VLayout(content, UITheme.Space3);

            // ------------------------------------------------ audio
            UIFactory.Text(content, "AUDIO", 22f, UITheme.AccentDim, TextAlignmentOptions.Left, FontStyles.Bold)
                .characterSpacing = 8f;

            var audioCard = UIFactory.Card(content, UITheme.RadiusLarge);
            UIFactory.Size(audioCard.transform.parent, height: 470f);
            var audioBody = UIFactory.Rect(audioCard.rectTransform, "Body");
            UIFactory.Stretch(audioBody, 32f, 32f, 28f, 28f);
            UIFactory.VLayout(audioBody, UITheme.Space2);

            _musicValue = SliderRow(audioBody, "Background music", AppSettings.MusicVolume, v =>
            {
                AppSettings.MusicVolume = v;
                AudioManager.Instance?.ApplySettings();
            });

            _voiceValue = SliderRow(audioBody, "Narration", AppSettings.VoiceVolume, v =>
            {
                AppSettings.VoiceVolume = v;
                AudioManager.Instance?.ApplySettings();
            });

            _sfxValue = SliderRow(audioBody, "Sound effects", AppSettings.SfxVolume, v =>
            {
                AppSettings.SfxVolume = v;
                AudioManager.Instance?.ApplySettings();
            });

            UIFactory.Toggle(audioBody, "Mute all audio", AppSettings.Muted, muted =>
            {
                AppSettings.Muted = muted;
                AudioManager.Instance?.ApplySettings();
            });

            // ------------------------------------------------ performance
            UIFactory.Text(content, "PERFORMANCE", 22f, UITheme.AccentDim, TextAlignmentOptions.Left, FontStyles.Bold)
                .characterSpacing = 8f;

            var perfCard = UIFactory.Card(content, UITheme.RadiusLarge);
            UIFactory.Size(perfCard.transform.parent, height: 250f);
            var perfBody = UIFactory.Rect(perfCard.rectTransform, "Body");
            UIFactory.Stretch(perfBody, 32f, 32f, 28f, 28f);
            UIFactory.VLayout(perfBody, UITheme.Space2);

            UIFactory.Text(perfBody, "Rendering quality", 28f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            UIFactory.Text(perfBody,
                "Lower quality keeps older phones cool during long AR sessions.",
                24f, UITheme.TextSecondary);

            var quality = UIFactory.Button(perfBody, "Quality: " + QualityName(), CycleQuality, 84f, false, 26f);
            _qualityLabel = quality.label;

            // ------------------------------------------------ progress
            UIFactory.Text(content, "PROGRESS", 22f, UITheme.AccentDim, TextAlignmentOptions.Left, FontStyles.Bold)
                .characterSpacing = 8f;

            var progressCard = UIFactory.Card(content, UITheme.RadiusLarge);
            UIFactory.Size(progressCard.transform.parent, height: 260f);
            var progressBody = UIFactory.Rect(progressCard.rectTransform, "Body");
            UIFactory.Stretch(progressBody, 32f, 32f, 28f, 28f);
            UIFactory.VLayout(progressBody, UITheme.Space2);

            UIFactory.Text(progressBody, "Chapter progress", 28f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            UIFactory.Text(progressBody,
                Shell.CompletedChapters + " of " + Shell.TotalChapters +
                " chapters explored \u2022 best quiz score " + AppSettings.BestQuizScore,
                24f, UITheme.TextSecondary);

            var reset = UIFactory.Button(progressBody, "Reset progress", OnReset, 84f, false, 26f);
            _resetLabel = reset.label;

            // ------------------------------------------------ about
            UIFactory.Text(content, "ABOUT", 22f, UITheme.AccentDim, TextAlignmentOptions.Left, FontStyles.Bold)
                .characterSpacing = 8f;

            var aboutCard = UIFactory.Card(content, UITheme.RadiusLarge);
            UIFactory.Size(aboutCard.transform.parent, height: 330f);
            var aboutBody = UIFactory.Rect(aboutCard.rectTransform, "Body");
            UIFactory.Stretch(aboutBody, 32f, 32f, 28f, 28f);
            UIFactory.VLayout(aboutBody, UITheme.Space2);

            UIFactory.Text(aboutBody, "Discover the Human Body", 30f, UITheme.TextPrimary,
                TextAlignmentOptions.Left, FontStyles.Bold);
            var about = UIFactory.Text(aboutBody,
                "An augmented reality anatomy book built with Unity 6, Vuforia Engine image targets " +
                "and open 3D scans.\n\nAnatomy models: Grab3D (CC0). Built as a student AR book project.",
                24f, UITheme.TextSecondary);
            UIFactory.Flexible(about, 1f);

            UIFactory.Spacer(content, UITheme.Space4);
        }

        TextMeshProUGUI SliderRow(Transform parent, string label, float value,
            UnityEngine.Events.UnityAction<float> onChanged)
        {
            var row = UIFactory.Rect(parent, "Row_" + label);
            UIFactory.HLayout(row, UITheme.Space2, null, TextAnchor.MiddleLeft);
            UIFactory.Size(row, height: 46f);

            var text = UIFactory.Text(row, label, 26f, UITheme.TextPrimary);
            UIFactory.Flexible(text, 0f, 1f);

            var valueText = UIFactory.Text(row, Mathf.RoundToInt(value * 100f) + "%", 24f,
                UITheme.Accent, TextAlignmentOptions.Right, FontStyles.Bold);
            UIFactory.Size(valueText, width: 90f);

            var slider = UIFactory.MakeSlider(parent, value, v =>
            {
                valueText.text = Mathf.RoundToInt(v * 100f) + "%";
                onChanged?.Invoke(v);
            }, "Slider_" + label);

            return valueText;
        }

        string QualityName()
        {
            switch (AppSettings.QualityLevel)
            {
                case 0: return "Low";
                case 1: return "Medium";
                default: return "High";
            }
        }

        void CycleQuality()
        {
            AppSettings.QualityLevel = (AppSettings.QualityLevel + 1) % 3;
            if (_qualityLabel != null) _qualityLabel.text = "Quality: " + QualityName();
        }

        void OnReset()
        {
            if (!_confirmReset)
            {
                _confirmReset = true;
                if (_resetLabel != null) _resetLabel.text = "Tap again to erase progress";
                return;
            }
            _confirmReset = false;
            AppSettings.ResetProgress();
            if (_resetLabel != null) _resetLabel.text = "Progress cleared";
            Shell.ChapterStateChanged?.Invoke();
        }

        public override void OnShow()
        {
            _confirmReset = false;
            if (_resetLabel != null) _resetLabel.text = "Reset progress";
            if (_qualityLabel != null) _qualityLabel.text = "Quality: " + QualityName();
        }
    }
}
