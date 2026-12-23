using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Gameplay
{
    /// <summary>
    /// Trigger volume that completes an objective when the player enters a zone.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ObjectiveManager : MonoBehaviour
    {
        [SerializeField] private string objectiveIdToComplete = "obj_reach_station";
        [SerializeField] private string notificationText;
        [SerializeField] private bool triggerOnce = true;

        private bool hasTriggered;

        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        public void Configure(string objectiveId, string message = "")
        {
            objectiveIdToComplete = objectiveId;
            notificationText = message;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggerOnce && hasTriggered) return;
            if (!other.CompareTag("Player")) return;

            hasTriggered = true;
            MissionSystem.Instance?.CompleteObjective(objectiveIdToComplete);
            if (!string.IsNullOrEmpty(notificationText))
            {
                EventBus.RaiseNotification(notificationText);
            }
        }
    }
}
