using System.Collections.Generic;
using UnityEngine;

namespace TheLastBotanist
{
    public enum GameKey { Interact, Water, Collect, Inventory, Pause, Confirm, Seed1, Seed2, Seed3, Seed4 }

    /// <summary>
    /// Обгортка над клавіатурою без залежності від пакета Input System.
    /// Порядок: стандартний Input Manager (UnityEngine.Input), якщо він увімкнений;
    /// інакше пакет Input System (через reflection, якщо пакет встановлено);
    /// інакше події IMGUI (їх передає GameUI.OnGUI). Гра керується за будь-яких налаштувань.
    /// </summary>
    public static class GameInput
    {
        static readonly KeyCode[][] map =
        {
            new[] { KeyCode.E },                                // Interact
            new[] { KeyCode.F },                                // Water
            new[] { KeyCode.G },                                // Collect
            new[] { KeyCode.I, KeyCode.Tab },                   // Inventory
            new[] { KeyCode.Escape, KeyCode.P },                // Pause
            new[] { KeyCode.Return, KeyCode.KeypadEnter, KeyCode.Space }, // Confirm
            new[] { KeyCode.Alpha1, KeyCode.Keypad1 },
            new[] { KeyCode.Alpha2, KeyCode.Keypad2 },
            new[] { KeyCode.Alpha3, KeyCode.Keypad3 },
            new[] { KeyCode.Alpha4, KeyCode.Keypad4 },
        };

        // ---- запасний варіант: події IMGUI ----
        static readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
        static readonly Dictionary<KeyCode, int> downFrame = new Dictionary<KeyCode, int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            held.Clear();
            downFrame.Clear();
        }

        /// <summary>Викликається з OnGUI: запам'ятовує натискання клавіш.</summary>
        public static void FeedGuiEvent(Event e)
        {
            if (e == null || e.keyCode == KeyCode.None) return;
            if (e.type == EventType.KeyDown)
            {
                if (held.Add(e.keyCode)) downFrame[e.keyCode] = Time.frameCount;
            }
            else if (e.type == EventType.KeyUp)
            {
                held.Remove(e.keyCode);
            }
        }

        public static void ReleaseAll() => held.Clear();

        static bool GuiHeld(KeyCode k) => held.Contains(k);

        // OnGUI виконується після Update, тому натискання з кадру N видно в Update кадру N+1.
        static bool GuiPressed(KeyCode k) => downFrame.TryGetValue(k, out int f) && Time.frameCount - f == 1;

        static bool KeyHeld(KeyCode k)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(k);
#else
            return NewInput.Available ? NewInput.Held(k) : GuiHeld(k);
#endif
        }

        static bool KeyPressed(KeyCode k)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(k);
#else
            return NewInput.Available ? NewInput.Pressed(k) : GuiPressed(k);
#endif
        }

        /// <summary>
        /// Читання клавіатури з пакета Input System через reflection: проєкт компілюється
        /// і без цього пакета, а якщо пакет є (шаблони Unity 6), клавіші читаються через нього.
        /// </summary>
        static class NewInput
        {
            static bool initialized;
            static System.Type keyEnum;
            static System.Reflection.PropertyInfo currentProp, itemProp, isPressedProp, wasPressedProp;
            static readonly Dictionary<KeyCode, object> keys = new Dictionary<KeyCode, object>();

            public static bool Available
            {
                get
                {
                    Init();
                    return currentProp != null && currentProp.GetValue(null) != null;
                }
            }

            static void Init()
            {
                if (initialized) return;
                initialized = true;
                try
                {
                    var kb = System.Type.GetType("UnityEngine.InputSystem.Keyboard, Unity.InputSystem");
                    keyEnum = System.Type.GetType("UnityEngine.InputSystem.Key, Unity.InputSystem");
                    var button = System.Type.GetType("UnityEngine.InputSystem.Controls.ButtonControl, Unity.InputSystem");
                    if (kb == null || keyEnum == null || button == null) return;
                    itemProp = kb.GetProperty("Item", new[] { keyEnum });
                    isPressedProp = button.GetProperty("isPressed");
                    wasPressedProp = button.GetProperty("wasPressedThisFrame");
                    if (itemProp != null && isPressedProp != null && wasPressedProp != null)
                        currentProp = kb.GetProperty("current", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                }
                catch (System.Exception)
                {
                    currentProp = null;
                }
            }

            static string KeyName(KeyCode k)
            {
                switch (k)
                {
                    case KeyCode.Return: return "Enter";
                    case KeyCode.KeypadEnter: return "NumpadEnter";
                    case KeyCode.Alpha1: return "Digit1";
                    case KeyCode.Alpha2: return "Digit2";
                    case KeyCode.Alpha3: return "Digit3";
                    case KeyCode.Alpha4: return "Digit4";
                    case KeyCode.Keypad1: return "Numpad1";
                    case KeyCode.Keypad2: return "Numpad2";
                    case KeyCode.Keypad3: return "Numpad3";
                    case KeyCode.Keypad4: return "Numpad4";
                    default: return k.ToString(); // E, F, W, Escape, Space, Tab, LeftArrow ...
                }
            }

            static object Control(KeyCode k)
            {
                var kb = currentProp.GetValue(null);
                if (kb == null) return null;
                if (!keys.TryGetValue(k, out var key))
                {
                    try { key = System.Enum.Parse(keyEnum, KeyName(k)); }
                    catch (System.Exception) { key = null; }
                    keys[k] = key;
                }
                if (key == null) return null;
                try { return itemProp.GetValue(kb, new[] { key }); }
                catch (System.Exception) { return null; }
            }

            public static bool Held(KeyCode k)
            {
                var c = Control(k);
                return c != null && (bool)isPressedProp.GetValue(c);
            }

            public static bool Pressed(KeyCode k)
            {
                var c = Control(k);
                return c != null && (bool)wasPressedProp.GetValue(c);
            }
        }

        public static Vector2 Move()
        {
            float x = 0f, y = 0f;
            if (KeyHeld(KeyCode.A) || KeyHeld(KeyCode.LeftArrow)) x -= 1f;
            if (KeyHeld(KeyCode.D) || KeyHeld(KeyCode.RightArrow)) x += 1f;
            if (KeyHeld(KeyCode.S) || KeyHeld(KeyCode.DownArrow)) y -= 1f;
            if (KeyHeld(KeyCode.W) || KeyHeld(KeyCode.UpArrow)) y += 1f;
            var v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        public static bool Pressed(GameKey key)
        {
            foreach (var k in map[(int)key])
                if (KeyPressed(k)) return true;
            return false;
        }
    }
}
