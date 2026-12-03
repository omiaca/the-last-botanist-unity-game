using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Текстури інтерфейсу в стилі ескізів автора: дерев'яні таблички-кнопки, пергамент,
    /// темні дерев'яні комірки інвентаря, сегментні шкали води й світла.
    /// Текстури малюються кодом як піксель-арт і масштабуються (9-slice через GUIStyle.border).
    /// </summary>
    public static class UiSkin
    {
        public const int Scale = 3; // один "піксель" арту = 3 пікселі текстури

        public static readonly Color WoodDark = new Color(0.20f, 0.11f, 0.06f);
        public static readonly Color WoodMid = new Color(0.47f, 0.28f, 0.15f);
        public static readonly Color WoodFill = new Color(0.55f, 0.33f, 0.18f);
        public static readonly Color WoodLight = new Color(0.66f, 0.42f, 0.24f);
        public static readonly Color Parchment = new Color(0.92f, 0.82f, 0.62f);
        public static readonly Color ParchmentDark = new Color(0.84f, 0.71f, 0.50f);
        public static readonly Color Ink = new Color(0.17f, 0.10f, 0.05f);
        public static readonly Color Cream = new Color(0.98f, 0.93f, 0.80f);

        delegate Color PixelFn(int x, int y, int w, int h);

        static Texture2D Make(int w, int h, PixelFn fn)
        {
            var tex = new Texture2D(w * Scale, h * Scale, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color[w * Scale * h * Scale];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // y=0 — верхній рядок арту; у текстурі Unity рядок 0 знизу
                    Color c = fn(x, y, w, h);
                    for (int sy = 0; sy < Scale; sy++)
                        for (int sx = 0; sx < Scale; sx++)
                            px[((h - 1 - y) * Scale + sy) * w * Scale + x * Scale + sx] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        static float Hash(int x, int y) => Mathf.Abs(Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f) % 1f;

        static Color Mul(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);

        /// <summary>Дерев'яна табличка (кнопка). brightness: 1 звичайна, 1.12 наведення, 0.88 натиснута.</summary>
        public static Texture2D WoodPlank(float brightness, bool light = false)
        {
            Color fill = light ? new Color(0.90f, 0.75f, 0.52f) : WoodFill;
            Color hi = light ? new Color(0.97f, 0.86f, 0.64f) : WoodLight;
            Color mid = light ? new Color(0.62f, 0.42f, 0.24f) : WoodMid;
            return Make(40, 14, (x, y, w, h) =>
            {
                bool corner = (x == 0 || x == w - 1) && (y == 0 || y == h - 1);
                if (corner) return Color.clear;
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) return WoodDark;
                Color c;
                if (x == 1 || y == 1 || x == w - 2 || y == h - 2) c = mid;
                else if (y == 2) c = hi;
                else if (y == h - 3) c = Mul(fill, 0.85f);
                else
                {
                    c = fill;
                    if ((y + (x / 13)) % 4 == 0) c = Mul(fill, 0.9f);        // волокна дерева
                    if (Hash(x, y) > 0.97f) c = Mul(fill, 0.78f);             // сучки
                }
                return Mul(c, brightness);
            });
        }

        public static Texture2D ParchmentPanel()
        {
            return Make(32, 32, (x, y, w, h) =>
            {
                int edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                // нерівний край
                if (edge == 0 && Hash(x, y) > 0.55f) return Color.clear;
                if (edge <= 1) return new Color(0.33f, 0.20f, 0.10f);
                if (edge == 2) return new Color(0.62f, 0.45f, 0.26f);
                if (edge == 3) return ParchmentDark;
                float r = Hash(x + 3, y + 7);
                if (r > 0.92f) return ParchmentDark;
                return Parchment;
            });
        }

        public static Texture2D Slot(bool selected)
        {
            Color frame = selected ? new Color(0.88f, 0.70f, 0.32f) : new Color(0.50f, 0.31f, 0.17f);
            return Make(24, 24, (x, y, w, h) =>
            {
                int edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                if (edge == 0) return WoodDark;
                if (edge <= 2) return Hash(x, y) > 0.9f ? Mul(frame, 0.85f) : frame;
                if (edge == 3) return new Color(0.24f, 0.14f, 0.08f);
                return new Color(0.35f, 0.22f, 0.15f);
            });
        }

        /// <summary>Дерев'яна рамка зі світлим пергаментом усередині (для зображення рослини).</summary>
        public static Texture2D PictureFrame()
        {
            return Make(32, 32, (x, y, w, h) =>
            {
                int edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                if (edge == 0) return WoodDark;
                if (edge <= 2) return (x + y) % 5 == 0 ? WoodMid : WoodFill;
                if (edge == 3) return WoodDark;
                return new Color(0.96f, 0.89f, 0.74f);
            });
        }

        public static Texture2D Segment(Color top, Color bottom)
        {
            return Make(12, 8, (x, y, w, h) =>
            {
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) return new Color(0.25f, 0.20f, 0.15f);
                return y < h / 2 ? top : bottom;
            });
        }

        public static Texture2D Solid(Color c) => SpriteFactory.SolidTexture(c);
    }
}
