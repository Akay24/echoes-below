using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EchoesBelow.Core;

namespace EchoesBelow.UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private TMP_Dropdown graphicsDropdown;
        [SerializeField] private Button closeButton;
        [SerializeField] private UIManager uiManager;

        private void OnEnable()
        {
            if (GameManager.Instance == null) return;
            if (volumeSlider != null) volumeSlider.value = GameManager.Instance.MasterVolume;
            if (sensitivitySlider != null) sensitivitySlider.value = GameManager.Instance.MouseSensitivity;
            if (graphicsDropdown != null) graphicsDropdown.value = (int)GameManager.Instance.CurrentGraphicsTier;
        }

        private void Start()
        {
            if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(v => GameManager.Instance?.SetMasterVolume(v));
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(v => GameManager.Instance?.SetMouseSensitivity(v));
            if (graphicsDropdown != null) graphicsDropdown.onValueChanged.AddListener(i => GameManager.Instance?.ApplyGraphicsTier((GraphicsTier)i));
            if (closeButton != null) closeButton.onClick.AddListener(() => uiManager?.CloseSettings());
        }
    }
}
