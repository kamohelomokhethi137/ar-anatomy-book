using System.Collections.Generic;
using UnityEngine;

namespace DiscoverHumanBody.UI
{
    /// <summary>Base class for a full-screen view. Screens are plain classes that own a RectTransform.</summary>
    public abstract class AppScreen
    {
        public string Id { get; private set; }
        public RectTransform Root { get; private set; }
        public bool IsVisible { get; private set; }
        protected Core.AppShell Shell { get; private set; }

        public void Create(Core.AppShell shell, RectTransform parent, string id)
        {
            Shell = shell;
            Id = id;
            Root = UIFactory.Rect(parent, "Screen_" + id);
            UIFactory.Stretch(Root);
            UIFactory.AddGroup(Root.gameObject);
            Root.gameObject.AddComponent<UIEntrance>();
            Build();
            Root.gameObject.SetActive(false);
        }

        protected abstract void Build();

        public virtual void OnShow() { }
        public virtual void OnHide() { }

        public void SetVisible(bool visible)
        {
            if (IsVisible == visible) return;
            IsVisible = visible;
            Root.gameObject.SetActive(visible);
            if (visible)
            {
                Root.SetAsLastSibling();
                OnShow();
            }
            else OnHide();
        }
    }

    /// <summary>Very small screen stack: Show / Back with history.</summary>
    public class ScreenManager
    {
        readonly Dictionary<string, AppScreen> _screens = new Dictionary<string, AppScreen>();
        readonly List<string> _history = new List<string>();

        public AppScreen Current { get; private set; }

        public ScreenManager(RectTransform root)
        {
            Root = root;
        }

        public RectTransform Root { get; private set; }

        public void Register(AppScreen screen)
        {
            _screens[screen.Id] = screen;
        }

        public T Get<T>(string id) where T : AppScreen
        {
            return _screens.TryGetValue(id, out AppScreen s) ? s as T : null;
        }

        public void Show(string id, bool remember = true)
        {
            if (!_screens.TryGetValue(id, out AppScreen screen))
            {
                Debug.LogError("[ScreenManager] Unknown screen: " + id);
                return;
            }

            if (Current != null)
            {
                if (remember && Current.Id != id) _history.Add(Current.Id);
                Current.SetVisible(false);
            }

            Current = screen;
            screen.SetVisible(true);
        }

        public bool Back()
        {
            if (_history.Count == 0)
            {
                return false;
            }
            string previous = _history[_history.Count - 1];
            _history.RemoveAt(_history.Count - 1);
            if (Current != null) Current.SetVisible(false);
            if (_screens.TryGetValue(previous, out AppScreen screen))
            {
                Current = screen;
                screen.SetVisible(true);
                return true;
            }
            return false;
        }

        public void ClearHistory()
        {
            _history.Clear();
        }

        public bool CanGoBack => _history.Count > 0;
    }
}
