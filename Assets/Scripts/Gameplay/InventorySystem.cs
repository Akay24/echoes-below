using System.Collections.Generic;
using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Data;

namespace EchoesBelow.Gameplay
{
    public class InventorySystem : MonoBehaviour
    {
        public static InventorySystem Instance { get; private set; }

        private readonly List<ItemData> items = new List<ItemData>();
        private readonly List<AudioLogData> audioLogs = new List<AudioLogData>();
        private readonly HashSet<string> collectedIds = new HashSet<string>();
        private readonly HashSet<string> scannedIds = new HashSet<string>();

        public IReadOnlyList<ItemData> Items => items;
        public IReadOnlyList<AudioLogData> AudioLogs => audioLogs;
        public int TotalSalvageValue { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            EventBus.OnObjectScanned += HandleScanned;
        }

        private void OnDisable()
        {
            EventBus.OnObjectScanned -= HandleScanned;
        }

        public bool HasItem(string itemId) => !string.IsNullOrEmpty(itemId) && collectedIds.Contains(itemId);
        public bool HasAudioLog(string logId) => !string.IsNullOrEmpty(logId) && collectedIds.Contains("log_" + logId);
        public bool IsScanned(string scanId) => !string.IsNullOrEmpty(scanId) && scannedIds.Contains(scanId);

        public void AddItem(ItemData item)
        {
            if (item == null || collectedIds.Contains(item.itemId)) return;
            collectedIds.Add(item.itemId);
            items.Add(item);
            TotalSalvageValue += item.salvageValue;
            EventBus.RaiseItemCollected(item);
            EventBus.RaiseNotification($"COLLECTED: {item.displayName}");
        }

        public void AddAudioLog(AudioLogData log)
        {
            if (log == null) return;
            string key = "log_" + log.logId;
            if (!collectedIds.Contains(key))
            {
                collectedIds.Add(key);
                audioLogs.Add(log);
            }
            EventBus.RaiseAudioLogPlayed(log);
        }

        public List<string> GetCollectedItemIds() => new List<string>(collectedIds);
        public List<string> GetScannedIds() => new List<string>(scannedIds);

        public void RestoreIds(IEnumerable<string> savedCollected, IEnumerable<string> savedScanned)
        {
            collectedIds.Clear();
            scannedIds.Clear();
            if (savedCollected != null)
            {
                foreach (var id in savedCollected) collectedIds.Add(id);
            }
            if (savedScanned != null)
            {
                foreach (var id in savedScanned) scannedIds.Add(id);
            }
        }

        private void HandleScanned(IScannable scannable)
        {
            if (scannable != null && !string.IsNullOrEmpty(scannable.ScanId))
            {
                scannedIds.Add(scannable.ScanId);
            }
        }
    }
}
