using UnityEngine;
using UnityEngine.UI;
using EchoesBelow.Core;
using EchoesBelow.Save;

namespace EchoesBelow.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private UIManager uiManager;

        private void OnEnable()
        {
            if (continueButton != null) continueButton.interactable = SaveSystem.HasSave();
        }

        private void Start()
        {
            if (newGameButton != null) newGameButton.onClick.AddListener(() => GameManager.Instance?.StartNewGame());
            if (continueButton != null) continueButton.onClick.AddListener(() => GameManager.Instance?.ContinueGame());
            if (settingsButton != null) settingsButton.onClick.AddListener(() => uiManager?.OpenSettings());
            if (quitButton != null) quitButton.onClick.AddListener(() => GameManager.Instance?.QuitGame());
        }
    }
}
