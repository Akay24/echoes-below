using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EchoesBelow.Core;
using EchoesBelow.Data;

namespace EchoesBelow.UI
{
    public class HUDUI : MonoBehaviour
    {
        [SerializeField] private Slider oxygenBar;
        [SerializeField] private Slider suitBar;
        [SerializeField] private Slider batteryBar;
        [SerializeField] private TextMeshProUGUI objectiveLabel;
        [SerializeField] private TextMeshProUGUI promptLabel;
        [SerializeField] private TextMeshProUGUI notificationLabel;
        [SerializeField] private TextMeshProUGUI audioLogLabel;
        [SerializeField] private Image lowOxygenVignette;

        private float notificationTimer;
        private float audioLogTimer;
        private bool lowOxygen;

        private void OnEnable()
        {
            EventBus.OnOxygenChanged += OnOxygen;
            EventBus.OnSuitIntegrityChanged += OnSuit;
            EventBus.OnBatteryChanged += OnBattery;
            EventBus.OnObjectiveUpdated += OnObjective;
            EventBus.OnInteractionPromptChanged += OnPrompt;
            EventBus.OnNotification += OnNotification;
            EventBus.OnAudioLogPlayed += OnAudioLog;
            EventBus.OnLowOxygenWarning += OnLowOxygen;
        }

        private void OnDisable()
        {
            EventBus.OnOxygenChanged -= OnOxygen;
            EventBus.OnSuitIntegrityChanged -= OnSuit;
            EventBus.OnBatteryChanged -= OnBattery;
            EventBus.OnObjectiveUpdated -= OnObjective;
            EventBus.OnInteractionPromptChanged -= OnPrompt;
            EventBus.OnNotification -= OnNotification;
            EventBus.OnAudioLogPlayed -= OnAudioLog;
            EventBus.OnLowOxygenWarning -= OnLowOxygen;
        }

        private void Update()
        {
            if (notificationTimer > 0f)
            {
                notificationTimer -= Time.unscaledDeltaTime;
                if (notificationTimer <= 0f && notificationLabel != null) notificationLabel.text = string.Empty;
            }
            if (audioLogTimer > 0f)
            {
                audioLogTimer -= Time.unscaledDeltaTime;
                if (audioLogTimer <= 0f && audioLogLabel != null) audioLogLabel.text = string.Empty;
            }
            if (lowOxygenVignette != null)
            {
                float alpha = lowOxygen ? 0.16f + 0.12f * Mathf.Sin(Time.time * 4.5f) : 0f;
                lowOxygenVignette.color = new Color(0.85f, 0.12f, 0.12f, alpha);
            }
        }

        private void OnOxygen(float cur, float max) { if (oxygenBar != null) oxygenBar.value = max > 0 ? cur / max : 0f; }
        private void OnSuit(float cur, float max) { if (suitBar != null) suitBar.value = max > 0 ? cur / max : 0f; }
        private void OnBattery(float cur, float max) { if (batteryBar != null) batteryBar.value = max > 0 ? cur / max : 0f; }
        private void OnObjective(string code, string title) { if (objectiveLabel != null) objectiveLabel.text = $"{code} — {title}"; }
        private void OnPrompt(string text) { if (promptLabel != null) promptLabel.text = text; }
        private void OnNotification(string msg) { if (notificationLabel != null) notificationLabel.text = msg; notificationTimer = 4f; }
        private void OnLowOxygen(bool active) => lowOxygen = active;
        private void OnAudioLog(AudioLogData log)
        {
            if (audioLogLabel == null || log == null) return;
            audioLogLabel.text = $"<b>{log.title}</b> · {log.speaker}\n\"{log.transcript}\"";
            audioLogTimer = Mathf.Max(6f, log.durationSeconds);
        }
    }
}
