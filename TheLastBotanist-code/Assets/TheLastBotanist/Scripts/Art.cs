using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Графіка, намальована автором гри (папка Resources/Art). Якщо картинку не знайдено,
    /// повертається null, і гра використовує запасну піксельну графіку з SpriteFactory.
    /// Усі PNG мають розміри-степені двійки (256x256, 128x128, 2048x1024), тому імпорт Unity
    /// не спотворює пропорції.
    /// </summary>
    public static class Art
    {
        static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            textures.Clear();
            sprites.Clear();
        }

        /// <summary>Пропорції фонової картинки меню (вихідне зображення 1920x684).</summary>
        public const float MenuBackgroundAspect = 1920f / 684f;

        public static Texture2D Tex(string name)
        {
            if (textures.TryGetValue(name, out var t)) return t;
            t = Resources.Load<Texture2D>("Art/" + name);
            if (t != null)
            {
                t.filterMode = FilterMode.Bilinear;
                t.wrapMode = TextureWrapMode.Clamp;
            }
            textures[name] = t;
            return t;
        }

        /// <summary>Спрайт заданої висоти у світових одиницях (клітинка карти = 1).</summary>
        public static Sprite GetSprite(string name, float worldHeight, Vector2 pivot)
        {
            string key = name + "|" + worldHeight + "|" + pivot;
            if (sprites.TryGetValue(key, out var s)) return s;
            var tex = Tex(name);
            if (tex != null)
            {
                float ppu = tex.height / worldHeight;
                s = UnityEngine.Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu, 0, SpriteMeshType.FullRect);
                s.name = name;
            }
            sprites[key] = s;
            return s;
        }

        public static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        public static string PlantName(PlantType type, GrowthStage stage, bool wilting, bool dead)
        {
            if (dead || wilting) return "plant_wilt";
            switch (stage)
            {
                case GrowthStage.Seed: return "plant_seed";
                case GrowthStage.Sprout: return "plant_sprout";
                case GrowthStage.Young: return "plant_young";
                default:
                    switch (type)
                    {
                        case PlantType.MoistureLoving: return "plant_adult_moisture";
                        case PlantType.LightLoving: return "plant_adult_light";
                        case PlantType.Rare: return "plant_adult_rare";
                        default: return "plant_adult_common";
                    }
            }
        }

        /// <summary>Іконка насіння для інвентаря/HUD.</summary>
        public static Texture2D SeedIcon(PlantType type) => Tex(type == PlantType.Rare ? "icon_rareseed" : "icon_seedbag");

        /// <summary>Відтінок мішечка насіння за типом рослини.</summary>
        public static Color SeedTint(PlantType type)
        {
            switch (type)
            {
                case PlantType.MoistureLoving: return new Color(0.70f, 0.85f, 1f);
                case PlantType.LightLoving: return new Color(1f, 0.92f, 0.55f);
                default: return Color.white;
            }
        }
    }
}
