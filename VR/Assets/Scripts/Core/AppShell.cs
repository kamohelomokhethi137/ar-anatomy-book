using System.Collections.Generic;
using DiscoverHumanBody.AR;
using DiscoverHumanBody.Audio;
using DiscoverHumanBody.Data;
using DiscoverHumanBody.UI;
using DiscoverHumanBody.UI.Screens;
using UnityEngine;

namespace DiscoverHumanBody.Core
{
    /// <summary>
    /// Application entry point: builds the UI canvas, the audio system, the AR presenter
    /// and the screen flow. Everything else talks to this object.
    /// </summary>
    public class AppShell : MonoBehaviour
    {
        public static AppShell Instance { get; private set; }

        public AnatomyDatabase Database { get; private set; }
        public ScreenManager Screens { get; private set; }
        public ARPresenter Presenter { get; private set; }
        public Canvas Canvas { get; private set; }
        public RectTransform SafeRoot { get; private set; }
        public RectTransform OverlayRoot { get; private set; }

        UnityEngine.UI.Image _background;

        readonly HashSet<string> _visitedOrgans = new HashSet<string>();

        public System.Action ChapterStateChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Application.targetFrameRate = 60;

            Database = AnatomyContent.Database;
            AudioManager.Ensure();

            BuildCanvas();
            BuildPresenter();

            Screens = new ScreenManager(OverlayRoot);
            RegisterScreens();

            string start = AppSettings.HasLaunched ? "menu" : "splash";
            AppSettings.MarkLaunched();
            Screens.Show(start, false);

            AudioManager.Instance?.PlayMusic();
        }

        void Start()
        {
            // Re-apply saved quality once the quality settings are guaranteed to exist.
            AppSettings.QualityLevel = AppSettings.QualityLevel;
        }

        void BuildCanvas()
        {
            Canvas = UIFactory.CreateCanvas("AppCanvas");
            Canvas.transform.SetParent(transform, false);

            var background = UIFactory.Rect(Canvas.transform, "Background");
            UIFactory.Stretch(background);
            _background = UIFactory.Background(background);

            SafeRoot = UIFactory.Rect(Canvas.transform, "SafeArea");
            UIFactory.Stretch(SafeRoot);
            UIFactory.ApplySafeArea(SafeRoot);

            OverlayRoot = UIFactory.Rect(SafeRoot, "Screens");
            UIFactory.Stretch(OverlayRoot);
        }

        /// <summary>
        /// The AR screen needs the live camera feed, so its opaque app background is hidden
        /// while that screen is visible. Other screens keep the background.
        /// </summary>
        public void SetBackgroundVisible(bool visible)
        {
            if (_background != null) _background.enabled = visible;
        }

        void BuildPresenter()
        {
            Presenter = FindFirstObjectByType<ARPresenter>();
            if (Presenter == null)
            {
                var cam = FindVuforiaCamera();
                if (cam == null)
                {
                    // No AR camera in the scene: create a plain one so the app still runs.
                    var go = new GameObject("FallbackCamera");
                    var camera = go.AddComponent<Camera>();
                    camera.clearFlags = CameraClearFlags.SolidColor;
                    camera.backgroundColor = UITheme.Background;
                    cam = go;
                }
                Presenter = cam.AddComponent<ARPresenter>();
            }
        }

        static GameObject FindVuforiaCamera()
        {
            var behaviour = FindFirstObjectByType<Vuforia.VuforiaBehaviour>();
            if (behaviour != null) return behaviour.gameObject;
            var camera = Camera.main;
            return camera != null ? camera.gameObject : null;
        }

        void RegisterScreens()
        {
            AddScreen(new SplashScreen(), "splash");
            AddScreen(new MainMenuScreen(), "menu");
            AddScreen(new LibraryScreen(), "library");
            AddScreen(new ARScreen(), "ar");
            AddScreen(new QuizScreen(), "quiz");
            AddScreen(new SettingsScreen(), "settings");
        }

        void AddScreen(AppScreen screen, string id)
        {
            screen.Create(this, OverlayRoot, id);
            Screens.Register(screen);
        }

        // ------------------------------------------------------------------ navigation

        public void GoTo(string screenId, bool remember = true)
        {
            Screens.Show(screenId, remember);
        }

        public void Back()
        {
            if (!Screens.Back()) Screens.Show("menu", false);
        }

        public void OpenChapter(string chapterId)
        {
            ChapterData chapter = Database.GetChapter(chapterId);
            if (chapter == null)
            {
                // Saved chapter may no longer exist (for example the retired full-body chapter).
                chapter = Database.chapters.Count > 0 ? Database.chapters[0] : null;
            }
            if (chapter == null)
            {
                Debug.LogError("[AppShell] Unknown chapter: " + chapterId);
                return;
            }

            AppSettings.LastChapterId = chapter.id;
            Presenter.ShowChapter(chapter);

            if (!string.IsNullOrEmpty(chapter.narration))
                AudioManager.Instance?.PlayNarration(chapter.narration);

            if (Screens.Current == null || Screens.Current.Id != "ar") GoTo("ar");
            else Screens.Get<ARScreen>("ar")?.Refresh();
        }

        public void RetryLastChapter()
        {
            OpenChapter(AppSettings.LastChapterId);
        }

        // ------------------------------------------------------------------ progress

        public void NoteOrganVisited(ChapterData chapter, OrganData organ)
        {
            if (chapter == null || organ == null) return;
            string key = chapter.id + "/" + organ.id;
            if (!_visitedOrgans.Add(key)) return;

            int needed = Mathf.Clamp(chapter.organs.Count / 2, 2, 4);
            int count = 0;
            foreach (string entry in _visitedOrgans)
                if (entry.StartsWith(chapter.id + "/")) count++;

            if (count >= needed && !AppSettings.IsChapterComplete(chapter.id))
            {
                AppSettings.SetChapterComplete(chapter.id);
                AudioManager.Instance?.PlaySfx(SfxId.Correct);
                ChapterStateChanged?.Invoke();
            }
        }

        public void MarkChapterComplete(string chapterId)
        {
            if (string.IsNullOrEmpty(chapterId)) return;
            AppSettings.SetChapterComplete(chapterId);
            ChapterStateChanged?.Invoke();
        }

        public int CompletedChapters
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Database.chapters.Count; i++)
                    if (AppSettings.IsChapterComplete(Database.chapters[i].id)) n++;
                return n;
            }
        }

        public int TotalChapters => Database.chapters.Count;
    }
}
