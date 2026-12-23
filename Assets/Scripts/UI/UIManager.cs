using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject missionCompletePanel;
        [SerializeField] private GameObject outOfOxygenPanel;
        [SerializeField] private GameObject settingsPanel;

        private void OnEnable()
        {
            EventBus.OnGameStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            EventBus.OnGameStateChanged -= HandleStateChanged;
        }

        private void Start()
        {
            HandleStateChanged(GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.MainMenu);
        }

        public void SetPanels(GameObject menu, GameObject hud, GameObject pause, GameObject inv, GameObject complete, GameObject fail, GameObject settings)
        {
            mainMenuPanel = menu;
            hudPanel = hud;
            pausePanel = pause;
            inventoryPanel = inv;
            missionCompletePanel = complete;
            outOfOxygenPanel = fail;
            settingsPanel = settings;
        }

        public void OpenSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }

        private void HandleStateChanged(GameState state)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameState.MainMenu);
            if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing || state == GameState.Cinematic);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (inventoryPanel != null) inventoryPanel.SetActive(state == GameState.Inventory);
            if (missionCompletePanel != null) missionCompletePanel.SetActive(state == GameState.MissionComplete);
            if (outOfOxygenPanel != null) outOfOxygenPanel.SetActive(state == GameState.OutOfOxygen);
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }
    }
}
