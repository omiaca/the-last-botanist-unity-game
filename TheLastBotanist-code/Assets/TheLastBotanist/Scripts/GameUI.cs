using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Інтерфейс гри (IMGUI) у стилі ескізів: дерев'яні таблички-кнопки, пергаментні панелі,
    /// головне меню з фоном теплиці, HUD «Насіння / Вода» і «День | час», інвентар-сітка,
    /// вікно рослини з сегментними шкалами води та світла, меню паузи.
    /// Розмітка розрахована на віртуальний екран висотою 720 і масштабується під вікно.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        const float VH = 720f;

        public WindowType Window { get; private set; } = WindowType.None;
        public GardenBed CurrentBed { get; private set; }
        int currentNote;
        int selectedSlot;
        bool showSettings;

        struct ToastMsg { public string Text; public float Until; }
        readonly List<ToastMsg> toasts = new List<ToastMsg>();
        string banner;
        float bannerUntil;

        GameManager gm;
        bool stylesReady;

        GUIStyle parchment, wood, woodSmall, sign, slot, slotSelected, frame;
        GUIStyle ink, inkSmall, inkBold, inkTitle, inkCenter, cream, creamCenter, creamSmall, toast, prompt;
        Texture2D texDim, texBgShade, texHintBar, segBlue, segYellow, segGrey, texPlank;

        void Awake() => gm = GetComponent<GameManager>();

        // ================= API =================

        public void OpenBed(GardenBed bed)
        {
            CurrentBed = bed;
            Window = WindowType.Bed;
        }

        public void OpenInventory() => Window = WindowType.Inventory;

        public void OpenNote(int index)
        {
            currentNote = index;
            Window = WindowType.Note;
        }

        public void CloseWindow()
        {
            Window = WindowType.None;
            CurrentBed = null;
        }

        public void Toast(string text)
        {
            toasts.Add(new ToastMsg { Text = text, Until = Time.unscaledTime + 4.5f });
            if (toasts.Count > 3) toasts.RemoveAt(0);
        }

        public void ClearToasts() => toasts.Clear();

        public void ShowLocationBanner(string name)
        {
            banner = name;
            bannerUntil = Time.unscaledTime + 2.5f;
        }

        // ================= Стилі =================

        static GUIStyle Box(Texture2D bg, int border, RectOffset padding)
        {
            var s = new GUIStyle();
            s.normal.background = bg;
            s.border = new RectOffset(border, border, border, border);
            s.padding = padding;
            return s;
        }

        static GUIStyle Text(int size, Color color, FontStyle style = FontStyle.Normal, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = style, alignment = anchor, wordWrap = true, richText = true };
            s.normal.textColor = color;
            s.hover.textColor = color;
            return s;
        }

        void EnsureStyles()
        {
            if (stylesReady && texDim != null) return;
            stylesReady = true;
            int b = 4 * UiSkin.Scale;

            parchment = Box(UiSkin.ParchmentPanel(), b, new RectOffset(22, 22, 16, 16));

            texPlank = UiSkin.WoodPlank(1f);
            wood = Box(texPlank, b, new RectOffset(12, 12, 6, 8));
            wood.hover.background = UiSkin.WoodPlank(1.15f);
            wood.active.background = UiSkin.WoodPlank(0.85f);
            wood.fontSize = 26;
            wood.fontStyle = FontStyle.Bold;
            wood.alignment = TextAnchor.MiddleCenter;
            wood.normal.textColor = UiSkin.Cream;
            wood.hover.textColor = Color.white;
            wood.active.textColor = UiSkin.Cream;
            wood.richText = true;

            woodSmall = new GUIStyle(wood) { fontSize = 18 };

            sign = Box(UiSkin.WoodPlank(1f, light: true), b, new RectOffset(16, 16, 8, 8));
            sign.fontSize = 48;
            sign.fontStyle = FontStyle.Bold;
            sign.alignment = TextAnchor.MiddleCenter;
            sign.normal.textColor = UiSkin.Ink;
            sign.wordWrap = true;

            slot = Box(UiSkin.Slot(false), 4 * UiSkin.Scale, new RectOffset(6, 6, 6, 6));
            slot.hover.background = UiSkin.Slot(true);
            slotSelected = Box(UiSkin.Slot(true), 4 * UiSkin.Scale, new RectOffset(6, 6, 6, 6));
            frame = Box(UiSkin.PictureFrame(), 5 * UiSkin.Scale, new RectOffset(0, 0, 0, 0));

            ink = Text(19, UiSkin.Ink);
            inkSmall = Text(16, new Color(0.30f, 0.20f, 0.12f));
            inkBold = Text(21, UiSkin.Ink, FontStyle.Bold);
            inkTitle = Text(30, UiSkin.Ink, FontStyle.Bold, TextAnchor.MiddleCenter);
            inkCenter = Text(20, UiSkin.Ink, FontStyle.Normal, TextAnchor.MiddleCenter);
            cream = Text(18, UiSkin.Cream);
            creamCenter = Text(18, UiSkin.Cream, FontStyle.Normal, TextAnchor.MiddleCenter);
            creamSmall = Text(15, UiSkin.Cream, FontStyle.Normal, TextAnchor.MiddleCenter);

            toast = new GUIStyle(parchment) { fontSize = 17, alignment = TextAnchor.MiddleCenter, wordWrap = true, richText = true, padding = new RectOffset(18, 18, 10, 10) };
            toast.normal.textColor = UiSkin.Ink;

            prompt = new GUIStyle(wood) { fontSize = 18, fontStyle = FontStyle.Bold };

            texDim = UiSkin.Solid(new Color(0.03f, 0.05f, 0.03f, 0.55f));
            texBgShade = UiSkin.Solid(new Color(0f, 0f, 0f, 0.12f));
            texHintBar = UiSkin.Solid(new Color(0.12f, 0.08f, 0.05f, 0.85f));
            segBlue = UiSkin.Segment(new Color(0.33f, 0.60f, 0.85f), new Color(0.22f, 0.44f, 0.68f));
            segYellow = UiSkin.Segment(new Color(0.98f, 0.80f, 0.22f), new Color(0.88f, 0.62f, 0.12f));
            segGrey = UiSkin.Segment(new Color(0.70f, 0.70f, 0.70f), new Color(0.60f, 0.60f, 0.60f));
        }

        // ================= Головний цикл малювання =================

        void OnApplicationFocus(bool focus)
        {
            if (!focus) GameInput.ReleaseAll();
        }

        void OnGUI()
        {
            GameInput.FeedGuiEvent(Event.current);
            if (gm == null) return;
            EnsureStyles();
            float scale = Screen.height / VH;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float vw = Screen.width / scale;

            switch (gm.State)
            {
                case GameState.MainMenu:
                    DrawMainMenu(vw);
                    break;
                case GameState.Playing:
                    DrawHud(vw);
                    DrawWindow(vw);
                    break;
                case GameState.Paused:
                    DrawHud(vw);
                    DrawPause(vw);
                    break;
                case GameState.Victory:
                    DrawHud(vw);
                    DrawVictory(vw);
                    break;
            }
        }

        // ================= Допоміжні =================

        void Dim(float vw) => GUI.DrawTexture(new Rect(0, 0, vw, VH), texDim);

        bool Button(Rect r, string text, GUIStyle style = null)
        {
            bool clicked = GUI.Button(r, text, style ?? wood);
            if (clicked) gm.Sfx.Click();
            return clicked;
        }

        static void Icon(Rect r, Texture2D tex, Color tint)
        {
            if (tex == null) return;
            var old = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(r, tex, ScaleMode.ScaleToFit, true);
            GUI.color = old;
        }

        /// <summary>Текст з темною тінню (для підписів на темному дереві).</summary>
        void Shadowed(Rect r, string text, GUIStyle style)
        {
            var shadow = new GUIStyle(style);
            shadow.normal.textColor = new Color(0f, 0f, 0f, 0.8f);
            GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, shadow);
            GUI.Label(r, text, style);
        }

        Rect CenterRect(float vw, float w, float h) => new Rect((vw - w) / 2f, (VH - h) / 2f - 10f, w, h);

        // ================= Головне меню =================

        void DrawBackground(float vw)
        {
            var bg = Art.Tex("menu_bg");
            if (bg == null)
            {
                Dim(vw);
                return;
            }
            // Заповнити екран із збереженням пропорцій оригінального малюнка (обрізаючи краї).
            float h = VH, w = h * Art.MenuBackgroundAspect;
            if (w < vw) { w = vw; h = w / Art.MenuBackgroundAspect; }
            GUI.DrawTexture(new Rect((vw - w) / 2f, (VH - h) / 2f, w, h), bg, ScaleMode.StretchToFill);
            GUI.DrawTexture(new Rect(0, 0, vw, VH), texBgShade);
        }

        void DrawMainMenu(float vw)
        {
            DrawBackground(vw);
            float sw = Mathf.Min(640f, vw - 40f);
            GUI.Label(new Rect((vw - sw) / 2f, 60, sw, 110), "THE LAST BOTANIST", sign);

            float w = Mathf.Min(400f, vw - 40f), x = (vw - w) / 2f;
            if (showSettings)
            {
                DrawSettings(new Rect(x - 20, 200, w + 40, 330));
                return;
            }
            float y = 205;
            if (Button(new Rect(x, y, w, 64), "Нова гра")) gm.StartNewGame();
            y += 78;
            GUI.enabled = SaveSystem.HasSave;
            if (Button(new Rect(x, y, w, 64), "Продовжити")) gm.ContinueGame();
            GUI.enabled = true;
            y += 78;
            if (Button(new Rect(x, y, w, 64), "Налаштування")) showSettings = true;
            y += 78;
            if (Button(new Rect(x, y, w, 64), "Вихід")) gm.QuitGame();
        }

        void DrawSettings(Rect r)
        {
            GUI.Box(r, GUIContent.none, parchment);
            GUILayout.BeginArea(new Rect(r.x + 28, r.y + 20, r.width - 56, r.height - 40));
            GUILayout.Label("Налаштування", inkTitle);
            GUILayout.Space(8);
            GUILayout.Label($"Гучність: {Mathf.RoundToInt(gm.Volume * 100)}%", ink);
            gm.Volume = GUILayout.HorizontalSlider(gm.Volume, 0f, 1f);
            GUILayout.Space(12);
            var toggle = new GUIStyle(GUI.skin.toggle) { fontSize = 18 };
            toggle.normal.textColor = UiSkin.Ink;
            toggle.onNormal.textColor = UiSkin.Ink;
            toggle.hover.textColor = UiSkin.Ink;
            toggle.onHover.textColor = UiSkin.Ink;
            gm.FastGrowth = GUILayout.Toggle(gm.FastGrowth, "  Прискорений ріст рослин (для демо)", toggle);
            GUILayout.Space(6);
            bool fs = GUILayout.Toggle(Screen.fullScreen, "  Повноекранний режим", toggle);
            if (fs != Screen.fullScreen) Screen.fullScreen = fs;
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Назад", woodSmall, GUILayout.Height(46)))
            {
                gm.SaveSettings();
                gm.Sfx.Click();
                showSettings = false;
            }
            GUILayout.EndArea();
        }

        // ================= HUD =================

        void DrawHud(float vw)
        {
            var inv = gm.Inventory;

            // Ліворуч угорі: Насіння і Вода (як на ескізі)
            var left = new Rect(12, 12, 430, 94);
            GUI.Box(left, GUIContent.none, parchment);
            Icon(new Rect(left.x + 18, left.y + 10, 42, 42), Art.Tex("icon_seedbag"), Color.white);
            GUI.Label(new Rect(left.x + 64, left.y + 14, 170, 36), $"Насіння: {inv.TotalSeeds}", inkBold);
            Icon(new Rect(left.x + 222, left.y + 8, 48, 46), Art.Tex("tool_can"), Color.white);
            GUI.Label(new Rect(left.x + 274, left.y + 14, 150, 36), $"Вода: {inv.Water}", inkBold);
            string per = "";
            for (int i = 0; i < PlantSpecies.Count; i++)
                per += $"{PlantSpecies.Get((PlantType)i).ShortName} {inv.Seeds[i]}   ";
            GUI.Label(new Rect(left.x + 20, left.y + 56, left.width - 30, 26), per, inkSmall);

            // Праворуч угорі: День | час
            var right = new Rect(vw - 302, 12, 290, 94);
            GUI.Box(right, GUIContent.none, parchment);
            int total = Mathf.FloorToInt(gm.Clock.Minutes);
            GUI.Label(new Rect(right.x, right.y + 12, right.width, 36),
                $"<b>День {gm.Clock.Day} | {total / 60:00}:{total % 60:00}</b>", new GUIStyle(inkCenter) { fontSize = 24 });
            GUI.Label(new Rect(right.x, right.y + 52, right.width, 26),
                $"{gm.CurrentLocation} · {(gm.Clock.IsNight ? "ніч" : "день")}", new GUIStyle(inkSmall) { alignment = TextAnchor.MiddleCenter });

            // Завдання
            float qw = Mathf.Min(520f, vw - 784f);
            Rect quest = qw > 260f ? new Rect((vw - qw) / 2f, 12, qw, 94) : new Rect(12, 114, 430, 86);
            GUI.Box(quest, GUIContent.none, parchment);
            GUI.Label(new Rect(quest.x + 18, quest.y + 10, quest.width - 36, quest.height - 18),
                "<b>Завдання:</b> " + gm.Quests.Title, inkSmall);

            // Банер з назвою локації
            if (!string.IsNullOrEmpty(banner) && Time.unscaledTime < bannerUntil)
            {
                float bw = 420f;
                GUI.Label(new Rect((vw - bw) / 2f, 130, bw, 64), banner, new GUIStyle(sign) { fontSize = 28 });
            }

            // Повідомлення
            toasts.RemoveAll(t => Time.unscaledTime > t.Until);
            float ty = VH - 150;
            for (int i = toasts.Count - 1; i >= 0; i--)
            {
                var content = new GUIContent(toasts[i].Text);
                float w = Mathf.Min(760f, vw - 40f);
                float h = toast.CalcHeight(content, w);
                GUI.Label(new Rect((vw - w) / 2f, ty - h, w, h), content, toast);
                ty -= h + 6;
            }

            // Підказка взаємодії
            var target = gm.Player != null ? gm.Player.Target : null;
            if (target != null && Window == WindowType.None && gm.State == GameState.Playing)
            {
                var c = new GUIContent(target.Prompt);
                float w = Mathf.Min(prompt.CalcSize(c).x + 40f, vw - 40f);
                GUI.Label(new Rect((vw - w) / 2f, VH - 100, w, 46), c, prompt);
            }

            // Низ: клавіші керування
            GUI.DrawTexture(new Rect(0, VH - 44, vw, 44), texHintBar);
            GUI.Label(new Rect(0, VH - 42, vw, 40),
                "WASD / стрілки — рух     E — взаємодія     F — полити     I — інвентар     Esc — пауза", creamCenter);
        }

        void DrawWindow(float vw)
        {
            switch (Window)
            {
                case WindowType.Inventory: DrawInventory(vw); break;
                case WindowType.Bed: DrawBed(vw); break;
                case WindowType.Note: DrawNote(vw); break;
            }
        }

        // ================= Інвентар =================

        struct SlotInfo
        {
            public Texture2D Icon;
            public Color Tint;
            public string Count;
            public string Label;
            public string Title;
            public string Description;
        }

        List<SlotInfo> BuildSlots()
        {
            var inv = gm.Inventory;
            var list = new List<SlotInfo>();
            string[] labels = { "Звичайне", "Вологолюбне", "Світлолюбне", "Рідкісне" };
            for (int i = 0; i < PlantSpecies.Count; i++)
            {
                var t = (PlantType)i;
                var sp = PlantSpecies.Get(t);
                list.Add(new SlotInfo
                {
                    Icon = Art.SeedIcon(t), Tint = Art.SeedTint(t), Count = "x" + inv.Seeds[i], Label = labels[i],
                    Title = $"Насіння ({labels[i].ToLower()}): {sp.Name}",
                    Description = $"Можна висадити на вільну грядку. Потреби: {sp.Needs.ToLower()}."
                });
            }
            list.Add(new SlotInfo { Icon = Art.Tex("tool_can"), Tint = Color.white, Count = $"x{inv.Water}", Label = "Вода",
                Title = "Вода", Description = $"Запас води в лійці: {inv.Water} з {Inventory.MaxWater}. Поповнюється біля водойми." });
            list.Add(new SlotInfo { Icon = Art.Tex("tool_shovel"), Tint = Color.white, Count = "", Label = "Лопата",
                Title = "Лопата", Description = "Готує ґрунт на грядці перед посадкою." });
            list.Add(new SlotInfo { Icon = Art.Tex("tool_can"), Tint = new Color(0.75f, 0.95f, 0.70f), Count = "", Label = "Лійка",
                Title = "Лійка", Description = "Полив рослин: клавіша F біля грядки або кнопка у вікні рослини." });
            list.Add(new SlotInfo { Icon = Art.Tex("tool_container"), Tint = Color.white, Count = "", Label = "Контейнер",
                Title = "Контейнер для насіння", Description = "Зберігає зібране насіння. Насіння дорослих рослин можна збирати (G)." });
            return list;
        }

        void DrawInventory(float vw)
        {
            var r = CenterRect(vw, 900, 560);
            GUI.Box(r, GUIContent.none, parchment);
            GUI.Label(new Rect(r.x + 30, r.y + 18, 400, 40), "Інвентар (I)", new GUIStyle(inkTitle) { alignment = TextAnchor.MiddleLeft });

            var slots = BuildSlots();
            selectedSlot = Mathf.Clamp(selectedSlot, 0, slots.Count - 1);
            const float size = 118f, gap = 12f;
            float gx = r.x + 30, gy = r.y + 68;
            for (int i = 0; i < slots.Count; i++)
            {
                int col = i % 4, row = i / 4;
                var sr = new Rect(gx + col * (size + gap), gy + row * (size + gap), size, size);
                if (GUI.Button(sr, GUIContent.none, i == selectedSlot ? slotSelected : slot))
                {
                    selectedSlot = i;
                    gm.Sfx.Click();
                }
                var s = slots[i];
                Icon(new Rect(sr.x + 22, sr.y + 12, size - 44, size - 54), s.Icon, s.Tint);
                if (!string.IsNullOrEmpty(s.Count))
                    Shadowed(new Rect(sr.x, sr.y + size - 58, size, 26), "<b>" + s.Count + "</b>", new GUIStyle(creamCenter) { fontSize = 20 });
                Shadowed(new Rect(sr.x, sr.y + size - 34, size, 24), s.Label, creamSmall);
            }

            // Опис вибраного предмета
            float dw = 4 * size + 3 * gap;
            var desc = new Rect(gx, gy + 2 * (size + gap) + 4, dw, 130);
            GUI.Box(desc, GUIContent.none, parchment);
            var sel = slots[selectedSlot];
            GUI.Label(new Rect(desc.x + 20, desc.y + 14, desc.width - 40, 30), sel.Title, new GUIStyle(inkBold) { alignment = TextAnchor.MiddleCenter });
            GUI.Label(new Rect(desc.x + 20, desc.y + 48, desc.width - 40, 70), sel.Description, new GUIStyle(ink) { alignment = TextAnchor.UpperCenter, fontSize = 17 });

            // Права панель: завдання і журнал
            var side = new Rect(gx + dw + 24, gy, r.xMax - (gx + dw + 24) - 26, r.height - 96);
            GUI.Box(side, GUIContent.none, parchment);
            GUILayout.BeginArea(new Rect(side.x + 18, side.y + 14, side.width - 36, side.height - 24));
            GUILayout.Label("Завдання", new GUIStyle(inkTitle) { fontSize = 26 });
            GUILayout.Label(gm.Quests.Title, new GUIStyle(ink) { alignment = TextAnchor.UpperCenter, fontSize = 17 });
            GUILayout.Space(10);
            GUILayout.Label("Журнал записів", new GUIStyle(inkBold) { alignment = TextAnchor.MiddleCenter });
            bool any = false;
            for (int i = 0; i < Notes.Count; i++)
            {
                if (!gm.NotesRead[i]) continue;
                any = true;
                if (GUILayout.Button(Notes.Get(i).Title, new GUIStyle(woodSmall) { fontSize = 15 }, GUILayout.Height(36)))
                {
                    gm.Sfx.Click();
                    OpenNote(i);
                }
            }
            if (!any) GUILayout.Label("Поки що порожньо.", new GUIStyle(inkSmall) { alignment = TextAnchor.UpperCenter });
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Закрити (I)", woodSmall, GUILayout.Height(44))) { gm.Sfx.Click(); CloseWindow(); }
            GUILayout.EndArea();
        }

        // ================= Вікно рослини =================

        void Segments(Rect r, float value, Texture2D fill)
        {
            const int count = 5;
            int filled = value <= 0f ? 0 : Mathf.Clamp(Mathf.CeilToInt(value * count - 0.001f), 1, count);
            float gap = 8f, w = (r.width - gap * (count - 1)) / count;
            for (int i = 0; i < count; i++)
                GUI.DrawTexture(new Rect(r.x + i * (w + gap), r.y, w, r.height), i < filled ? fill : segGrey);
        }

        static string ConditionText(Plant p)
        {
            switch (p.Condition)
            {
                case PlantCondition.Growing: return "<color=#2e6b1e>Росте</color>";
                case PlantCondition.Grown: return "<color=#2e6b1e>Доросла, здорова</color>";
                case PlantCondition.NeedsWater: return "<color=#9a5200>Бракує води: ріст зупинено</color>";
                case PlantCondition.NeedsLight: return "<color=#9a5200>Бракує світла: ріст зупинено</color>";
                case PlantCondition.Wilting: return "<color=#a02010>В'яне! Терміново полийте</color>";
                default: return "<color=#6a2a20>Загинула</color>";
            }
        }

        void DrawBed(float vw)
        {
            var bed = CurrentBed;
            if (bed == null) { CloseWindow(); return; }
            var inv = gm.Inventory;

            var r = CenterRect(vw, 860, 440);
            GUI.Box(r, GUIContent.none, parchment);

            // Ліворуч: рамка із зображенням рослини
            var fr = new Rect(r.x + 26, r.y + 26, 290, r.height - 52);
            GUI.Box(fr, GUIContent.none, frame);
            Texture2D pic;
            Color picTint = Color.white;
            if (bed.HasPlant)
            {
                var p = bed.Plant;
                pic = Art.Tex(Art.PlantName(p.Type, p.Stage, p.Wilting, p.Dead));
                if (p.Dead) picTint = new Color(0.55f, 0.50f, 0.45f);
                if (pic == null) pic = SpriteFactory.Plant(p.Type, p.Stage, p.Dead).texture;
            }
            else
            {
                pic = Art.Tex("bed");
                if (pic == null) pic = SpriteFactory.Bed.texture;
            }
            Icon(new Rect(fr.x + 24, fr.y + 24, fr.width - 48, fr.height - 48), pic, picTint);

            // Праворуч: інформація
            var info = new Rect(fr.xMax + 26, r.y + 22, r.xMax - fr.xMax - 52, r.height - 44);
            string place = bed.Sunny ? "сонячна грядка" : "затінена грядка";

            if (!bed.HasPlant)
            {
                GUI.Label(new Rect(info.x, info.y, info.width, 40), "Порожня грядка", inkTitle);
                GUI.Label(new Rect(info.x, info.y + 40, info.width, 26),
                    $"{place} · світло зараз {Mathf.RoundToInt(bed.LightLevel * 100)}%", new GUIStyle(inkSmall) { alignment = TextAnchor.MiddleCenter });
                float y = info.y + 76;
                for (int i = 0; i < PlantSpecies.Count; i++)
                {
                    var t = (PlantType)i;
                    var sp = PlantSpecies.Get(t);
                    GUI.enabled = inv.Seeds[i] > 0;
                    var br = new Rect(info.x, y, info.width, 42);
                    if (Button(br, $"[{i + 1}] {sp.Name}  (є: {inv.Seeds[i]})", woodSmall)) gm.PlantSeed(bed, t);
                    Icon(new Rect(br.x + 10, br.y + 5, 32, 32), Art.SeedIcon(t), Art.SeedTint(t));
                    GUI.enabled = true;
                    GUI.Label(new Rect(info.x + 8, y + 42, info.width - 16, 22), sp.Needs, new GUIStyle(inkSmall) { fontSize = 14, alignment = TextAnchor.MiddleCenter });
                    y += 68;
                }
                if (inv.TotalSeeds == 0)
                    GUI.Label(new Rect(info.x, info.yMax - 56, info.width, 24), "Насіння немає. Пошукайте в парку на схід.", new GUIStyle(inkSmall) { alignment = TextAnchor.MiddleCenter });
                if (Button(new Rect(info.xMax - 200, info.yMax - 28, 200, 40), "Закрити (Esc)", woodSmall)) CloseWindow();
                return;
            }

            var plant = bed.Plant;
            var species = plant.Species;
            GUI.Label(new Rect(info.x, info.y, info.width, 40), species.Name, inkTitle);
            GUI.Label(new Rect(info.x, info.y + 42, info.width, 30), $"Стадія: {PlantSpecies.StageName(plant.Stage).ToLower()}", inkCenter);
            GUI.Label(new Rect(info.x, info.y + 72, info.width, 22), $"{place} · {species.Needs.ToLower()}", new GUIStyle(inkSmall) { fontSize = 14, alignment = TextAnchor.MiddleCenter });

            float labelW = 110f;
            float by = info.y + 108;
            if (!plant.Dead)
            {
                GUI.Label(new Rect(info.x, by, labelW, 34), "Вода", new GUIStyle(ink) { fontSize = 22, alignment = TextAnchor.MiddleLeft });
                Segments(new Rect(info.x + labelW, by + 2, info.width - labelW, 30), plant.WaterLevel, segBlue);
                by += 46;
                GUI.Label(new Rect(info.x, by, labelW, 34), "Світло", new GUIStyle(ink) { fontSize = 22, alignment = TextAnchor.MiddleLeft });
                Segments(new Rect(info.x + labelW, by + 2, info.width - labelW, 30), bed.LightLevel, segYellow);
                by += 36;
                GUI.Label(new Rect(info.x + labelW, by, info.width - labelW, 20),
                    $"потрібно світла від {Mathf.RoundToInt(species.MinLight * 100)}%" + (species.MinWater > 0.05f ? $", води від {Mathf.RoundToInt(species.MinWater * 100)}%" : ""),
                    new GUIStyle(inkSmall) { fontSize = 13 });
                by += 28;
            }

            string status;
            if (plant.Condition == PlantCondition.Growing)
            {
                float left = (species.StageDuration - plant.Growth) / Mathf.Max(0.01f, gm.GrowthMultiplier);
                status = $"До наступної стадії: ~{Mathf.CeilToInt(left)} с";
            }
            else status = ConditionText(plant);
            GUI.Label(new Rect(info.x, by, info.width, 30), status, inkCenter);

            float bw = (info.width - 16) / 2f;
            float bottom = info.yMax - 28;
            if (plant.Dead)
            {
                if (Button(new Rect(info.x, bottom, bw, 44), "Прибрати (E)", woodSmall)) gm.ClearBed(bed);
            }
            else
            {
                GUI.enabled = inv.Water > 0;
                if (Button(new Rect(info.x, bottom, bw, 44), $"Полити (E)  [{inv.Water}]", woodSmall)) gm.WaterBed(bed);
                GUI.enabled = true;
                if (plant.SeedReady && Button(new Rect(info.x, bottom - 52, info.width, 44), "Зібрати насіння (G)", woodSmall))
                    gm.CollectSeed(bed);
            }
            if (Button(new Rect(info.x + bw + 16, bottom, bw, 44), "Закрити (Esc)", woodSmall)) CloseWindow();
        }

        // ================= Записи =================

        void DrawNote(float vw)
        {
            var n = Notes.Get(currentNote);
            var r = CenterRect(vw, 640, 430);
            GUI.Box(r, GUIContent.none, parchment);
            GUILayout.BeginArea(new Rect(r.x + 34, r.y + 26, r.width - 68, r.height - 46));
            GUILayout.Label(n.Title, inkTitle);
            GUILayout.Space(10);
            GUILayout.Label(n.Text, ink);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Закрити (E)", woodSmall, GUILayout.Height(44))) { gm.Sfx.Click(); CloseWindow(); }
            GUILayout.EndArea();
        }

        // ================= Пауза і перемога =================

        void DrawPause(float vw)
        {
            Dim(vw);
            float w = Mathf.Min(400f, vw - 40f), x = (vw - w) / 2f;
            if (showSettings)
            {
                DrawSettings(new Rect(x - 20, 170, w + 40, 330));
                return;
            }
            GUI.Label(new Rect((vw - 360) / 2f, 80, 360, 96), "ПАУЗА", sign);
            float y = 210;
            if (Button(new Rect(x, y, w, 62), "Продовжити")) gm.Resume();
            y += 76;
            if (Button(new Rect(x, y, w, 62), "Налаштування")) showSettings = true;
            y += 76;
            if (Button(new Rect(x, y, w, 62), "Зберегти гру")) gm.ManualSave();
            y += 76;
            if (Button(new Rect(x, y, w, 62), "Головне меню")) gm.SaveAndExitToMenu();
        }

        void DrawVictory(float vw)
        {
            Dim(vw);
            float sw = Mathf.Min(700f, vw - 40f);
            GUI.Label(new Rect((vw - sw) / 2f, 90, sw, 100), "Теплицю відновлено!", new GUIStyle(sign) { fontSize = 40 });
            var tr = new Rect((vw - sw) / 2f, 210, sw, 150);
            GUI.Box(tr, GUIContent.none, parchment);
            GUI.Label(new Rect(tr.x + 30, tr.y + 20, tr.width - 60, tr.height - 40),
                "Ви виростили всі чотири види рослин. Екосистема центральної теплиці знову стабільна, " +
                "а світ поступово оживає. Дякуємо за гру!", new GUIStyle(ink) { alignment = TextAnchor.MiddleCenter, fontSize = 20 });
            float w = Mathf.Min(420f, vw - 40f), x = (vw - w) / 2f;
            if (Button(new Rect(x, 390, w, 62), "Вільне дослідження")) gm.ContinueFreeExploration();
            if (Button(new Rect(x, 466, w, 62), "Головне меню")) gm.SaveAndExitToMenu();
        }
    }
}
