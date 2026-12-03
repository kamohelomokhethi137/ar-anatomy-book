using System.Collections;
using UnityEngine;

namespace DiscoverHumanBody.UI
{
    /// <summary>
    /// Fades and lifts a UI element into place whenever it becomes active.
    /// Add to a screen root for a page transition, or to a list card with a
    /// per-item delay for a staggered reveal.
    /// </summary>
    [DisallowMultipleComponent]
    public class UIEntrance : MonoBehaviour
    {
        public float delay;
        public float duration = 0.38f;
        public float rise = 32f;
        public float fromScale = 0.985f;

        CanvasGroup _group;
        RectTransform _rect;
        Vector2 _target;
        Vector3 _baseScale;

        void Awake()
        {
            Cache();
        }

        void OnEnable()
        {
            Cache();
            StopAllCoroutines();
            StartCoroutine(Play());
        }

        void Cache()
        {
            if (_rect == null) _rect = transform as RectTransform;
            if (_group == null) _group = UIFactory.AddGroup(gameObject);
        }

        IEnumerator Play()
        {
            if (_rect == null) yield break;

            // Let the parent layout group place this element first. Capturing the
            // position before that runs makes every new list item animate back to
            // the content origin, where they all pile up on top of each other.
            yield return null;

            _target = _rect.anchoredPosition;
            _baseScale = _rect.localScale;
            _group.alpha = 0f;
            _rect.anchoredPosition = _target + Vector2.down * rise;
            _rect.localScale = _baseScale * fromScale;

            float wait = 0f;
            while (wait < delay)
            {
                wait += Time.unscaledDeltaTime;
                yield return null;
            }

            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = EaseOut(Mathf.Clamp01(t / duration));
                _group.alpha = k;
                _rect.anchoredPosition = Vector2.Lerp(_target + Vector2.down * rise, _target, k);
                _rect.localScale = Vector3.Lerp(_baseScale * fromScale, _baseScale, k);
                yield return null;
            }

            _group.alpha = 1f;
            _rect.anchoredPosition = _target;
            _rect.localScale = _baseScale;
        }

        static float EaseOut(float t)
        {
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }
    }
}
