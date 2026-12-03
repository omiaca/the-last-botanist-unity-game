using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Посилання на об'єкти побудованого світу.</summary>
    public class World
    {
        public Transform Root;
        public Player Player;
        public Vector2 Spawn;
        public readonly List<GardenBed> Beds = new List<GardenBed>();
        public readonly Dictionary<int, Gate> Gates = new Dictionary<int, Gate>();
        public readonly List<SpriteRenderer> GreenhouseFloor = new List<SpriteRenderer>();
        public string[] Rows;

        public char TileAt(Vector2 p)
        {
            int col = Mathf.RoundToInt(p.x);
            int row = Mathf.RoundToInt(-p.y);
            if (row < 0 || row >= Rows.Length || col < 0 || col >= Rows[row].Length) return '#';
            return Rows[row][col];
        }

        public string LocationAt(Vector2 p)
        {
            int col = Mathf.RoundToInt(p.x);
            return WorldBuilder.LocationName(WorldBuilder.FloorFor(TileAt(p), col));
        }
    }

    /// <summary>
    /// Будує ігровий світ з текстової карти. Кожен символ — клітинка 1x1:
    ///   #  скеля/огорожа        H  скляна стіна теплиці    .  підлога теплиці
    ///   B  сонячна грядка       b  затінена грядка         @  старт гравця
    ///   C  сховище              N  записка                 ,  стежка
    ///   p  парк                 o  берег водойми           w  вода
    ///   f  ліс                  s  дослідницька станція    K  термінал
    ///   T  дерево               c/l/m/r  насіння (звичайне/світлолюбне/вологолюбне/рідкісне)
    ///   1/2/3  ворота до Водойми / Лісу / Станції
    /// </summary>
    public static class WorldBuilder
    {
        public static readonly string[] Map =
        {
            "##########################################################",
            "################fffffffffffffffTfffffffffffffff###########",
            "#ssssssssssss###ffffffffTffffffffffffTffffffTff###########",
            "#ssKsssssssss###ffTffffffffffffffrfffffffffffff###########",
            "#ssssssssssss###ffffffffffffffTffffffffffffffff###########",
            "#ssssssssssss333ffffffrffffffffffffffffffffTfff###########",
            "#ssssssssssss333ffffffffffTfffffffffffTffffffff###########",
            "#ssssssssssss###ffffffffffffffffffTffffffffffff###########",
            "#sssssssssKss###ffffTffffffffffffffffffffrfffff###########",
            "#ssssssssssss###fffffffffffffrfffffffffffffffTf###########",
            "################fffffffffffTffffffffffffTffffff###########",
            "################fTfffffffffffffffffffffffffffff###########",
            "################fffffffffffffffffffffffffffffff###########",
            "######################,,,#################################",
            "######################222#################################",
            "######################,,,##############ppppppppppppppppp##",
            "##############HHHHHHHH...HHHHHHHHH#####ppppppppTpppppppp##",
            "##############H................N.H#####ppTpppppppppppppp##",
            "##############H..................H#####ppppppppppppppTpp##",
            "##############H..B..B.....B..B...H#####ppppppppppcpppppp##",
            "##############H..................H#####ppppcpppppppppppp##",
            "##############H........@..........,,,,,ppppppppppppppppp##",
            "##############H.C.................,,,,,pppppppppppppcppp##",
            "##############H...................,,,,,pppppppppppppppTp##",
            "##############H..................H#####pppppTppppplppppp##",
            "##############H..b..b.....b..b...H#####ppppppppppppppppp##",
            "##############H..................H#####pppcppppppppppppp##",
            "##############H..................H#####pppppppcppppTpppp##",
            "##############HHHHHHHH...HHHHHHHHH#####ppppppppppppppppp##",
            "######################,,,##############pTppppppppppppplp##",
            "######################111##############ppppppppppppppppp##",
            "######################,,,#################################",
            "############ooooooooooooooooooooooooooo###################",
            "############ooooooooooooomooooooooooooo###################",
            "############oomooooooooooooooooooooomoo###################",
            "############oooooowwwwwwwwwwwwwwwoooooo###################",
            "############oooooowwwwwwwwwwwwwwwwwoooo###################",
            "############oooowwwwwwwwwwwwwwwwwwwoooo###################",
            "############oooowwwwwwwwwwwwwwwwwwwoooo###################",
            "############oooowwwwwwwwwwwwwwwwwoooooo###################",
            "############oooooowwwwwwwwwwwwwwwoooooo###################",
            "############omooooooooooooooooooooooomo###################",
            "############ooooooooooooooooooooooooooo###################",
            "##########################################################",
        };

        public const int ParkStartColumn = 38;

        public static readonly Color GreenhouseDusty = new Color(0.88f, 0.88f, 0.84f);
        public static readonly Color GreenhouseLush = new Color(0.85f, 1.00f, 0.78f);

        public static bool IsWall(char c) => c == '#' || c == 'H';

        /// <summary>Тип підлоги під об'єктом.</summary>
        public static char FloorFor(char c, int col)
        {
            switch (c)
            {
                case '.': case 'B': case 'b': case 'C': case '@': case 'N': return '.';
                case 'p': case 'c': case 'l': return 'p';
                case 'o': case 'm': return 'o';
                case 'f': case 'r': return 'f';
                case 's': case 'K': return 's';
                case ',': case '1': case '2': case '3': return ',';
                case 'T': return col >= ParkStartColumn ? 'p' : 'f';
                case 'w': return 'o';
                default: return c;
            }
        }

        public static string LocationName(char floor)
        {
            switch (floor)
            {
                case '.': return "Центральна теплиця";
                case 'p': return "Занедбаний парк";
                case 'o': return "Водойма";
                case 'f': return "Лісова зона";
                case 's': return "Дослідницька станція";
                case ',': return "Стежка";
                default: return "";
            }
        }

        static Sprite FloorSprite(char floor)
        {
            switch (floor)
            {
                case '.': return SpriteFactory.GreenhouseTile;
                case 'p': return SpriteFactory.Noise("floor_park", new Color(0.45f, 0.48f, 0.30f), new Color(0.52f, 0.44f, 0.30f), 0.25f, 2);
                case 'o': return SpriteFactory.Noise("floor_shore", new Color(0.68f, 0.62f, 0.45f), new Color(0.55f, 0.50f, 0.36f), 0.2f, 3);
                case 'f': return SpriteFactory.Noise("floor_forest", new Color(0.20f, 0.36f, 0.20f), new Color(0.27f, 0.45f, 0.24f), 0.3f, 4);
                case 's': return SpriteFactory.Noise("floor_station", new Color(0.50f, 0.52f, 0.55f), new Color(0.42f, 0.44f, 0.46f), 0.15f, 6);
                default: return SpriteFactory.Noise("floor_path", new Color(0.55f, 0.45f, 0.33f), new Color(0.47f, 0.38f, 0.27f), 0.25f, 7);
            }
        }

        public static World Build(GameManager gm)
        {
            var world = new World { Rows = Map };
            var root = new GameObject("World").transform;
            world.Root = root;

            int rows = Map.Length;
            int cols = Map[0].Length;

            // Фон: випалена пустка за межами локацій.
            var bg = NewSprite("Wasteland", root, new Vector2((cols - 1) / 2f, -(rows - 1) / 2f), SpriteFactory.White, -20);
            bg.color = new Color(0.17f, 0.14f, 0.12f);
            bg.transform.localScale = new Vector3(cols + 40, rows + 40, 1f);

            var floorRoot = new GameObject("Floor").transform; floorRoot.SetParent(root, false);
            var wallRoot = new GameObject("Walls").transform; wallRoot.SetParent(root, false);
            var objRoot = new GameObject("Objects").transform; objRoot.SetParent(root, false);

            var waterGo = new GameObject("Pond");
            waterGo.transform.SetParent(objRoot, false);
            waterGo.transform.position = new Vector3(25f, -37f, 0f);
            var water = waterGo.AddComponent<WaterSource>();

            int bedIndex = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    char ch = Map[r][c];
                    var pos = new Vector2(c, -r);

                    if (IsWall(ch))
                    {
                        if (!HasWalkableNeighbour(r, c)) continue;
                        var w = NewSprite("Wall", wallRoot, pos, ch == 'H' ? SpriteFactory.GlassWall : SpriteFactory.RockWall, 0);
                        w.gameObject.AddComponent<BoxCollider2D>().size = Vector2.one;
                        continue;
                    }

                    if (ch == 'w')
                    {
                        var ws = NewSprite("Water", wallRoot, pos, SpriteFactory.Water, -10);
                        ws.gameObject.AddComponent<BoxCollider2D>().size = Vector2.one;
                        water.AddTile(pos);
                        continue;
                    }

                    // Підлога
                    char floor = FloorFor(ch, c);
                    var f = NewSprite("Floor", floorRoot, pos, FloorSprite(floor), -10);
                    if (floor == '.')
                    {
                        f.color = GreenhouseDusty;
                        world.GreenhouseFloor.Add(f);
                    }

                    switch (ch)
                    {
                        case 'B':
                        case 'b':
                        {
                            var go = new GameObject("GardenBed_" + bedIndex);
                            go.transform.SetParent(objRoot, false);
                            go.transform.position = pos;
                            var bed = go.AddComponent<GardenBed>();
                            bed.Init(bedIndex++, ch == 'B');
                            world.Beds.Add(bed);
                            if (ch == 'B')
                            {
                                // Сонячне світло з-під скляного даху.
                                var sun = NewSprite("Sunlight", go.transform, pos, SpriteFactory.White, -6);
                                sun.color = new Color(1f, 0.95f, 0.55f, 0.18f);
                                sun.transform.localScale = new Vector3(2.3f, 1.9f, 1f);
                            }
                            break;
                        }
                        case '@':
                            world.Spawn = pos;
                            break;
                        case 'C':
                        {
                            var go = new GameObject("StorageChest");
                            go.transform.SetParent(objRoot, false);
                            go.transform.position = Depth(pos);
                            go.AddComponent<StorageChest>().Init();
                            break;
                        }
                        case 'N':
                        case 'K':
                        {
                            var go = new GameObject(ch == 'N' ? "Note" : "ResearchTerminal");
                            go.transform.SetParent(objRoot, false);
                            go.transform.position = Depth(pos);
                            int note = ch == 'N' ? 0 : (r < 5 ? 1 : 2);
                            go.AddComponent<ResearchTerminal>().Init(note, ch == 'N' ? SpriteFactory.Note : SpriteFactory.Terminal);
                            break;
                        }
                        case 'T':
                        {
                            var t = NewSprite("Tree", objRoot, pos, SpriteFactory.Tree(c < ParkStartColumn), 0);
                            var box = t.gameObject.AddComponent<BoxCollider2D>();
                            box.size = new Vector2(0.5f, 0.5f);
                            box.offset = new Vector2(0f, -0.25f);
                            break;
                        }
                        case 'c': SpawnPickup(objRoot, pos, PlantType.Common); break;
                        case 'l': SpawnPickup(objRoot, pos, PlantType.LightLoving); break;
                        case 'm': SpawnPickup(objRoot, pos, PlantType.MoistureLoving); break;
                        case 'r': SpawnPickup(objRoot, pos, PlantType.Rare); break;
                        case '1':
                        case '2':
                        case '3':
                        {
                            int id = ch - '0';
                            if (!world.Gates.TryGetValue(id, out var gate))
                            {
                                var gGo = new GameObject("Gate_" + id);
                                gGo.transform.SetParent(objRoot, false);
                                gate = gGo.AddComponent<Gate>();
                                gate.Id = id;
                                world.Gates[id] = gate;
                            }
                            var bar = NewSprite("Barrier", gate.transform, pos, SpriteFactory.Barrier, 0);
                            bar.gameObject.AddComponent<BoxCollider2D>().size = Vector2.one;
                            break;
                        }
                    }
                }
            }

            // Гравець
            var pGo = new GameObject("Player");
            pGo.transform.SetParent(root, false);
            pGo.transform.position = world.Spawn;
            world.Player = pGo.AddComponent<Player>();
            world.Player.Init(root);

            return world;
        }

        static void SpawnPickup(Transform parent, Vector2 pos, PlantType type)
        {
            var go = new GameObject("Seeds_" + type);
            go.transform.SetParent(parent, false);
            go.transform.position = Depth(pos);
            go.AddComponent<ResourcePickup>().Init(type);
        }

        static bool HasWalkableNeighbour(int r, int c)
        {
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    int rr = r + dr, cc = c + dc;
                    if (rr < 0 || rr >= Map.Length || cc < 0 || cc >= Map[rr].Length) continue;
                    if (!IsWall(Map[rr][cc])) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Глибина для сортування "нижче на екрані — ближче": об'єкти з меншим Y малюються поверх.
        /// Працює і в Built-in, і в URP 2D (де вісь сортування камери може ігноруватися).
        /// </summary>
        public static Vector3 Depth(Vector2 pos) => new Vector3(pos.x, pos.y, pos.y * 0.01f);

        static SpriteRenderer NewSprite(string name, Transform parent, Vector2 pos, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = order == 0 ? Depth(pos) : (Vector3)pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }
    }
}
