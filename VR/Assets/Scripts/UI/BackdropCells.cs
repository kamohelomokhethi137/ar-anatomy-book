using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI
{
    /// <summary>
    /// Slow, organic drift of soft translucent cells behind a screen. Gives the
    /// flat UI a living, microscopic depth without any imported artwork.
    /// </summary>
    [DisallowMultipleComponent]
    public class BackdropCells : MonoBehaviour
    {
        struct Cell
        {
            public RectTransform rect;
            public Vector2 home;
            public float phase;
            public float speed;
            public float drift;
            public float baseScale;
        }

        Cell[] _cells;

        public static void Attach(RectTransform host, int count = 5)
        {
            if (host == null || host.GetComponent<BackdropCells>() != null) return;
            var component = host.gameObject.AddComponent<BackdropCells>();
            component.Build(host, count);
        }

        void Build(RectTransform host, int count)
        {
            _cells = new Cell[count];
            Color[] tints =
            {
                UITheme.Accent,
                UITheme.Success,
                UITheme.Warning,
                UITheme.AccentDim,
                UITheme.Success
            };

            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Cell_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(host, false);

                var rt = (RectTransform)go.transform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);

                float size = 460f + (i % 3) * 190f;
                rt.sizeDelta = new Vector2(size, size);

                // Deterministic scatter so the layout is stable between runs.
                float angle = i * 2.39996f;
                float radius = 210f + (i % 4) * 110f;
                var home = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
                rt.anchoredPosition = home;

                var img = go.GetComponent<Image>();
                img.sprite = UISprites.SoftCircle();
                img.type = Image.Type.Simple;
                Color tint = tints[i % tints.Length];
                tint.a = 0.05f + (i % 3) * 0.012f;
                img.color = tint;
                img.raycastTarget = false;

                _cells[i] = new Cell
                {
                    rect = rt,
                    home = home,
                    phase = i * 1.7f,
                    speed = 0.08f + (i % 4) * 0.02f,
                    drift = 26f + (i % 3) * 12f,
                    baseScale = 1f + (i % 3) * 0.06f
                };
            }
        }

        void Update()
        {
            if (_cells == null) return;
            float time = Time.unscaledTime;
            for (int i = 0; i < _cells.Length; i++)
            {
                Cell cell = _cells[i];
                if (cell.rect == null) continue;

                float a = time * cell.speed + cell.phase;
                cell.rect.anchoredPosition = cell.home + new Vector2(
                    Mathf.Cos(a) * cell.drift,
                    Mathf.Sin(a * 0.8f) * cell.drift * 0.7f);

                float breath = 1f + Mathf.Sin(a * 0.9f) * 0.07f;
                cell.rect.localScale = Vector3.one * (cell.baseScale * breath);
            }
        }
    }
}
