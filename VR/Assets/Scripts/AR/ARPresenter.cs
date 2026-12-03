using System;
using System.Collections.Generic;
using DiscoverHumanBody.Audio;
using DiscoverHumanBody.Data;
using DiscoverHumanBody.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace DiscoverHumanBody.AR
{
    /// <summary>
    /// Binds chapters to their Vuforia image targets, places the 3D model on the
    /// tracked page, and handles touch gestures (orbit / pinch zoom / tap-to-select).
    /// The model stays hidden until the printed page is actually recognised.
    /// </summary>
    public class ARPresenter : MonoBehaviour
    {
        public static ARPresenter Instance { get; private set; }

        public ChapterModel ActiveModel { get; private set; }
        public ChapterData ActiveChapter { get; private set; }
        public bool IsTracking { get; private set; }

        public event Action<ChapterData> ChapterChanged;
        public event Action<bool> TrackingChanged;
        public event Action<OrganData> OrganTapped;

        readonly Dictionary<string, Vuforia.ImageTargetBehaviour> _targets =
            new Dictionary<string, Vuforia.ImageTargetBehaviour>();
        readonly Dictionary<string, Transform> _anchors = new Dictionary<string, Transform>();
        readonly Dictionary<string, ChapterModel> _views = new Dictionary<string, ChapterModel>();

        Camera _camera;
        float _targetLostTime;
        bool _everTracked;

        // gesture state
        Vector2 _pressPosition;
        Vector2 _lastPosition;
        float _pressTime;
        bool _dragging;
        bool _pressBlocked;
        float _pinchDistance;

        const float DragThresholdPixels = 16f;
        const float TapMaxSeconds = 0.45f;

        void Awake()
        {
            Instance = this;
            _camera = GetComponentInChildren<Camera>();
            if (_camera == null) _camera = Camera.main;
            DiscoverTargets();
        }

        void DiscoverTargets()
        {
            _targets.Clear();
            _anchors.Clear();

            var behaviours = FindObjectsByType<Vuforia.ImageTargetBehaviour>(FindObjectsSortMode.None);
            for (int i = 0; i < behaviours.Length; i++)
            {
                var behaviour = behaviours[i];
                string name = behaviour.TargetName;
                if (string.IsNullOrEmpty(name))
                {
                    Debug.LogWarning("[ARPresenter] Image target without a trackable name: " + behaviour.gameObject.name);
                    continue;
                }
                if (_targets.ContainsKey(name)) continue;

                _targets[name] = behaviour;

                Transform anchor = behaviour.transform.Find("Content");
                if (anchor == null)
                {
                    var go = new GameObject("Content");
                    go.transform.SetParent(behaviour.transform, false);
                    anchor = go.transform;
                }
                anchor.localPosition = Vector3.zero;
                anchor.localRotation = Quaternion.identity;
                _anchors[name] = anchor;
            }

            Debug.Log("[ARPresenter] Discovered " + _targets.Count + " image targets: " +
                      string.Join(", ", new List<string>(_targets.Keys).ToArray()));
        }

        // ------------------------------------------------------------------ chapter

        public void ShowChapter(ChapterData chapter)
        {
            if (chapter == null) return;

            if (ActiveModel != null) ActiveModel.gameObject.SetActive(false);

            ActiveChapter = chapter;

            if (!_views.TryGetValue(chapter.id, out ChapterModel view) || view == null)
            {
                Transform parent = ResolveParent(chapter);
                if (parent == null)
                {
                    Debug.LogError("[ARPresenter] No target named '" + chapter.imageTargetName + "' in the scene.");
                    return;
                }
                view = ChapterModel.Create(chapter, parent);
                view.OrganSelected += OnOrganSelected;
                _views[chapter.id] = view;
            }
            else
            {
                view.transform.SetParent(ResolveParent(chapter), false);
            }

            ActiveModel = view;
            view.gameObject.SetActive(true);
            view.transform.localPosition = Vector3.zero;
            view.transform.localRotation = Quaternion.identity;
            view.transform.localScale = Vector3.one;

            view.ResetPose();
            _targetLostTime = 0f;
            _everTracked = false;
            // Nothing on the page yet: keep the model hidden instead of parking it
            // in front of the lens at the target's rest pose.
            view.gameObject.SetActive(false);

            IsTracking = false;
            ChapterChanged?.Invoke(chapter);
            TrackingChanged?.Invoke(false);
        }

        Transform ResolveParent(ChapterData chapter)
        {
            if (_anchors.TryGetValue(chapter.imageTargetName, out Transform anchor)) return anchor;
            return null;
        }

        // ------------------------------------------------------------------ tracking

        void Update()
        {
            if (ActiveChapter == null || ActiveModel == null) return;

            UpdateTracking();

            HandleGestures();
        }

        void UpdateTracking()
        {
            bool found = false;
            if (_targets.TryGetValue(ActiveChapter.imageTargetName, out Vuforia.ImageTargetBehaviour target) && target != null)
            {
                var status = target.TargetStatus;
                found = status.Status == Vuforia.Status.TRACKED || status.Status == Vuforia.Status.EXTENDED_TRACKED;
            }

            if (found != IsTracking)
            {
                IsTracking = found;
                if (found)
                {
                    _targetLostTime = 0f;
                    _everTracked = true;
                    AudioManager.Instance?.PlaySfx(SfxId.TargetFound);
                }
                else
                {
                    AudioManager.Instance?.PlaySfx(SfxId.TargetLost);
                }
                TrackingChanged?.Invoke(found);
            }

            if (!found) _targetLostTime += Time.unscaledDeltaTime;

            if (ActiveModel != null)
            {
                // Short grace period so a one-frame tracking hiccup doesn't blink the model.
                bool visible = found || (_everTracked && _targetLostTime < 0.35f);
                if (ActiveModel.gameObject.activeSelf != visible)
                    ActiveModel.gameObject.SetActive(visible);
            }
        }

        // ------------------------------------------------------------------ gestures

        void HandleGestures()
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.touches.Count > 1 && AnyTwoTouchesPressed(touchscreen))
            {
                HandlePinch(touchscreen);
                return;
            }

            var pointer = Pointer.current;
            if (pointer == null) return;

            Vector2 position = pointer.position.ReadValue();
            bool pressed = pointer.press.isPressed;

            if (pointer.press.wasPressedThisFrame)
            {
                _pressPosition = position;
                _lastPosition = position;
                _pressTime = Time.unscaledTime;
                _dragging = false;
                _pressBlocked = UIRaycastBlocked(position);
                return;
            }

            if (pressed)
            {
                if (_pressBlocked) { _lastPosition = position; return; }

                Vector2 delta = position - _lastPosition;
                if (!_dragging && (position - _pressPosition).magnitude > DragThresholdPixels)
                    _dragging = true;

                if (_dragging && ActiveModel != null)
                    ActiveModel.Rotate(delta.x * 0.35f, delta.y * 0.35f);

                _lastPosition = position;
                return;
            }

            if (pointer.press.wasReleasedThisFrame)
            {
                bool isTap = !_pressBlocked && !_dragging &&
                             (Time.unscaledTime - _pressTime) <= TapMaxSeconds &&
                             (position - _pressPosition).magnitude <= DragThresholdPixels;
                if (isTap) HandleTap(position);
                _dragging = false;
                _pressBlocked = false;
            }
        }

        static bool AnyTwoTouchesPressed(Touchscreen touchscreen)
        {
            int count = 0;
            var touches = touchscreen.touches;
            for (int i = 0; i < touches.Count; i++)
                if (touches[i].press.isPressed) count++;
            return count >= 2;
        }

        void HandlePinch(Touchscreen touchscreen)
        {
            Vector2 a = Vector2.zero, b = Vector2.zero;
            int found = 0;
            var touches = touchscreen.touches;
            for (int i = 0; i < touches.Count && found < 2; i++)
            {
                if (!touches[i].press.isPressed) continue;
                if (found == 0) a = touches[i].position.ReadValue();
                else b = touches[i].position.ReadValue();
                found++;
            }
            if (found < 2) { _pinchDistance = 0f; return; }

            float distance = Vector2.Distance(a, b);
            if (_pinchDistance > 1f && ActiveModel != null)
            {
                float factor = Mathf.Clamp(distance / _pinchDistance, 0.9f, 1.1f);
                ActiveModel.Zoom(factor);
            }
            _pinchDistance = distance;
        }

        void HandleTap(Vector2 screenPosition)
        {
            if (ActiveModel == null || _camera == null) return;

            Ray ray = _camera.ScreenPointToRay(screenPosition);
            OrganData organ = ActiveModel.Pick(ray);
            if (organ == null) return;

            ActiveModel.Select(organ);
            AudioManager.Instance?.PlaySfx(SfxId.OrganSelect);
        }

        void OnOrganSelected(OrganData organ)
        {
            OrganTapped?.Invoke(organ);
        }

        /// <summary>True when a UI element (button, sheet, HUD) is under the pointer.</summary>
        public static bool UIRaycastBlocked(Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;
            var data = new PointerEventData(eventSystem) { position = screenPosition };
            var results = new List<RaycastResult>();
            eventSystem.RaycastAll(data, results);
            return results.Count > 0;
        }
    }
}
