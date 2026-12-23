using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Data;

namespace EchoesBelow.Gameplay
{
    public class AudioLogTrigger : MonoBehaviour, IInteractable, IScannable
    {
        [SerializeField] private AudioLogData logData;
        [SerializeField] private string completeObjectiveId;
        private bool scanned;

        public string InteractionPrompt => logData != null ? $"Play Log: {logData.title}" : "Play Audio Log";
        public bool CanInteract => logData != null;
        public string ScanId => logData != null ? "log_" + logData.logId : gameObject.name;
        public string ScanTitle => logData != null ? logData.title : "Audio Log";
        public string ScanDescription => logData != null ? $"Recorded by {logData.speaker} ({logData.timestampLabel})." : "Station crew recording.";
        public bool IsScanned => scanned;
        public bool IsObjectiveTarget => !string.IsNullOrEmpty(completeObjectiveId);

        public void Configure(AudioLogData data, string objectiveId = "")
        {
            logData = data;
            completeObjectiveId = objectiveId;
        }

        public void Interact(GameObject interactor)
        {
            if (logData == null) return;
            InventorySystem.Instance?.AddAudioLog(logData);
            if (!string.IsNullOrEmpty(completeObjectiveId))
            {
                MissionSystem.Instance?.CompleteObjective(completeObjectiveId);
            }
        }

        public void OnScanned()
        {
            scanned = true;
        }
    }
}
