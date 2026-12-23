using System.Text;
using UnityEngine;
using TMPro;
using EchoesBelow.Gameplay;

namespace EchoesBelow.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI itemsText;
        [SerializeField] private TextMeshProUGUI logsText;

        private void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            var inv = InventorySystem.Instance;
            if (inv == null) return;

            if (itemsText != null)
            {
                var sb = new StringBuilder();
                sb.AppendLine($"<b>SALVAGE & DATA</b>  (${inv.TotalSalvageValue})");
                if (inv.Items.Count == 0) sb.AppendLine("No items recovered yet.");
                foreach (var it in inv.Items)
                {
                    sb.AppendLine($"• <b>{it.displayName}</b> — {it.description}");
                }
                itemsText.text = sb.ToString();
            }

            if (logsText != null)
            {
                var sb = new StringBuilder();
                sb.AppendLine("<b>DISCOVERED LOGS</b>");
                if (inv.AudioLogs.Count == 0) sb.AppendLine("No crew recordings discovered yet.");
                foreach (var log in inv.AudioLogs)
                {
                    sb.AppendLine($"• <b>{log.title}</b> ({log.speaker}): \"{log.transcript}\"");
                }
                logsText.text = sb.ToString();
            }
        }
    }
}
