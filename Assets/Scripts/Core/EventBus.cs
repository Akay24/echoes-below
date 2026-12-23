using System;
using EchoesBelow.Data;

namespace EchoesBelow.Core
{
    /// <summary>
    /// Lightweight static event bus decoupling gameplay systems from UI and audio.
    /// Subscribers must unsubscribe in OnDisable/OnDestroy.
    /// </summary>
    public static class EventBus
    {
        public static event Action<GameState> OnGameStateChanged;
        public static event Action<float, float> OnOxygenChanged; // current, max
        public static event Action<float, float> OnBatteryChanged; // current, max
        public static event Action<float, float> OnSuitIntegrityChanged; // current, max
        public static event Action<bool> OnFlashlightToggled;
        public static event Action<bool> OnLowOxygenWarning;
        public static event Action<string> OnInteractionPromptChanged;
        public static event Action<IScannable> OnObjectScanned;
        public static event Action<bool, float> OnScanPulse; // active, normalized progress
        public static event Action<ItemData> OnItemCollected;
        public static event Action<AudioLogData> OnAudioLogPlayed;
        public static event Action<string, string> OnObjectiveUpdated; // id, description
        public static event Action<string> OnObjectiveCompleted; // id
        public static event Action<string> OnNotification;
        public static event Action OnPowerRestored;
        public static event Action OnMissionCompleted;
        public static event Action<GraphicsTier> OnGraphicsTierChanged;

        public static void RaiseGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void RaiseOxygenChanged(float current, float max) => OnOxygenChanged?.Invoke(current, max);
        public static void RaiseBatteryChanged(float current, float max) => OnBatteryChanged?.Invoke(current, max);
        public static void RaiseSuitIntegrityChanged(float current, float max) => OnSuitIntegrityChanged?.Invoke(current, max);
        public static void RaiseFlashlightToggled(bool isOn) => OnFlashlightToggled?.Invoke(isOn);
        public static void RaiseLowOxygenWarning(bool active) => OnLowOxygenWarning?.Invoke(active);
        public static void RaiseInteractionPromptChanged(string prompt) => OnInteractionPromptChanged?.Invoke(prompt);
        public static void RaiseObjectScanned(IScannable scannable) => OnObjectScanned?.Invoke(scannable);
        public static void RaiseScanPulse(bool active, float progress) => OnScanPulse?.Invoke(active, progress);
        public static void RaiseItemCollected(ItemData item) => OnItemCollected?.Invoke(item);
        public static void RaiseAudioLogPlayed(AudioLogData log) => OnAudioLogPlayed?.Invoke(log);
        public static void RaiseObjectiveUpdated(string id, string description) => OnObjectiveUpdated?.Invoke(id, description);
        public static void RaiseObjectiveCompleted(string id) => OnObjectiveCompleted?.Invoke(id);
        public static void RaiseNotification(string message) => OnNotification?.Invoke(message);
        public static void RaisePowerRestored() => OnPowerRestored?.Invoke();
        public static void RaiseMissionCompleted() => OnMissionCompleted?.Invoke();
        public static void RaiseGraphicsTierChanged(GraphicsTier tier) => OnGraphicsTierChanged?.Invoke(tier);

        public static void ClearAll()
        {
            OnGameStateChanged = null;
            OnOxygenChanged = null;
            OnBatteryChanged = null;
            OnSuitIntegrityChanged = null;
            OnFlashlightToggled = null;
            OnLowOxygenWarning = null;
            OnInteractionPromptChanged = null;
            OnObjectScanned = null;
            OnScanPulse = null;
            OnItemCollected = null;
            OnAudioLogPlayed = null;
            OnObjectiveUpdated = null;
            OnObjectiveCompleted = null;
            OnNotification = null;
            OnPowerRestored = null;
            OnMissionCompleted = null;
            OnGraphicsTierChanged = null;
        }
    }
}
