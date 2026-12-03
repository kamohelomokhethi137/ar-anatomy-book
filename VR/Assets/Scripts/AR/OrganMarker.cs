using DiscoverHumanBody.Data;
using UnityEngine;

namespace DiscoverHumanBody.AR
{
    /// <summary>Billboarded hotspot dot that marks a tappable point on the model.</summary>
    public class OrganMarker : MonoBehaviour
    {
        public OrganData Organ;
        public float BaseScale = 1f;
        Transform _visual;
        float _phase;

        public static OrganMarker Create(Transform parent, OrganData organ, Vector3 localPosition,
            float diameter, Color tint)
        {
            var go = new GameObject("Hotspot_" + organ.id);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;

            var marker = go.AddComponent<OrganMarker>();
            marker.Organ = organ;

            var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "Dot";
            visual.transform.SetParent(go.transform, false);
            visual.transform.localScale = Vector3.one * diameter;
            var col = visual.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            var mr = visual.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.sharedMaterial = MarkerMaterial(tint);
            marker._visual = visual.transform;

            // generous invisible sphere so the dot is easy to tap on a phone
            var touch = go.AddComponent<SphereCollider>();
            touch.radius = diameter * 1.35f;
            touch.isTrigger = true;

            // Update() rebuilds localScale from BaseScale every frame, so BaseScale must
            // carry the dot diameter. Leaving it at 1 produced metre-wide cyan spheres
            // that covered the whole model.
            marker.BaseScale = diameter;
            marker._phase = Random.Range(0f, Mathf.PI * 2f);
            return marker;
        }

        static Material _markerMat;

        static Material MarkerMaterial(Color tint)
        {
            if (_markerMat != null) return _markerMat;
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            _markerMat = new Material(shader != null ? shader : Shader.Find("Unlit/Color"));
            _markerMat.name = "HotspotDot";
            _markerMat.SetColor("_BaseColor", tint);
            // Annotation dots stay readable even when the organ sits behind other geometry.
            _markerMat.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
            _markerMat.SetFloat("_ZWrite", 0f);
            _markerMat.renderQueue = 3100;
            return _markerMat;
        }

        public void SetVisible(bool visible)
        {
            if (_visual != null) _visual.gameObject.SetActive(visible);
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = visible;
        }

        void Update()
        {
            float t = Time.unscaledTime + _phase;
            float pulse = 1f + Mathf.Sin(t * 2.6f) * 0.12f;
            if (_visual != null) _visual.localScale = Vector3.one * (BaseScale * pulse);
        }
    }
}
