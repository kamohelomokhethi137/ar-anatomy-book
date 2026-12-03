using System.Collections.Generic;
using UnityEngine;

namespace DiscoverHumanBody.UI
{
    /// <summary>
    /// Generates UI sprites procedurally (rounded rectangles with optional border, circles, gradients)
    /// so the app ships with zero imported UI art and stays crisp at any resolution.
    /// </summary>
    public static class UISprites
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        const int Size = 128;

        /// <summary>Anti-aliased rounded rectangle, 9-sliced so it stretches without distortion.</summary>
        public static Sprite RoundedRect(float radius, int borderWidth = 0, Color? borderColor = null)
        {
            string key = "rr_" + radius + "_" + borderWidth + "_" + (borderColor.HasValue ? borderColor.Value.ToString() : "none");
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            int size = Size;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "UI_RoundedRect_" + radius,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color border = borderColor ?? Color.white;
            var pixels = new Color[size * size];
            float r = Mathf.Min(radius, size * 0.5f - 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // signed distance to rounded rect
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float cx = Mathf.Clamp(px, r, size - r);
                    float cy = Mathf.Clamp(py, r, size - r);
                    float dx = px - cx;
                    float dy = py - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // outside distance (positive outside)
                    float outside = dist - r;
                    // Antialias over 1px
                    float insideAlpha = Mathf.Clamp01(0.5f - outside);

                    Color c = Color.white;
                    if (borderWidth > 0)
                    {
                        float innerDist = outside + borderWidth;
                        float borderMask = Mathf.Clamp01(0.5f - innerDist);
                        c = Color.Lerp(border, Color.white, borderMask);
                    }
                    c.a *= insideAlpha;
                    pixels[y * size + x] = c;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, false);

            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(r + 2, r + 2, r + 2, r + 2));
            sprite.name = key;
            Cache[key] = sprite;
            return sprite;
        }

        /// <summary>Soft circle used for dots, avatars and indicators.</summary>
        public static Sprite Circle()
        {
            if (Cache.TryGetValue("circle", out Sprite cached) && cached != null) return cached;

            int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "UI_Circle", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(r - d);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.name = "circle";
            Cache["circle"] = sprite;
            return sprite;
        }

        /// <summary>Radial falloff circle used for soft background cells and glows.</summary>
        public static Sprite SoftCircle()
        {
            if (Cache.TryGetValue("soft_circle", out Sprite cached) && cached != null) return cached;

            int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "UI_SoftCircle",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color[size * size];
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / r;
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a); // smoothstep for a feathered edge
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a * 0.9f);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect);
            sprite.name = "soft_circle";
            Cache["soft_circle"] = sprite;
            return sprite;
        }

        /// <summary>Vertical gradient used as full-screen background.</summary>
        public static Sprite VerticalGradient(Color top, Color bottom)
        {
            int h = 256;
            var tex = new Texture2D(4, h, TextureFormat.RGBA32, false) { name = "UI_Gradient", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[4 * h];
            for (int y = 0; y < h; y++)
            {
                Color c = Color.Lerp(bottom, top, y / (float)(h - 1));
                for (int x = 0; x < 4; x++) pixels[y * 4 + x] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, 4, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>Thin scan line for the scanner overlay.</summary>
        public static Sprite HorizontalGlow(float thickness = 4f)
        {
            int h = Mathf.Max(8, (int)thickness * 2);
            var tex = new Texture2D(4, h, TextureFormat.RGBA32, false) { name = "UI_Glow", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[4 * h];
            for (int y = 0; y < h; y++)
            {
                float t = Mathf.Abs((y / (float)(h - 1)) - 0.5f) * 2f;
                float a = Mathf.Pow(1f - t, 3f);
                for (int x = 0; x < 4; x++) pixels[y * 4 + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, 4, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
