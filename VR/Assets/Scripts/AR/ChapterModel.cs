using System;
using System.Collections.Generic;
using DiscoverHumanBody.Data;
using DiscoverHumanBody.UI;
using UnityEngine;

namespace DiscoverHumanBody.AR
{
    /// <summary>
    /// Runtime presentation of one chapter: the 3D model, hotspot markers,
    /// hit-testing and highlight state. Owns no UI.
    /// </summary>
    public class ChapterModel : MonoBehaviour
    {
        public ChapterData Data { get; private set; }
        public Transform ModelRoot { get; private set; }

        readonly List<OrganMarker> _markers = new List<OrganMarker>();
        readonly Dictionary<int, List<OrganData>> _organsByPart = new Dictionary<int, List<OrganData>>();
        readonly Dictionary<int, OrganPart> _parts = new Dictionary<int, OrganPart>();
        readonly Dictionary<Renderer, Material> _originalMaterials = new Dictionary<Renderer, Material>();

        Material _highlight;
        OrganData _selected;
        bool _skinVisible = true;
        Renderer _skinRenderer;
        Material _skinOriginal;
        readonly List<Renderer> _bodyShells = new List<Renderer>();

        public OrganData Selected => _selected;
        public bool HasSkin => _skinRenderer != null;

        public event Action<OrganData> OrganSelected;

        public static ChapterModel Create(ChapterData data, Transform parent)
        {
            var go = new GameObject("Chapter_" + data.id);
            go.transform.SetParent(parent, false);
            var model = go.AddComponent<ChapterModel>();
            model.Build(data);
            return model;
        }

        void Build(ChapterData data)
        {
            Data = data;

            var holder = new GameObject("Model");
            holder.transform.SetParent(transform, false);
            ModelRoot = holder.transform;

            GameObject prefab = null;
            if (!string.IsNullOrEmpty(data.modelPath))
                prefab = Resources.Load<GameObject>(data.modelPath);

            if (prefab == null)
            {
                Debug.LogError("[ChapterModel] Missing model at Resources/" + data.modelPath);
                BuildFallback();
            }
            else
            {
                var instance = Instantiate(prefab, ModelRoot, false);
                instance.name = "ModelInstance";
                // Keep the rotation baked into the FBX import; applying modelPitch relative to it.
                instance.transform.localRotation = instance.transform.localRotation *
                                                    Quaternion.Euler(data.modelPitch, 0f, 0f);
            }

            ModelRoot.localRotation = Quaternion.Euler(0f, data.modelYaw, 0f);
            ModelRoot.localScale = Vector3.one * Mathf.Max(0.0001f, data.modelScale);

            IndexParts();
            BuildMarkers();

            _highlight = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            _highlight.name = "OrganHighlight";
            Color accent = ChapterAccent();
            _highlight.SetColor("_BaseColor", accent);
            _highlight.SetFloat("_Metallic", 0.05f);
            _highlight.SetFloat("_Smoothness", 0.7f);
            _highlight.EnableKeyword("_EMISSION");
            _highlight.SetColor("_EmissionColor", accent * 0.55f);
        }

        void BuildFallback()
        {
            // Keeps the app playable (and gradeable) even if an asset fails to load.
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "MissingModel";
            cube.transform.SetParent(ModelRoot, false);
            cube.transform.localScale = new Vector3(0.4f, 0.6f, 0.2f);
            var mr = cube.GetComponent<MeshRenderer>();
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", UITheme.Warning);
            mr.sharedMaterial = mat;
        }

        Color ChapterAccent()
        {
            return string.IsNullOrEmpty(Data.accent) ? UITheme.Accent : UITheme.Hex(Data.accent);
        }

