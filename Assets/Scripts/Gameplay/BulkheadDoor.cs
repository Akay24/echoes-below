using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Gameplay
{
    public class BulkheadDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private Vector3 openOffset = new Vector3(0f, 3.8f, 0f);
        [SerializeField] private float openSpeed = 2.0f;
        [SerializeField] private bool requiresPower = true;
        [SerializeField] private string requiredItemId;

        private Vector3 closedPos;
        private Vector3 targetPos;
        private bool isOpen;

        public string InteractionPrompt
        {
            get
            {
                if (isOpen) return "Close Bulkhead";
                if (requiresPower && (GameManager.Instance == null || !GameManager.Instance.IsPowerRestored))
                    return "Locked — Restore Emergency Power";
                if (!string.IsNullOrEmpty(requiredItemId) &&
                    (InventorySystem.Instance == null || !InventorySystem.Instance.HasItem(requiredItemId)))
                    return "Locked — Access Card Required";
                return "Open Bulkhead Door";
            }
        }

        public bool CanInteract => true;

        private void Awake()
        {
            closedPos = transform.position;
            targetPos = closedPos;
        }

        private void OnEnable()
        {
            EventBus.OnPowerRestored += HandlePowerRestored;
        }

        private void OnDisable()
        {
            EventBus.OnPowerRestored -= HandlePowerRestored;
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, openSpeed * Time.deltaTime);
        }

        public void Configure(Vector3 offset, bool powerRequired = true, string keyItemId = "")
        {
            openOffset = offset;
            requiresPower = powerRequired;
            requiredItemId = keyItemId;
        }

        public void Interact(GameObject interactor)
        {
            if (requiresPower && (GameManager.Instance == null || !GameManager.Instance.IsPowerRestored))
            {
                EventBus.RaiseNotification("Door sealed: station power offline.");
                return;
            }
            if (!string.IsNullOrEmpty(requiredItemId) &&
                (InventorySystem.Instance == null || !InventorySystem.Instance.HasItem(requiredItemId)))
            {
                EventBus.RaiseNotification("Door sealed: access card required.");
                return;
            }

            isOpen = !isOpen;
            targetPos = isOpen ? closedPos + openOffset : closedPos;
        }

        private void HandlePowerRestored()
        {
            if (requiresPower && string.IsNullOrEmpty(requiredItemId) && !isOpen)
            {
                isOpen = true;
                targetPos = closedPos + openOffset;
            }
        }
    }
}
