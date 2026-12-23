using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Gameplay;
using EchoesBelow.Player;

namespace EchoesBelow.Save
{
    [Serializable]
    public class SavePayload
    {
        public float playerX;
        public float playerY;
        public float playerZ;
        public float oxygen;
        public float suitIntegrity;
        public bool powerRestored;
        public List<string> collectedIds = new List<string>();
        public List<string> scannedIds = new List<string>();
        public List<string> completedObjectives = new List<string>();
    }

    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }
        private static string SavePath => Path.Combine(Application.persistentDataPath, "echoes_below_save.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public static bool HasSave() => File.Exists(SavePath);

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SavePath)) File.Delete(SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] DeleteSave failed: {ex.Message}");
            }
        }

        public void SaveGame()
        {
            try
            {
                var payload = new SavePayload();
                var player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                {
                    var p = player.transform.position;
                    payload.playerX = p.x;
                    payload.playerY = p.y;
                    payload.playerZ = p.z;
                    payload.oxygen = player.Oxygen != null ? player.Oxygen.CurrentOxygen : 100f;
                    payload.suitIntegrity = player.Oxygen != null ? player.Oxygen.SuitIntegrity : 100f;
                }

                payload.powerRestored = GameManager.Instance != null && GameManager.Instance.IsPowerRestored;
                if (InventorySystem.Instance != null)
                {
                    payload.collectedIds = InventorySystem.Instance.GetCollectedItemIds();
                    payload.scannedIds = InventorySystem.Instance.GetScannedIds();
                }
                if (MissionSystem.Instance != null)
                {
                    payload.completedObjectives = MissionSystem.Instance.GetCompletedObjectiveIds();
                }

                File.WriteAllText(SavePath, JsonUtility.ToJson(payload, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] SaveGame failed: {ex.Message}");
            }
        }

        public void LoadGame()
        {
            if (!HasSave()) return;
            try
            {
                string json = File.ReadAllText(SavePath);
                var payload = JsonUtility.FromJson<SavePayload>(json);
                if (payload == null) return;

                var player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                {
                    var cc = player.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    player.transform.position = new Vector3(payload.playerX, payload.playerY, payload.playerZ);
                    if (cc != null) cc.enabled = true;
                    player.Oxygen?.SetOxygenFromSave(payload.oxygen, payload.suitIntegrity);
                }

                if (payload.powerRestored) GameManager.Instance?.SetPowerRestored(true);
                InventorySystem.Instance?.RestoreIds(payload.collectedIds, payload.scannedIds);
                MissionSystem.Instance?.RestoreCompletedObjectives(payload.completedObjectives);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] LoadGame failed: {ex.Message}");
            }
        }
    }
}