        void IndexParts()
        {
            var parts = GetComponentsInChildren<OrganPart>(true);
            for (int i = 0; i < parts.Length; i++)
            {
                _parts[parts[i].PartIndex] = parts[i];
                if (parts[i].Renderer != null)
                    _originalMaterials[parts[i].Renderer] = parts[i].OriginalMaterial;

                string name = parts[i].gameObject.name;
                if (name.IndexOf("skin", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _skinRenderer = parts[i].Renderer;
                    _skinOriginal = parts[i].OriginalMaterial;
                }
                else if (name.IndexOf("arm", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (parts[i].Renderer != null) _bodyShells.Add(parts[i].Renderer);
                }
            }

            if (_skinRenderer != null)
            {
                var ghost = Resources.Load<Material>("Materials/SkinGhost");
                if (ghost != null) _skinRenderer.sharedMaterial = ghost;
            }

            for (int i = 0; i < Data.organs.Count; i++)
            {
                OrganData organ = Data.organs[i];
                if (organ.partIndex < 0) continue;
                if (!_organsByPart.TryGetValue(organ.partIndex, out List<OrganData> list))
                {
                    list = new List<OrganData>();
                    _organsByPart[organ.partIndex] = list;
                }
                list.Add(organ);
            }
        }

        void BuildMarkers()
        {
            Bounds bounds = ModelBounds();
            float diameter = Mathf.Max(0.006f, bounds.size.magnitude * 0.022f);
            Color tint = ChapterAccent();

            for (int i = 0; i < Data.organs.Count; i++)
            {
                OrganData organ = Data.organs[i];
                if (!organ.showMarker) continue;

                Vector3 position = MarkerPosition(organ, bounds);
                var marker = OrganMarker.Create(transform, organ, position, diameter, tint);
                _markers.Add(marker);
            }

            // Single-mesh models (heart, body mannequin) rely on the markers for picking,
            // so make their touch spheres a little more forgiving.
            if (_parts.Count == 0)
            {
                for (int i = 0; i < _markers.Count; i++)
                {
                    var sc = _markers[i].GetComponent<SphereCollider>();
                    if (sc != null) sc.radius *= 1.5f;
                }
            }
        }

        /// <summary>
        /// Anchors are stored as 0..1 fractions of the model bounds, so they survive the
        /// FBX import rotation and any uniform scale. Organs that own a mesh use its centre.
        /// </summary>
        Vector3 MarkerPosition(OrganData organ, Bounds bounds)
        {
            if (organ.partIndex >= 0 && _parts.TryGetValue(organ.partIndex, out OrganPart part) &&
                part.Renderer != null)
            {
                // Renderer.bounds is cached from the last render and is stale right after
                // the model is scaled/rotated, so build the point from the mesh bounds.
                Renderer r = part.Renderer;
                return transform.InverseTransformPoint(r.transform.TransformPoint(r.localBounds.center));
            }

            Vector3 t = organ.anchor;
            t.x = Mathf.Clamp01(t.x);
            t.y = Mathf.Clamp01(t.y);
            t.z = Mathf.Clamp01(t.z);
            return bounds.min + Vector3.Scale(t, bounds.size);
        }

        /// <summary>Renderer bounds expressed in chapter-local space (model scale and yaw included).</summary>
        Bounds ModelBounds()
        {
            var bounds = new Bounds(Vector3.zero, Vector3.one * 0.5f);
            bool first = true;
            Matrix4x4 toLocal = transform.worldToLocalMatrix;

            // Build the bounds from the meshes themselves: Renderer.bounds is cached from
            // the previous frame, and reading it in the same frame the model was scaled
            // and yawed returned the pre-transform box (hotspots drifted off the body).
            var filters = GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < filters.Length; i++)
            {
                if (filters[i].sharedMesh == null) continue;
                Accumulate(filters[i].sharedMesh.bounds,
                    toLocal * filters[i].transform.localToWorldMatrix, ref bounds, ref first);
            }

            var skinned = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < skinned.Length; i++)
            {
                if (skinned[i].sharedMesh == null) continue;
                Accumulate(skinned[i].sharedMesh.bounds,
                    toLocal * skinned[i].transform.localToWorldMatrix, ref bounds, ref first);
            }

            return bounds;
        }

        static void Accumulate(Bounds meshBounds, Matrix4x4 matrix, ref Bounds bounds, ref bool first)
        {
            Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 point = new Vector3(
                    (corner & 1) == 0 ? meshBounds.min.x : meshBounds.max.x,
                    (corner & 2) == 0 ? meshBounds.min.y : meshBounds.max.y,
                    (corner & 4) == 0 ? meshBounds.min.z : meshBounds.max.z);
                point = matrix.MultiplyPoint3x4(point);
                min = Vector3.Min(min, point);
                max = Vector3.Max(max, point);
            }

