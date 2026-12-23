using UnityEngine;
using UnityEngine.UI;
using EchoesBelow.Core;

namespace EchoesBelow.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private UIManager uiManager;

        private void Start()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(() => GameManager.Instance?.SetState(GameState.Playing));
            if (restartButton != null) restartButton.onClick.AddListener(() => GameManager.Instance?.RestartMission());
            if (settingsButton != null) settingsButton.onClick.AddListener(() => uiManager?.OpenSettings());
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());
        }
    }
}
