using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Data;

namespace EchoesBelow.Gameplay
{
    public class SalvagePickup : MonoBehaviour, IInteractable, IScannable
    {
        [SerializeField] private ItemData itemData;
        [SerializeField] private string completeObjectiveId;
        [SerializeField] private bool isObjectiveTarget;
        [SerializeField] private bool bobInWater = true;

        private Vector3 startPos;
        private bool isCollected;
        private bool isScanned;

        public string InteractionPrompt => itemData != null ? $"Collect {itemData.displayName}" : "Collect Item";
        public bool CanInteract => !isCollected;
        public string ScanId => itemData != null ? itemData.itemId : gameObject.name;
        public string ScanTitle => itemData != null ? itemData.displayName : gameObject.name;
        public string ScanDescription => itemData != null ? itemData.description : "Unidentified salvage.";
        public bool IsScanned => isScanned;
        public bool IsObjectiveTarget => isObjectiveTarget;

        private void Awake()
        {
            startPos = transform.position;
        }

        private void Start()
        {
            if (itemData != null && InventorySystem.Instance != null && InventorySystem.Instance.HasItem(itemData.itemId))
            {
                isCollected = true;
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!bobInWater || isCollected) return;
            transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 1.8f) * 0.08f;
            transform.Rotate(Vector3.up, 22f * Time.deltaTime, Space.World);
        }

        public void Configure(ItemData data, string objectiveId = "", bool objectiveTarget = false)
        {
            itemData = data;
            completeObjectiveId = objectiveId;
            isObjectiveTarget = objectiveTarget;
        }

        public void Interact(GameObject interactor)
        {
            if (isCollected) return;
            isCollected = true;

            if (itemData != null) InventorySystem.Instance?.AddItem(itemData);
            if (!string.IsNullOrEmpty(completeObjectiveId)) MissionSystem.Instance?.CompleteObjective(completeObjectiveId);

            gameObject.SetActive(false);
        }

        public void OnScanned()
        {
            isScanned = true;
        }
    }
}