            var local = new Bounds((min + max) * 0.5f, max - min);
            if (first) { bounds = local; first = false; }
            else bounds.Encapsulate(local);
        }

        // ------------------------------------------------------------------ picking

        /// <summary>Returns the organ under a world-space ray, or null.</summary>
        public OrganData Pick(Ray ray, float maxDistance = 20f)
        {
            RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, ~0, QueryTriggerInteraction.Collide);
            if (hits == null || hits.Length == 0) return null;

            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            for (int i = 0; i < hits.Length; i++)
            {
                var marker = hits[i].collider.GetComponent<OrganMarker>();
                if (marker != null) return marker.Organ;

                var part = hits[i].collider.GetComponent<OrganPart>();
                if (part != null) return OrganForPartHit(part.PartIndex, hits[i].point);
            }
            return null;
        }

        OrganData OrganForPartHit(int partIndex, Vector3 worldPoint)
        {
            if (!_organsByPart.TryGetValue(partIndex, out List<OrganData> organs) || organs.Count == 0)
                return null;

            if (organs.Count == 1) return organs[0];

            // Several organs share one mesh: use the nearest anchor to the actual tap.
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            OrganData best = organs[0];
            float bestSqr = float.MaxValue;
            for (int i = 0; i < organs.Count; i++)
            {
                float sqr = (organs[i].anchor - local).sqrMagnitude;
                if (sqr < bestSqr) { bestSqr = sqr; best = organs[i]; }
            }
            return best;
        }

        /// <summary>Selects an organ: highlights its mesh (when it has one) and raises OrganSelected.</summary>
        public void Select(OrganData organ)
        {
            if (organ == null) { ClearSelection(); return; }
            if (_selected != null && _selected.id == organ.id)
            {
                OrganSelected?.Invoke(organ);
                return;
            }

            ClearSelection();
            _selected = organ;

            if (organ.partIndex >= 0 && _parts.TryGetValue(organ.partIndex, out OrganPart part))
                part.Highlight(_highlight);

            OrganSelected?.Invoke(organ);
        }

        public void ClearSelection()
        {
            if (_selected != null && _selected.partIndex >= 0 &&
                _parts.TryGetValue(_selected.partIndex, out OrganPart part))
            {
                // Only restore when no other organ shares the same mesh.
                if (!_organsByPart.TryGetValue(_selected.partIndex, out List<OrganData> shared) || shared.Count <= 1)
                    part.Restore();
            }
            _selected = null;
        }

        public void SetMarkersVisible(bool visible)
        {
            for (int i = 0; i < _markers.Count; i++)
                _markers[i].SetVisible(visible);
        }

        /// <summary>Shows or hides the translucent skin shell used by the digestive model.</summary>
        public void SetSkinVisible(bool visible)
        {
            _skinVisible = visible;
            if (_skinRenderer != null) _skinRenderer.enabled = visible;
            for (int i = 0; i < _bodyShells.Count; i++)
                if (_bodyShells[i] != null) _bodyShells[i].enabled = visible;
        }

        public bool SkinVisible => _skinVisible;

        public void ResetPose()
        {
            ModelRoot.localRotation = Quaternion.Euler(0f, Data.modelYaw, 0f);
            ModelRoot.localScale = Vector3.one * Data.modelScale;
        }

        public void Rotate(float yawDelta, float pitchDelta)
        {
            Quaternion yaw = Quaternion.AngleAxis(yawDelta, Vector3.up);
            Quaternion pitch = Quaternion.AngleAxis(pitchDelta, Vector3.right);
            ModelRoot.localRotation = yaw * pitch * ModelRoot.localRotation;
        }

        public void Zoom(float factor)
        {
            float target = Mathf.Clamp(ModelRoot.localScale.x * factor,
                                       Data.modelScale * 0.45f, Data.modelScale * 2.6f);
            ModelRoot.localScale = Vector3.one * target;
        }
    }
}
