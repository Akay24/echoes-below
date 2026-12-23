using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using EchoesBelow.Save;

namespace EchoesBelow.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Initial State")]
        [SerializeField] private GameState initialState = GameState.MainMenu;
        [SerializeField] private string gameplaySceneName = "EchoesBelowVerticalSlice";

        [Header("Settings")]
        [SerializeField] private GraphicsTier defaultGraphicsTier = GraphicsTier.High;
        [SerializeField, Range(0.1f, 3f)] private float mouseSensitivity = 1.2f;
        [SerializeField, Range(0f, 1f)] private float masterVolume = 0.85f;

        public GameState CurrentState { get; private set; }
        public GraphicsTier CurrentGraphicsTier { get; private set; }
        public float MouseSensitivity => mouseSensitivity;
        public float MasterVolume => masterVolume;
        public bool IsPowerRestored { get; private set; }
        public float ElapsedMissionTime { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            mouseSensitivity = PlayerPrefs.GetFloat("eb_sens", mouseSensitivity);
            masterVolume = PlayerPrefs.GetFloat("eb_vol", masterVolume);
            CurrentGraphicsTier = (GraphicsTier)PlayerPrefs.GetInt("eb_gfx", (int)defaultGraphicsTier);
            ApplyGraphicsTier(CurrentGraphicsTier);
            AudioListener.volume = masterVolume;

            SetState(initialState);
        }

        private void OnEnable()
        {
            EventBus.OnPowerRestored += HandlePowerRestored;
            EventBus.OnMissionCompleted += HandleMissionCompleted;
        }

        private void OnDisable()
        {
            EventBus.OnPowerRestored -= HandlePowerRestored;
            EventBus.OnMissionCompleted -= HandleMissionCompleted;
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                ElapsedMissionTime += Time.deltaTime;
            }
        }

        public void SetState(GameState nextState)
        {
            CurrentState = nextState;

            bool gameplayActive = nextState == GameState.Playing || nextState == GameState.Cinematic;
            Time.timeScale = (nextState == GameState.Paused || nextState == GameState.Inventory) ? 0f : 1f;

            Cursor.lockState = gameplayActive ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !gameplayActive;

            EventBus.RaiseGameStateChanged(nextState);
        }

        public void StartNewGame()
        {
            IsPowerRestored = false;
            ElapsedMissionTime = 0f;
            SaveSystem.DeleteSave();

            if (SceneManager.GetActiveScene().name != gameplaySceneName &&
                Application.CanStreamedLevelBeLoaded(gameplaySceneName))
            {
                SceneManager.LoadScene(gameplaySceneName);
            }

            SetState(GameState.Playing);
            EventBus.RaiseNotification("MISSION START — Reach the Research Station");
        }

        public void ContinueGame()
        {
            if (!SaveSystem.HasSave())
            {
                StartNewGame();
                return;
            }

            SaveSystem.Instance?.LoadGame();
            SetState(GameState.Playing);
            EventBus.RaiseNotification("Mission resumed from last save.");
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
                SetState(GameState.Paused);
            else if (CurrentState == GameState.Paused || CurrentState == GameState.Inventory)
                SetState(GameState.Playing);
        }

        public void ToggleInventory()
        {
            if (CurrentState == GameState.Playing)
                SetState(GameState.Inventory);
            else if (CurrentState == GameState.Inventory)
                SetState(GameState.Playing);
        }

        public void RestartMission()
        {
            IsPowerRestored = false;
            ElapsedMissionTime = 0f;
            Time.timeScale = 1f;
            SaveSystem.DeleteSave();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            SetState(GameState.Playing);
        }

        public void ReturnToMainMenu()
        {
            SaveSystem.Instance?.SaveGame();
            SetState(GameState.MainMenu);
        }

        public void QuitGame()
        {
            SaveSystem.Instance?.SaveGame();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void SetMouseSensitivity(float value)
        {
            mouseSensitivity = Mathf.Clamp(value, 0.1f, 3f);
            PlayerPrefs.SetFloat("eb_sens", mouseSensitivity);
        }

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            AudioListener.volume = masterVolume;
            PlayerPrefs.SetFloat("eb_vol", masterVolume);
        }

        public void ApplyGraphicsTier(GraphicsTier tier)
        {
            CurrentGraphicsTier = tier;
            PlayerPrefs.SetInt("eb_gfx", (int)tier);

            int maxLevel = Mathf.Max(0, QualitySettings.names.Length - 1);
            int targetLevel = Mathf.Clamp((int)tier, 0, maxLevel);
            if (QualitySettings.names.Length > 0)
            {
                QualitySettings.SetQualityLevel(targetLevel, true);
            }

            switch (tier)
            {
                case GraphicsTier.Low:
                    QualitySettings.shadowDistance = 18f;
                    QualitySettings.lodBias = 0.7f;
                    RenderSettings.fogDensity = 0.042f;
                    break;
                case GraphicsTier.Medium:
                    QualitySettings.shadowDistance = 32f;
                    QualitySettings.lodBias = 1.0f;
                    RenderSettings.fogDensity = 0.035f;
                    break;
                case GraphicsTier.High:
                    QualitySettings.shadowDistance = 52f;
                    QualitySettings.lodBias = 1.4f;
                    RenderSettings.fogDensity = 0.028f;
                    break;
                case GraphicsTier.Ultra:
                    QualitySettings.shadowDistance = 80f;
                    QualitySettings.lodBias = 2.0f;
                    RenderSettings.fogDensity = 0.024f;
                    break;
            }

            EventBus.RaiseGraphicsTierChanged(tier);
        }

        public void SetPowerRestored(bool restored)
        {
            IsPowerRestored = restored;
            if (restored) EventBus.RaisePowerRestored();
        }

        private void HandlePowerRestored()
        {
            IsPowerRestored = true;
            EventBus.RaiseNotification("EMERGENCY POWER RESTORED — Bulkhead Unlocked");
        }

        private void HandleMissionCompleted()
        {
            SetState(GameState.MissionComplete);
        }

        public void HandleOutOfOxygen()
        {
            if (CurrentState == GameState.MissionComplete || CurrentState == GameState.OutOfOxygen) return;
            SetState(GameState.OutOfOxygen);
        }
    }
}
