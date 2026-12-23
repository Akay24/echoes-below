using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EchoesBelow.Core;
using EchoesBelow.Gameplay;

namespace EchoesBelow.UI
{
    public class MissionCompleteUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI summaryText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        private void OnEnable()
        {
            if (summaryText != null)
            {
                int items = InventorySystem.Instance != null ? InventorySystem.Instance.Items.Count : 0;
                int logs = InventorySystem.Instance != null ? InventorySystem.Instance.AudioLogs.Count : 0;
                int value = InventorySystem.Instance != null ? InventorySystem.Instance.TotalSalvageValue : 0;
                float mins = GameManager.Instance != null ? GameManager.Instance.ElapsedMissionTime / 60f : 0f;
                summaryText.text =
                    $"<b>STATION BOREALIS-7 — RECOVERY COMPLETE</b>\n\n" +
                    $"Mission Time: {mins:0.0} min\n" +
                    $"Salvage Recovered: {items} item(s)  (${value})\n" +
                    $"Audio Logs Found: {logs}\n\n" +
                    $"<i>The ocean remembers everything.</i>";
            }
        }

        private void Start()
        {
            if (restartButton != null) restartButton.onClick.AddListener(() => GameManager.Instance?.RestartMission());
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());
        }
    }
}
