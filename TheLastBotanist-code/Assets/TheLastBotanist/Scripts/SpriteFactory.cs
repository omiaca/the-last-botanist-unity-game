using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Створює всю графіку прототипу кодом (піксель-арт 16x16), тому проєкт не потребує
    /// зовнішніх зображень. Пізніше спрайти можна замінити на намальовані в Aseprite.
    /// </summary>
    public static class SpriteFactory
    {
        public const int PixelsPerUnit = 16;
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cache.Clear();

        // ---------- базові ----------

        public static Sprite White
        {
            get
            {
                if (cache.TryGetValue("white", out var s) && s != null) return s;
                var tex = NewTexture(4, 4);
                var px = new Color[16];
                for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                tex.SetPixels(px);
                tex.Apply();
                s = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4, 0, SpriteMeshType.FullRect);
                s.name = "white";
                cache["white"] = s;
                return s;
            }
        }

        public static Texture2D SolidTexture(Color c)
        {
            var tex = NewTexture(1, 1);
            tex.SetPixel(0, 0, c);
            tex.Apply();
            return tex;
        }

        static Texture2D NewTexture(int w, int h)
        {
            return new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
        }

        /// <summary>Перетворює "текстовий малюнок" на спрайт. '.' — прозорий піксель.</summary>
        public static Sprite FromRows(string key, string[] rows, Dictionary<char, Color> palette, Vector2? pivot = null)
        {
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int size = 16;
            var tex = NewTexture(size, size);
            var px = new Color[size * size];
            for (int r = 0; r < size; r++)
            {
                string row = r < rows.Length ? rows[r] : "";
                for (int c = 0; c < size; c++)
                {
                    char ch = c < row.Length ? row[c] : '.';
                    Color col = palette.TryGetValue(ch, out var p) ? p : Color.clear;
                    px[(size - 1 - r) * size + c] = col;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), pivot ?? new Vector2(0.5f, 0.5f),
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            cache[key] = sprite;
            return sprite;
        }

        /// <summary>Плитка підлоги з випадковими "крапками" (трава, бетон, ґрунт).</summary>
        public static Sprite Noise(string key, Color baseColor, Color speckle, float density, int seed)
        {
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int size = 16;
            var rng = new System.Random(seed);
            var tex = NewTexture(size, size);
            var px = new Color[size * size];
            for (int i = 0; i < px.Length; i++)
            {
                float v = (float)rng.NextDouble();
                Color c = v < density ? speckle : baseColor;
                float shade = 0.96f + 0.08f * (float)rng.NextDouble();
                px[i] = new Color(c.r * shade, c.g * shade, c.b * shade, 1f);
            }
            tex.SetPixels(px);
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            cache[key] = sprite;
            return sprite;
        }

        static Dictionary<char, Color> Pal(params object[] pairs)
        {
            var d = new Dictionary<char, Color>();
            for (int i = 0; i + 1 < pairs.Length; i += 2) d[(char)pairs[i]] = (Color)pairs[i + 1];
            return d;
        }

        static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        // ---------- персонаж ----------

        public static Sprite Player => FromRows("player", new[]
        {
            "................",
            ".....GGGGGG.....",
            "....GGGGGGGG....",
            "...GGGGGGGGGG...",
            ".....SSSSSS.....",
            ".....SKSSKS.....",
            ".....SSSSSS.....",
            "......SSSS......",
            "....WWWWWWWW....",
            "...SWWWGGWWWS...",
            "...SWWWWWWWWS...",
            "....WWWWWWWW....",
            "....BBB..BBB....",
            "....BBB..BBB....",
            "....KKK..KKK....",
            "................",
        }, Pal('G', C(0.33f, 0.52f, 0.24f), 'S', C(0.96f, 0.80f, 0.65f), 'K', C(0.15f, 0.12f, 0.10f),
               'W', C(0.90f, 0.92f, 0.86f), 'B', C(0.30f, 0.34f, 0.50f)));

        // ---------- рослини ----------

        static readonly string[][] plantStages =
        {
            new[] // Seed
            {
                "................", "................", "................", "................",
                "................", "................", "................", "................",
                "................", "................", "................", ".......ss.......",
                "......ssss......", ".......ss.......", "................", "................",
            },
            new[] // Sprout
            {
                "................", "................", "................", "................",
                "................", "................", "................", "................",
                "......LL.LL.....", ".....LLLDLLL....", "......LLDLL.....", "........D.......",
                "........D.......", ".......DDD......", "................", "................",
            },
            new[] // Young
            {
                "................", "................", "................", "................",
                "........L.......", ".......LLL......", "....LL..D..LL...", "...LLLL.D.LLLL..",
                "....LLLLDLLLL...", "......LLDLL.....", "..LLL...D...LLL.", "...LLLL.D.LLLL..",
                ".....LLLDLLL....", "........D.......", ".......DDD......", "................",
            },
            new[] // Adult
            {
                "................", ".......FFF......", "......FFYFF.....", ".......FFF......",
                "....LL..D..LL...", "...LLLL.D.LLLL..", "....LLLLDLLLL...", "..LL....D....LL.",
                ".LLLL...D...LLLL", "..LLLLL.D.LLLLL.", "....LLLLDLLLL...", ".LL.....D.....LL",
                "..LLLL..D..LLLL.", "....LLLLDLLLL...", ".......DDD......", "................",
            },
        };

        public static Sprite Plant(PlantType type, GrowthStage stage, bool dead)
        {
            string key = $"plant_{type}_{stage}_{dead}";
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var sp = PlantSpecies.Get(type);
            Color leaf = dead ? C(0.45f, 0.36f, 0.25f) : sp.LeafColor;
            Color stem = dead ? C(0.32f, 0.25f, 0.17f) : sp.LeafColor * 0.7f;
            stem.a = 1f;
            Color flower = dead ? C(0.50f, 0.45f, 0.40f) : sp.FlowerColor;
            var pal = Pal('L', leaf, 'D', stem, 'F', flower, 'Y', C(1f, 0.85f, 0.2f), 's', C(0.45f, 0.30f, 0.18f));
            return FromRows(key, plantStages[(int)stage], pal);
        }

        // ---------- об'єкти ----------

        public static Sprite Bed
        {
            get
            {
                var rows = new string[16];
                for (int r = 0; r < 16; r++)
                {
                    var chars = new char[16];
                    for (int c = 0; c < 16; c++)
                    {
                        bool border = r == 0 || r == 15 || c == 0 || c == 15;
                        bool speck = !border && ((r * 7 + c * 13) % 9 == 0);
                        chars[c] = border ? 'F' : (speck ? 'o' : 'O');
                    }
                    rows[r] = new string(chars);
                }
                return FromRows("bed", rows, Pal('F', C(0.55f, 0.38f, 0.22f), 'O', C(0.36f, 0.25f, 0.16f), 'o', C(0.28f, 0.19f, 0.12f)));
            }
        }

        public static Sprite Tree(bool lush) => FromRows(lush ? "tree_lush" : "tree_dry", new[]
        {
            ".....GGGGG......",
            "...GGGGGGGGG....",
            "..GGGgGGGGGGG...",
            ".GGGGGGGGgGGGG..",
            ".GGgGGGGGGGGGG..",
            ".GGGGGGGgGGGGG..",
            "..GGGGGGGGGGG...",
            "...GGGGgGGGG....",
            ".....GGGGG......",
            "......TTT.......",
            "......TTT.......",
            "......TTT.......",
            "......TTT.......",
            ".....TTTTT......",
            "................",
            "................",
        }, lush
            ? Pal('G', C(0.16f, 0.45f, 0.20f), 'g', C(0.24f, 0.58f, 0.26f), 'T', C(0.38f, 0.25f, 0.14f))
            : Pal('G', C(0.45f, 0.45f, 0.30f), 'g', C(0.55f, 0.52f, 0.34f), 'T', C(0.35f, 0.28f, 0.20f)));

        public static Sprite SeedBag(PlantType type)
        {
            var sp = PlantSpecies.Get(type);
            return FromRows("seedbag_" + type, new[]
            {
                "................",
                "................",
                "................",
                "......KK........",
                ".....KBBK.......",
                "....BBBBBB......",
                "...BBBBBBBB.....",
                "...BBXBBBBB.....",
                "...BBBBBXBB.....",
                "...BBXBBBBB.....",
                "...BBBBBBBB.....",
                "....BBBBBB......",
                "................",
                "................",
                "................",
                "................",
            }, Pal('K', C(0.35f, 0.25f, 0.15f), 'B', C(0.80f, 0.66f, 0.45f), 'X', sp.SeedColor));
        }

        public static Sprite Chest => FromRows("chest", new[]
        {
            "................",
            "................",
            "................",
            "..KKKKKKKKKKKK..",
            "..KWWWWWWWWWWK..",
            "..KWWWWWWWWWWK..",
            "..KKKKKYYKKKKK..",
            "..KWWWWYYWWWWK..",
            "..KWWWWWWWWWWK..",
            "..KWWWWWWWWWWK..",
            "..KWWWWWWWWWWK..",
            "..KKKKKKKKKKKK..",
            "................",
            "................",
            "................",
            "................",
        }, Pal('K', C(0.35f, 0.22f, 0.12f), 'W', C(0.62f, 0.42f, 0.24f), 'Y', C(0.95f, 0.80f, 0.30f)));

        public static Sprite Terminal => FromRows("terminal", new[]
        {
            "................",
            "................",
            "...MMMMMMMMMM...",
            "...MSSSSSSSSM...",
            "...MSgSSgSSSM...",
            "...MSSSgSSgSM...",
            "...MSgSSSSSSM...",
            "...MSSSSSSSSM...",
            "...MMMMMMMMMM...",
            ".....MMMMMM.....",
            "....MMMMMMMM....",
            "....MKKKKKKM....",
            "....MMMMMMMM....",
            "................",
            "................",
            "................",
        }, Pal('M', C(0.45f, 0.48f, 0.52f), 'S', C(0.08f, 0.22f, 0.12f), 'g', C(0.35f, 0.95f, 0.45f), 'K', C(0.2f, 0.2f, 0.22f)));

        public static Sprite Note => FromRows("note", new[]
        {
            "................",
            "................",
            "................",
            "....PPPPPPP.....",
            "....PKKKKPPP....",
            "....PPPPPPPP....",
            "....PKKKKKKP....",
            "....PPPPPPPP....",
            "....PKKKKKPP....",
            "....PPPPPPPP....",
            "....PKKKKKKP....",
            "....PPPPPPPP....",
            "................",
            "................",
            "................",
            "................",
        }, Pal('P', C(0.93f, 0.90f, 0.78f), 'K', C(0.40f, 0.38f, 0.35f)));

        public static Sprite Barrier => FromRows("barrier", new[]
        {
            "RRWWRRWWRRWWRRWW",
            "RRWWRRWWRRWWRRWW",
            "WRRWWRRWWRRWWRRW",
            "WWRRWWRRWWRRWWRR",
            "KKKKKKKKKKKKKKKK",
            "................",
            "................",
            "KKKKKKKKKKKKKKKK",
            "RRWWRRWWRRWWRRWW",
            "WRRWWRRWWRRWWRRW",
            "WWRRWWRRWWRRWWRR",
            "KKKKKKKKKKKKKKKK",
            ".K............K.",
            ".K............K.",
            ".K............K.",
            ".K............K.",
        }, Pal('R', C(0.80f, 0.25f, 0.20f), 'W', C(0.92f, 0.90f, 0.85f), 'K', C(0.25f, 0.22f, 0.20f)));

        /// <summary>Плитка підлоги теплиці: сіро-зелені плити зі швами та мохом (як на ескізі).</summary>
        public static Sprite GreenhouseTile
        {
            get
            {
                if (cache.TryGetValue("floor_gh_tile", out var cached) && cached != null) return cached;
                const int size = 16;
                var rng = new System.Random(21);
                var tex = NewTexture(size, size);
                var px = new Color[size * size];
                Color stone = C(0.42f, 0.53f, 0.47f), grout = C(0.30f, 0.38f, 0.33f), moss = C(0.40f, 0.58f, 0.30f), light = C(0.47f, 0.58f, 0.51f);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        Color c = stone;
                        if (x == 0 || y == 0 || x == 8 && y > 8 || y == 8) c = grout;
                        else if (x == 1 || y == 15 || y == 9) c = light;
                        double r = rng.NextDouble();
                        if (c != grout && r < 0.06) c = moss;
                        else if (c != grout && r < 0.12) c = c * 0.95f;
                        c.a = 1f;
                        px[y * size + x] = c;
                    }
                }
                tex.SetPixels(px);
                tex.Apply();
                var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
                sprite.name = "floor_gh_tile";
                cache["floor_gh_tile"] = sprite;
                return sprite;
            }
        }

        public static Sprite RockWall => Noise("wall_rock", C(0.30f, 0.28f, 0.26f), C(0.22f, 0.20f, 0.19f), 0.25f, 11);

        public static Sprite GlassWall => FromRows("wall_glass", new[]
        {
            "FFFFFFFFFFFFFFFF",
            "FggggggFgggggggF",
            "FgGgggggFggggggF",
            "FggGgggggFgggggF",
            "FgggGgggggFggggF",
            "FggggggggggggggF",
            "FggggggggggggggF",
            "FFFFFFFFFFFFFFFF",
            "FggggggggggggggF",
            "FgGgggggggFggggF",
            "FggGggggggggFggF",
            "FgggGgggggggggFF",
            "FggggggggggggggF",
            "FggggggggggggggF",
            "FggggggggggggggF",
            "FFFFFFFFFFFFFFFF",
        }, Pal('F', C(0.42f, 0.50f, 0.48f), 'g', C(0.55f, 0.75f, 0.78f), 'G', C(0.85f, 0.95f, 0.95f)));

        public static Sprite Water => Noise("water", C(0.18f, 0.42f, 0.62f), C(0.35f, 0.62f, 0.80f), 0.10f, 5);

        public static Sprite Marker => FromRows("marker", new[]
        {
            "................",
            "................",
            "................",
            "................",
            "...YYYYYYYYYY...",
            "....YYYYYYYY....",
            ".....YYYYYY.....",
            "......YYYY......",
            ".......YY.......",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
        }, Pal('Y', C(1f, 0.92f, 0.35f)));
    }
}
