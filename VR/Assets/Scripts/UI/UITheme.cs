using UnityEngine;

namespace DiscoverHumanBody.UI
{
    /// <summary>Design tokens for the app. Single source of truth for colour and spacing.</summary>
    public static class UITheme
    {
        // Palette - warm anatomical atlas: ink, bone, arterial red, sage tissue.
        public static readonly Color Background = Hex("0B0908");
        public static readonly Color Surface = Hex("171210");
        public static readonly Color SurfaceRaised = Hex("221A16");
        public static readonly Color Accent = Hex("E2543F");
        public static readonly Color AccentDim = Hex("B23F2E");
        public static readonly Color TextPrimary = Hex("F5EDE1");
        public static readonly Color TextSecondary = Hex("B5A79B");
        public static readonly Color Border = new Color(0.96f, 0.92f, 0.86f, 0.09f);
        public static readonly Color Success = Hex("8FBF9F");
        public static readonly Color Danger = Hex("E2543F");
        public static readonly Color Warning = Hex("E3B269");

        /// <summary>Dark ink used for text sitting on the accent colour.</summary>
        public static readonly Color OnAccent = Hex("1C0C08");
        /// <summary>Warm gradient top for full-screen backgrounds.</summary>
        public static readonly Color BackgroundTop = Hex("1B1210");

        // Spacing scale
        public const float Space1 = 8f;
        public const float Space2 = 16f;
        public const float Space3 = 24f;
        public const float Space4 = 32f;
        public const float Space5 = 48f;

        public const float RadiusLarge = 28f;
        public const float RadiusMedium = 18f;
        public const float RadiusSmall = 12f;

        public const float ButtonHeight = 88f;   // touch friendly (>= 44dp)
        public const float TapTargetMin = 88f;

        public static Color Hex(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Color.magenta;
            if (hex[0] == '#') hex = hex.Substring(1);
            if (hex.Length == 6) hex += "FF";
            if (hex.Length != 8) return Color.magenta;
            uint v = System.Convert.ToUInt32(hex, 16);
            return new Color(
                ((v >> 24) & 0xFF) / 255f,
                ((v >> 16) & 0xFF) / 255f,
                ((v >> 8) & 0xFF) / 255f,
                (v & 0xFF) / 255f);
        }

        public static Color WithAlpha(Color c, float a)
        {
            c.a = a;
            return c;
        }
    }
}
