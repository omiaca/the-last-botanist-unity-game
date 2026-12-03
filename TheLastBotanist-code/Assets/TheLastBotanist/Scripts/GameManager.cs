using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>
    /// Головний керуючий клас гри: стани (меню, гра, пауза, перемога), побудова світу,
    /// обробка клавіш, ігрові події (посадка, полив, ріст), збереження прогресу.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Instance = null;

        public GameState State { get; private set; } = GameState.MainMenu;
        public Inventory Inventory { get; private set; } = new Inventory();
        public GameClock Clock { get; private set; } = new GameClock();
        public QuestManager Quests { get; private set; }
        public World World { get; private set; }
        public GameUI UI { get; private set; }
        public Sfx Sfx { get; private set; }
        public Camera Cam { get; private set; }
        public Player Player => World != null ? World.Player : null;

        public bool ChestLooted;
        public bool[] NotesRead = new bool[Notes.Count];
        public string CurrentLocation { get; private set; } = "";

        // Налаштування
        public float Volume = 0.7f;
        public bool FastGrowth;
        public float GrowthMultiplier => FastGrowth ? 2.5f : 1f;

        public bool CanControlPlayer => State == GameState.Playing && UI.Window == WindowType.None;
        public bool GameActive => State != GameState.MainMenu;

        CameraFollow camFollow;
        SpriteRenderer nightOverlay;
        float autosaveTimer;
        float lookTimer;
        const float AutosaveInterval = 20f;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Application.targetFrameRate = 60;
            Time.timeScale = 1f;

            Volume = PlayerPrefs.GetFloat("TLB_Volume", 0.7f);
            FastGrowth = PlayerPrefs.GetInt("TLB_FastGrowth", 0) == 1;

            Quests = new QuestManager(this);
            Sfx = gameObject.AddComponent<Sfx>();
            UI = gameObject.AddComponent<GameUI>();
            SetupCamera();
            EnterMainMenu();
        }

        void SetupCamera()
        {
            Cam = Camera.main;
            if (Cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                Cam = camGo.AddComponent<Camera>();
            }
            if (Cam.GetComponent<AudioListener>() == null) Cam.gameObject.AddComponent<AudioListener>();
            Cam.orthographic = true;
            Cam.orthographicSize = 6.5f;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = new Color(0.12f, 0.10f, 0.09f);
            Cam.transparencySortMode = TransparencySortMode.CustomAxis;
            Cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
            Cam.transform.position = new Vector3(24f, -21f, -10f);

            camFollow = Cam.GetComponent<CameraFollow>();
            if (camFollow == null) camFollow = Cam.gameObject.AddComponent<CameraFollow>();

            // Затемнення вночі (зміна часу доби).
            var overlay = new GameObject("NightOverlay");
            overlay.transform.SetParent(Cam.transform, false);
            overlay.transform.localPosition = new Vector3(0f, 0f, 5f);
            overlay.transform.localScale = new Vector3(200f, 200f, 1f);
            nightOverlay = overlay.AddComponent<SpriteRenderer>();
            nightOverlay.sprite = SpriteFactory.White;
            nightOverlay.sortingOrder = 1000;
            nightOverlay.color = new Color(0.03f, 0.05f, 0.18f, 0f);

            AddGlobalLight2D();
        }

        /// <summary>
        /// Якщо проєкт використовує URP з 2D Renderer (шаблон "Universal 2D"), додаємо глобальне
        /// 2D-світло, щоб спрайти не були темними. У Built-in pipeline цей крок нічого не робить.
        /// </summary>
        void AddGlobalLight2D()
        {
            try
            {
                var lightType = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
                if (lightType == null) return;
                var go = new GameObject("Global Light 2D");
                var light = go.AddComponent(lightType);
                var typeProp = lightType.GetProperty("lightType");
                if (typeProp != null && typeProp.CanWrite)
                    typeProp.SetValue(light, System.Enum.Parse(typeProp.PropertyType, "Global"));
                var intensity = lightType.GetProperty("intensity");
                if (intensity != null && intensity.CanWrite) intensity.SetValue(light, 1f);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Global Light 2D не додано: " + e.Message);
            }        }

        // ================= Стани гри =================

        public void EnterMainMenu()
        {
            Time.timeScale = 1f;
            BuildWorld(null);
            State = GameState.MainMenu;
            camFollow.Target = null;
            UI.CloseWindow();
        }

        public void StartNewGame()
        {
            BuildWorld(null);
            State = GameState.Playing;
            Time.timeScale = 1f;
            camFollow.Target = Player.transform;
            camFollow.Snap();
            UI.ClearToasts();
            UI.Toast("Ви знайшли занедбану теплицю. Прочитайте записку (праворуч угорі) і знайдіть насіння.");
            Save();
        }

        public void ContinueGame()
        {
            var data = SaveSystem.Load();
            if (data == null)
            {
                StartNewGame();
                return;
            }
            BuildWorld(data);
            State = GameState.Playing;
            Time.timeScale = 1f;
            camFollow.Target = Player.transform;
            camFollow.Snap();
            UI.ClearToasts();
            UI.Toast("Гру завантажено.");
        }

        public void Pause()
        {
            if (State != GameState.Playing) return;
            UI.CloseWindow();
            State = GameState.Paused;
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            if (State != GameState.Paused) return;
            State = GameState.Playing;
            Time.timeScale = 1f;
        }

        public void SaveAndExitToMenu()
        {
            Save();
            EnterMainMenu();
        }

        public void Win()
        {
            State = GameState.Victory;
            Time.timeScale = 0f;
            UI.CloseWindow();
            Sfx.Unlock();
            Save();
        }

        public void ContinueFreeExploration()
        {
            State = GameState.Playing;
            Time.timeScale = 1f;
            UI.Toast("Режим вільного дослідження. Доглядайте за теплицею та досліджуйте світ.");
        }

        public void QuitGame()
        {
            if (GameActive) Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void SaveSettings()
        {
            PlayerPrefs.SetFloat("TLB_Volume", Volume);
            PlayerPrefs.SetInt("TLB_FastGrowth", FastGrowth ? 1 : 0);
            PlayerPrefs.Save();
        }

        // ================= Світ =================

        void BuildWorld(SaveData data)
        {
            if (World != null && World.Root != null)
            {
                World.Root.gameObject.SetActive(false);
                Destroy(World.Root.gameObject);
            }
            Interactable.All.Clear();

            Inventory = new Inventory();
            Clock = new GameClock();
            Quests.Reset();
            ChestLooted = false;
            NotesRead = new bool[Notes.Count];

            World = WorldBuilder.Build(this);
            if (data != null) ApplySave(data);
            Quests.ApplyGatesSilently();
            CurrentLocation = World.LocationAt(Player.transform.position);
            UpdateWorldLook();
        }

        public void OpenGate(int id, bool announce)
        {
            if (World.Gates.TryGetValue(id, out var gate) && gate != null && !gate.IsOpen)
            {
                gate.Open();
                if (announce) Sfx.Unlock();
            }
        }

        void UpdateWorldLook()
        {
            // Зміна вигляду теплиці по мірі відновлення: підлога зеленіє.
            int adult = 0;
            foreach (var bed in World.Beds)
                if (bed.HasPlant && !bed.Plant.Dead && bed.Plant.Stage == GrowthStage.Adult) adult++;
            float t = Mathf.Clamp01(adult / 6f);
            if (Quests.Index >= QuestManager.FinalIndex) t = 1f;
            var col = Color.Lerp(WorldBuilder.GreenhouseDusty, WorldBuilder.GreenhouseLush, t);
            foreach (var sr in World.GreenhouseFloor) sr.color = col;
        }

        // ================= Цикл =================

        void Update()
        {
            switch (State)
            {
                case GameState.Playing:
                    HandlePlayingInput();
                    if (State != GameState.Playing) break;
                    Clock.Tick(Time.deltaTime);
                    TrackLocation();
                    lookTimer -= Time.deltaTime;
                    if (lookTimer <= 0f)
                    {
                        lookTimer = 0.5f;
                        UpdateWorldLook();
                    }
                    autosaveTimer += Time.deltaTime;
                    if (autosaveTimer >= AutosaveInterval)
                    {
                        autosaveTimer = 0f;
                        Save();
                    }
                    break;
                case GameState.Paused:
                    if (GameInput.Pressed(GameKey.Pause)) Resume();
                    break;
                case GameState.Victory:
                    if (GameInput.Pressed(GameKey.Confirm)) ContinueFreeExploration();
                    break;
            }

            float night = Mathf.InverseLerp(1f, GameClock.NightLight, Clock.Daylight);
            if (State == GameState.MainMenu) night = 0f;
            nightOverlay.color = new Color(0.03f, 0.05f, 0.18f, night * 0.55f);
        }

        void HandlePlayingInput()
        {
            if (UI.Window != WindowType.None)
            {
                if (GameInput.Pressed(GameKey.Pause)) { UI.CloseWindow(); return; }
                switch (UI.Window)
                {
                    case WindowType.Bed:
                        var bed = UI.CurrentBed;
                        // Як на ескізі вікна рослини: E — полити (або прибрати загиблу), Esc — закрити.
                        if (GameInput.Pressed(GameKey.Interact) || GameInput.Pressed(GameKey.Water))
                        {
                            if (bed != null && bed.HasPlant) BedPrimaryAction(bed);
                            else UI.CloseWindow();
                        }
                        else if (GameInput.Pressed(GameKey.Collect)) CollectSeed(bed);
                        else if (GameInput.Pressed(GameKey.Seed1)) PlantSeed(bed, PlantType.Common);
                        else if (GameInput.Pressed(GameKey.Seed2)) PlantSeed(bed, PlantType.MoistureLoving);
                        else if (GameInput.Pressed(GameKey.Seed3)) PlantSeed(bed, PlantType.LightLoving);
                        else if (GameInput.Pressed(GameKey.Seed4)) PlantSeed(bed, PlantType.Rare);
                        break;
                    case WindowType.Inventory:
                        if (GameInput.Pressed(GameKey.Inventory) || GameInput.Pressed(GameKey.Interact)) UI.CloseWindow();
                        break;
                    case WindowType.Note:
                        if (GameInput.Pressed(GameKey.Interact) || GameInput.Pressed(GameKey.Confirm)) UI.CloseWindow();
                        break;
                }
                return;
            }

            if (GameInput.Pressed(GameKey.Pause)) Pause();
            else if (GameInput.Pressed(GameKey.Inventory)) UI.OpenInventory();
            else if (GameInput.Pressed(GameKey.Interact)) Player.TryInteract();
            else if (GameInput.Pressed(GameKey.Water)) Player.TrySecondary();
            else if (GameInput.Pressed(GameKey.Collect) && Player.Target is GardenBed gb) CollectSeed(gb);
        }

        void TrackLocation()
        {
            string loc = World.LocationAt(Player.transform.position);
            if (loc == CurrentLocation || string.IsNullOrEmpty(loc)) return;
            CurrentLocation = loc;
            if (loc != "Стежка") UI.ShowLocationBanner(loc);
            if (World.TileAt(Player.transform.position) == 'f' || loc == "Лісова зона")
            {
                if (!Quests.ForestVisited)
                {
                    Quests.ForestVisited = true;
                    Quests.Check();
                }
            }
        }

        // ================= Ігрові дії =================

        public void PlantSeed(GardenBed bed, PlantType type)
        {
            if (bed == null) return;
            var sp = PlantSpecies.Get(type);
            if (bed.HasPlant)
            {
                UI.Toast("Грядка вже зайнята.");
                return;
            }
            if (!Inventory.TakeSeed(type))
            {
                Sfx.Warn();
                UI.Toast($"Немає насіння: {sp.Name}.");
                return;
            }
            bed.PlantSeed(type);
            Sfx.PlantSeed();
            UI.Toast($"Посаджено: {sp.Name}. Не забудьте полити (F).");
        }

        /// <summary>F біля грядки: полити, або прибрати загиблу рослину.</summary>
        public void BedPrimaryAction(GardenBed bed)
        {
            if (bed == null) return;
            if (!bed.HasPlant)
            {
                UI.OpenBed(bed);
                return;
            }
            if (bed.Plant.Dead) ClearBed(bed);
            else WaterBed(bed);
        }

        public void WaterBed(GardenBed bed)
        {
            if (bed == null || !bed.HasPlant || bed.Plant.Dead) return;
            if (!Inventory.UseWater())
            {
                Sfx.Warn();
                UI.Toast(Quests.Index >= 1
                    ? "Лійка порожня! Наберіть воду біля водойми (на південь)."
                    : "Лійка порожня! Виконайте завдання, щоб відкрити водойму.");
                return;
            }
            bool wasWilting = bed.Plant.Wilting;
            bool first = bed.Plant.Water();
            Sfx.Water();
            if (wasWilting) UI.Toast("Рослину врятовано від в'янення!");
            if (first)
            {
                Quests.WateredPlants++;
                Quests.Check();
            }
        }

        public void ClearBed(GardenBed bed)
        {
            if (bed == null || !bed.HasPlant) return;
            bed.Clear();
            Sfx.Click();
            UI.Toast("Грядку звільнено. Можна садити знову.");
        }

        public void CollectSeed(GardenBed bed)
        {
            if (bed == null || !bed.HasPlant || bed.Plant.Dead) return;
            if (!bed.Plant.TakeSeed())
            {
                UI.Toast("Насіння ще не дозріло.");
                return;
            }
            Inventory.AddSeed(bed.Plant.Type, 2);
            Sfx.Pickup();
            UI.Toast($"Зібрано 2 насінини: {bed.Plant.Species.Name}.");
        }

        public void RefillWater()
        {
            if (Inventory.Water >= Inventory.MaxWater)
            {
                UI.Toast("Лійка вже повна.");
                return;
            }
            Inventory.RefillWater();
            Sfx.Water();
            UI.Toast($"Лійку наповнено ({Inventory.MaxWater}/{Inventory.MaxWater}).");
        }

        public void OpenChest()
        {
            if (ChestLooted)
            {
                UI.Toast("Сховище порожнє. Більше насіння — у парку.");
                return;
            }
            ChestLooted = true;
            Inventory.AddSeed(PlantType.Common, 1);
            Sfx.Pickup();
            UI.Toast("У сховищі знайдено старі запаси: +1 насіння ромашки. Лійка, лопата і контейнер для насіння вже з вами.");
        }

        public void ReadNote(int index)
        {
            NotesRead[index] = true;
            UI.OpenNote(index);
            Sfx.Click();
            Quests.Check();
        }

        // ================= Події рослин =================

        public void OnSeedPicked(PlantType type)
        {
            Inventory.AddSeed(type);
            Sfx.Pickup();
            UI.Toast($"+1 насіння: {PlantSpecies.Get(type).Name}");
        }

        public void OnPlantStageChanged(GardenBed bed)
        {
            var p = bed.Plant;
            Sfx.Grow();
            UI.Toast($"{p.Species.Name}: {PlantSpecies.StageName(p.Stage).ToLower()}");
            if (p.Stage == GrowthStage.Adult)
            {
                Quests.GrownTypes[(int)p.Type] = true;
                Quests.Check();
            }
        }

        public void OnPlantWilting(GardenBed bed)
        {
            Sfx.Warn();
            UI.Toast($"{bed.Plant.Species.Name} в'яне! Полийте її якнайшвидше.");
        }

        public void OnPlantDied(GardenBed bed)
        {
            Sfx.Warn();
            UI.Toast($"{bed.Plant.Species.Name} загинула. Приберіть грядку (F) і посадіть знову.");
        }

        // ================= Збереження =================

        public void Save()
        {
            if (!GameActive || World == null || Player == null) return;
            SaveSystem.Save(CreateSave());
        }

        public void ManualSave()
        {
            Save();
            UI.Toast("Гру збережено.");
        }

        SaveData CreateSave()
        {
            var d = new SaveData
            {
                playerX = Player.transform.position.x,
                playerY = Player.transform.position.y,
                seeds = (int[])Inventory.Seeds.Clone(),
                water = Inventory.Water,
                questIndex = Quests.Index,
                wateredPlants = Quests.WateredPlants,
                grownTypes = (bool[])Quests.GrownTypes.Clone(),
                forestVisited = Quests.ForestVisited,
                notesRead = (bool[])NotesRead.Clone(),
                chestLooted = ChestLooted,
                day = Clock.Day,
                minutes = Clock.Minutes,
                beds = new BedSave[World.Beds.Count]
            };
            for (int i = 0; i < World.Beds.Count; i++)
            {
                var s = new BedSave();
                if (World.Beds[i].HasPlant) World.Beds[i].Plant.WriteTo(s);
                d.beds[i] = s;
            }
            return d;
        }

        void ApplySave(SaveData d)
        {
            Player.Teleport(new Vector2(d.playerX, d.playerY));
            if (d.seeds != null)
                for (int i = 0; i < Inventory.Seeds.Length && i < d.seeds.Length; i++) Inventory.Seeds[i] = d.seeds[i];
            Inventory.Water = Mathf.Clamp(d.water, 0, Inventory.MaxWater);
            Quests.Index = Mathf.Clamp(d.questIndex, 0, QuestManager.FinalIndex);
            Quests.WateredPlants = d.wateredPlants;
            if (d.grownTypes != null)
                for (int i = 0; i < Quests.GrownTypes.Length && i < d.grownTypes.Length; i++) Quests.GrownTypes[i] = d.grownTypes[i];
            Quests.ForestVisited = d.forestVisited;
            if (d.notesRead != null)
                for (int i = 0; i < NotesRead.Length && i < d.notesRead.Length; i++) NotesRead[i] = d.notesRead[i];
            ChestLooted = d.chestLooted;
            Clock.Day = Mathf.Max(1, d.day);
            Clock.Minutes = d.minutes;
            if (d.beds != null)
            {
                for (int i = 0; i < World.Beds.Count && i < d.beds.Length; i++)
                {
                    var s = d.beds[i];
                    if (s == null || !s.hasPlant) continue;
                    World.Beds[i].PlantSeed((PlantType)Mathf.Clamp(s.type, 0, PlantSpecies.Count - 1));
                    World.Beds[i].Plant.Restore(s);
                }
            }
        }

        void OnApplicationQuit()
        {
            Save();
        }
    }
}
