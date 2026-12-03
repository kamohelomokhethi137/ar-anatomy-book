using UnityEngine;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI
{
    /// <summary>Gentle breathing pulse for status dots and scanning indicators.</summary>
    [DisallowMultipleComponent]
    public class PulseUI : MonoBehaviour
    {
        public float amplitude = 0.16f;
        public float speed = 2.2f;
        public bool pulseAlpha = false;
        public float minAlpha = 0.55f;

        Graphic _graphic;
        Vector3 _baseScale;
        float _phase;

        void Awake()
        {
            _graphic = GetComponent<Graphic>();
            _baseScale = transform.localScale;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        void OnEnable()
        {
            if (_baseScale == Vector3.zero) _baseScale = Vector3.one;
        }

        void Update()
        {
            float w = Mathf.Sin(Time.unscaledTime * speed + _phase);
            transform.localScale = _baseScale * (1f + w * amplitude);

            if (pulseAlpha && _graphic != null)
            {
                Color c = _graphic.color;
                c.a = Mathf.Lerp(minAlpha, 1f, (w + 1f) * 0.5f);
                _graphic.color = c;
            }
        }
    }
}
