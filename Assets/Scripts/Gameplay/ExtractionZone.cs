using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Gameplay
{
    public class ExtractionZone : MonoBehaviour, IInteractable
    {
        [SerializeField] private string requiredObjectiveId = "obj_recover_blackbox";

        public string InteractionPrompt
        {
            get
            {
                bool ready = MissionSystem.Instance != null && MissionSystem.Instance.IsObjectiveCompleted(requiredObjectiveId);
                return ready ? "Ascend & Complete Mission" : "Recover Black-Box Data First";
            }
        }

        public bool CanInteract => true;

        public void Interact(GameObject interactor)
        {
            bool ready = MissionSystem.Instance != null && MissionSystem.Instance.IsObjectiveCompleted(requiredObjectiveId);
            if (!ready)
            {
                EventBus.RaiseNotification("Extraction denied: recover the black-box core first.");
                return;
            }

            MissionSystem.Instance?.CompleteObjective("obj_extract");
            EventBus.RaiseMissionCompleted();
        }
    }
}
