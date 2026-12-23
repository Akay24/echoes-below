using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Gameplay
{
    public class PowerSwitch : MonoBehaviour, IInteractable, IScannable
    {
        [SerializeField] private string completeObjectiveId = "obj_restore_power";
        [SerializeField] private Renderer indicatorRenderer;
        private bool activated;
        private bool scanned;

        public string InteractionPrompt => activated ? "Power Online" : "Restore Emergency Power";
        public bool CanInteract => !activated;
        public string ScanId => "relay_power_switch";
        public string ScanTitle => "Emergency Relay Breaker";
        public string ScanDescription => "Main junction powering Station Borealis-7 bulkheads and emergency lighting.";
        public bool IsScanned => scanned;
        public bool IsObjectiveTarget => !activated;

        public void SetIndicator(Renderer r) => indicatorRenderer = r;

        public void Interact(GameObject interactor)
        {
            if (activated) return;
            activated = true;

            if (indicatorRenderer != null)
            {
                indicatorRenderer.material.color = new Color(0.15f, 0.95f, 0.65f);
            }

            GameManager.Instance?.SetPowerRestored(true);
            MissionSystem.Instance?.CompleteObjective(completeObjectiveId);
        }

        public void OnScanned()
        {
            scanned = true;
        }
    }
}
