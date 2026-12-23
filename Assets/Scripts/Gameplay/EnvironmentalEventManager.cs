using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Gameplay
{
    /// <summary>
    /// Orchestrates scripted station events such as emergency lights activating,
    /// bulkhead doors unsealing, and final discovery atmosphere shifts.
    /// </summary>
    public class EnvironmentalEventManager : MonoBehaviour
    {
        [SerializeField] private Light[] emergencyLights;
        [SerializeField] private Color emergencyColor = new Color(1f, 0.56f, 0.22f);
        [SerializeField] private Color discoveryFogColor = new Color(0.02f, 0.09f, 0.14f);

        private void OnEnable()
        {
            EventBus.OnPowerRestored += HandlePowerRestored;
            EventBus.OnItemCollected += HandleItemCollected;
        }

        private void OnDisable()
        {
            EventBus.OnPowerRestored -= HandlePowerRestored;
            EventBus.OnItemCollected -= HandleItemCollected;
        }

        public void SetEmergencyLights(Light[] lights)
        {
            emergencyLights = lights;
        }

        private void HandlePowerRestored()
        {
            if (emergencyLights != null)
            {
                foreach (var l in emergencyLights)
                {
                    if (l == null) continue;
                    l.enabled = true;
                    l.color = emergencyColor;
                    l.intensity = 10f;
                }
            }
        }

        private void HandleItemCollected(Data.ItemData item)
        {
            if (item == null) return;
            if (item.itemId == "item_blackbox")
            {
                RenderSettings.fogColor = discoveryFogColor;
                EventBus.RaiseNotification("BLACK-BOX SECURED — Return to the Extraction Beacon!");
            }
        }
    }
}
