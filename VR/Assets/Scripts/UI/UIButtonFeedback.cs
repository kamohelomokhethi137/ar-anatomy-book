using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiscoverHumanBody.UI
{
    /// <summary>Subtle press-scale feedback + haptic-ish polish for every button.</summary>
    [RequireComponent(typeof(RectTransform))]
    public class UIButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public float pressedScale = 0.96f;
        public float speed = 14f;

        Button _button;
        Vector3 _restScale = Vector3.one;
        bool _pressed;

        public void Bind(Button button)
        {
            _button = button;
            _restScale = transform.localScale;
        }

        void OnEnable()
        {
            _restScale = Vector3.one;
            transform.localScale = _restScale;
            _pressed = false;
        }

        void Update()
        {
            bool interactable = _button == null || _button.IsInteractable();
            float target = _pressed && interactable ? pressedScale : 1f;
            float s = Mathf.Lerp(transform.localScale.x, target, Time.unscaledDeltaTime * speed);
            transform.localScale = new Vector3(s, s, 1f);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button != null && !_button.IsInteractable()) return;
            _pressed = true;
        }

        public void OnPointerUp(PointerEventData eventData) => _pressed = false;

        public void OnPointerExit(PointerEventData eventData) => _pressed = false;
    }
}
