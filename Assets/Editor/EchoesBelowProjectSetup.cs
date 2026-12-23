#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using EchoesBelow.Audio;
using EchoesBelow.Core;
using EchoesBelow.Environment;
using EchoesBelow.Gameplay;
using EchoesBelow.Player;
using EchoesBelow.Save;
using EchoesBelow.UI;

namespace EchoesBelow.EditorTools
{
    public static class EchoesBelowProjectSetup
    {
        [MenuItem("Echoes Below/Build Complete Vertical Slice")]
        public static void BuildCompleteVerticalSlice()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Directional Sun Light filtering through ocean surface
            var sunGo = new GameObject("SunLight_OceanSurface");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(0.32f, 0.72f, 0.92f);
            sun.intensity = 1.25f;
            sunGo.transform.rotation = Quaternion.Euler(55f, -25f, 0f);

            // Core Managers
            var managers = new GameObject("GameManagers");
            managers.AddComponent<GameManager>();
            managers.AddComponent<AudioManager>();
            managers.AddComponent<InventorySystem>();
            managers.AddComponent<MissionSystem>();
            managers.AddComponent<EnvironmentalEventManager>();
            managers.AddComponent<SaveSystem>();
            managers.AddComponent<UIManager>();

            // Level Builder
            var builderGo = new GameObject("EchoesBelowLevel");
            var builder = builderGo.AddComponent<EchoesBelowLevelBuilder>();
            builder.BuildVerticalSlice();

            // First-Person Diver Player
            var player = new GameObject("Player_Diver");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, -9.5f, -9f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.45f;
            player.AddComponent<PlayerController>();

            var camGo = new GameObject("DiverCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(player.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.015f, 0.065f, 0.105f);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 180f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<DiverCameraEffects>();

            var lightGo = new GameObject("Flashlight_Spot");
            lightGo.transform.SetParent(camGo.transform, false);
            lightGo.AddComponent<Light>();

            const string scenePath = "Assets/Scenes/EchoesBelowVerticalSlice.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);

            Debug.Log("[Echoes Below] Vertical slice scene generated and saved to " + scenePath);
        }
    }
}
#endif
