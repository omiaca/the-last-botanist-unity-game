using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheLastBotanist.EditorTools
{
    /// <summary>
    /// Автоматичне налаштування проєкту при першому відкритті:
    /// створює сцену Assets/Scenes/TheLastBotanist.unity, додає її до списку сцен збірки
    /// та задає назву гри і розмір вікна. Те саме доступне в меню "The Last Botanist".
    /// </summary>
    [InitializeOnLoad]
    public static class BotanistProjectSetup
    {
        public const string ScenePath = "Assets/Scenes/TheLastBotanist.unity";
        const string SessionKey = "TLB_SetupChecked";

        static BotanistProjectSetup()
        {
            EditorApplication.delayCall += AutoSetup;
        }

        static void AutoSetup()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);

            ApplyPlayerSettings();
            if (!File.Exists(ScenePath))
            {
                CreateScene(askToSave: false);
                Debug.Log("[The Last Botanist] Сцену створено: " + ScenePath + ". Натисніть Play, щоб почати гру.");
            }
            else
            {
                EnsureSceneInBuild();
            }
        }

        [MenuItem("The Last Botanist/Створити (перестворити) сцену гри")]
        static void CreateSceneMenu() => CreateScene(askToSave: true);

        [MenuItem("The Last Botanist/Відкрити сцену гри")]
        static void OpenSceneMenu()
        {
            if (!File.Exists(ScenePath)) { CreateScene(askToSave: true); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("The Last Botanist/Скинути збереження гри")]
        static void ResetSave()
        {
            PlayerPrefs.DeleteKey("TheLastBotanist_Save_v1");
            PlayerPrefs.Save();
            Debug.Log("[The Last Botanist] Збереження видалено.");
        }

        [MenuItem("The Last Botanist/Зібрати гру для macOS")]
        static void BuildMac()
        {
            if (!File.Exists(ScenePath)) CreateScene(askToSave: true);
            EnsureSceneInBuild();
            ApplyPlayerSettings();
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/macOS/TheLastBotanist.app",
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log("[The Last Botanist] Збірку готово: Builds/macOS/TheLastBotanist.app");
                EditorUtility.RevealInFinder("Builds/macOS/TheLastBotanist.app");
            }
            else
            {
                Debug.LogError("[The Last Botanist] Збірка не вдалася: " + report.summary.result + ". Дивіться повідомлення в Console.");
            }
        }

        static void CreateScene(bool askToSave)
        {
            if (askToSave && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.10f, 0.09f);
            camGo.transform.position = new Vector3(24f, -21f, -10f);
            camGo.AddComponent<AudioListener>();

            var game = new GameObject("Game");
            game.AddComponent<GameManager>();

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EnsureSceneInBuild();
        }

        static void EnsureSceneInBuild()
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (list.Exists(s => s.path == ScenePath)) return;
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "The Last Botanist";
            if (PlayerSettings.companyName == "DefaultCompany") PlayerSettings.companyName = "NURE Student";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            // Гра двовимірна: перемикаємо редактор у 2D-режим.
            EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.in2DMode = true;
        }
    }
}
