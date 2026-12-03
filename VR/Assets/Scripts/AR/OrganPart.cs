using UnityEngine;

namespace DiscoverHumanBody.AR
{
    /// <summary>
    /// A single mesh of a chapter model that represents one (or more) organs.
    /// Used for raycast picking and emissive highlighting.
    /// </summary>
    public class OrganPart : MonoBehaviour
    {
        public int PartIndex = -1;
        public Renderer Renderer;
        public Material OriginalMaterial;

        public void Highlight(Material highlight)
        {
            if (Renderer == null) return;
            Renderer.sharedMaterial = highlight;
        }

        public void Restore()
        {
            if (Renderer == null) return;
            Renderer.sharedMaterial = OriginalMaterial;
        }
    }
}
