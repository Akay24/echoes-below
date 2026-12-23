using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Player
{
    public class FlashlightSystem : MonoBehaviour
    {
        [SerializeField] private Light spotLight;
        [SerializeField] private float maxBattery = 100f;
        [SerializeField] private float drainPerSecond = 0.7f;
        [SerializeField] private float rechargePerSecondWhenOff = 1.4f;
        [SerializeField] private float baseIntensity = 18f;
        [SerializeField] private float spotRange = 36f;
        [SerializeField] private float spotAngle = 56f;

        private float currentBattery;
        private bool isOn = true;

        public bool IsOn => isOn;
        public float CurrentBattery => currentBattery;
        public float MaxBattery => maxBattery;

        private void Awake()
        {
            currentBattery = maxBattery;
            if (spotLight == null)
            {
                spotLight = GetComponentInChildren<Light>();
            }
            ConfigureLight();
        }

        private void Start()
        {
            EventBus.RaiseFlashlightToggled(isOn);
            EventBus.RaiseBatteryChanged(currentBattery, maxBattery);
        }

        private void ConfigureLight()
        {
            if (spotLight == null) return;
            spotLight.type = LightType.Spot;
            spotLight.color = new Color(0.84f, 0.96f, 1.0f);
            spotLight.intensity = baseIntensity;
            spotLight.range = spotRange;
            spotLight.spotAngle = spotAngle;
            spotLight.innerSpotAngle = spotAngle * 0.55f;
            spotLight.shadows = LightShadows.Soft;
            spotLight.enabled = isOn;
        }

        public void Toggle()
        {
            if (!isOn && currentBattery <= 1f)
            {
                EventBus.RaiseNotification("Flashlight battery depleted — recharging...");
                return;
            }

            isOn = !isOn;
            if (spotLight != null) spotLight.enabled = isOn;
            EventBus.RaiseFlashlightToggled(isOn);
        }

        public void Tick(float deltaTime)
        {
            if (isOn)
            {
                currentBattery = Mathf.Max(0f, currentBattery - drainPerSecond * deltaTime);
                if (spotLight != null)
                {
                    float lowFactor = currentBattery < 18f
                        ? Mathf.Lerp(0.35f, 1f, Mathf.PerlinNoise(Time.time * 12f, 0f))
                        : 1f;
                    spotLight.intensity = baseIntensity * lowFactor;
                }

                if (currentBattery <= 0f)
                {
                    isOn = false;
                    if (spotLight != null) spotLight.enabled = false;
                    EventBus.RaiseFlashlightToggled(false);
                }
            }
            else
            {
                currentBattery = Mathf.Min(maxBattery, currentBattery + rechargePerSecondWhenOff * deltaTime);
            }

            EventBus.RaiseBatteryChanged(currentBattery, maxBattery);
        }
    }
}
