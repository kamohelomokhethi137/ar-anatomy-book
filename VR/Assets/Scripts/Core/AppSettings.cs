using UnityEngine;

namespace DiscoverHumanBody.Core
{
    /// <summary>Central PlayerPrefs-backed application settings (volumes, mute, quality, progress).</summary>
    public static class AppSettings
    {
        const string KeyMusic = "dhh.vol.music";
        const string KeyVoice = "dhh.vol.voice";
        const string KeySfx = "dhh.vol.sfx";
        const string KeyMuted = "dhh.muted";
        const string KeyQuality = "dhh.quality";
        const string KeyProgressPrefix = "dhh.chapter.done.";
        const string KeyQuizBest = "dhh.quiz.best";
        const string KeyFirstRun = "dhh.firstrun";
        const string KeyLastChapter = "dhh.last.chapter";

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(KeyMusic, 0.55f);
            set { PlayerPrefs.SetFloat(KeyMusic, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static float VoiceVolume
        {
            get => PlayerPrefs.GetFloat(KeyVoice, 1f);
            set { PlayerPrefs.SetFloat(KeyVoice, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(KeySfx, 0.8f);
            set { PlayerPrefs.SetFloat(KeySfx, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static bool Muted
        {
            get => PlayerPrefs.GetInt(KeyMuted, 0) == 1;
            set { PlayerPrefs.SetInt(KeyMuted, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int QualityLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyQuality, 1), 0, 2);
            set
            {
                int v = Mathf.Clamp(value, 0, 2);
                PlayerPrefs.SetInt(KeyQuality, v);
                PlayerPrefs.Save();
                QualitySettings.SetQualityLevel(Mathf.Min(v, QualitySettings.names.Length - 1), true);
            }
        }

        public static int BestQuizScore
        {
            get => PlayerPrefs.GetInt(KeyQuizBest, 0);
            set
            {
                if (value <= BestQuizScore) return;
                PlayerPrefs.SetInt(KeyQuizBest, value);
                PlayerPrefs.Save();
            }
        }

        public static string LastChapterId
        {
            get => PlayerPrefs.GetString(KeyLastChapter, "digestive");
            set { PlayerPrefs.SetString(KeyLastChapter, value); PlayerPrefs.Save(); }
        }

        public static bool HasLaunched => PlayerPrefs.GetInt(KeyFirstRun, 0) == 1;

        public static void MarkLaunched()
        {
            PlayerPrefs.SetInt(KeyFirstRun, 1);
            PlayerPrefs.Save();
        }

        public static bool IsChapterComplete(string chapterId) =>
            PlayerPrefs.GetInt(KeyProgressPrefix + chapterId, 0) == 1;

        public static void SetChapterComplete(string chapterId)
        {
            PlayerPrefs.SetInt(KeyProgressPrefix + chapterId, 1);
            PlayerPrefs.Save();
        }

        public static int CompletedChapterCount(string[] ids)
        {
            int n = 0;
            if (ids == null) return 0;
            for (int i = 0; i < ids.Length; i++)
                if (IsChapterComplete(ids[i])) n++;
            return n;
        }

        public static void ResetProgress()
        {
            string[] ids = { "digestive", "heart", "skeletal" };
            for (int i = 0; i < ids.Length; i++)
                PlayerPrefs.DeleteKey(KeyProgressPrefix + ids[i]);
            PlayerPrefs.DeleteKey(KeyQuizBest);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            ResetProgress();
            PlayerPrefs.DeleteKey(KeyMusic);
            PlayerPrefs.DeleteKey(KeyVoice);
            PlayerPrefs.DeleteKey(KeySfx);
            PlayerPrefs.DeleteKey(KeyMuted);
            PlayerPrefs.DeleteKey(KeyQuality);
            PlayerPrefs.DeleteKey(KeyLastChapter);
            PlayerPrefs.Save();
        }
    }
}
