using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Player
{
    public class OxygenSystem : MonoBehaviour
    {
        [Header("Oxygen Settings")]
        [SerializeField] private float maxOxygen = 100f;
        [SerializeField] private float baseDrainPerSecond = 0.85f;
        [SerializeField] private float sprintDrainMultiplier = 1.65f;
        [SerializeField] private float refillRatePerSecond = 28f;
        [SerializeField, Range(5f, 40f)] private float lowOxygenThreshold = 25f;

        [Header("Suit Integrity")]
        [SerializeField] private float maxSuitIntegrity = 100f;
        [SerializeField] private float zeroOxygenSuitDrainPerSecond = 6f;

        private float currentOxygen;
        private float currentSuitIntegrity;
        private bool lowWarningActive;
        private bool isRefilling;

        public float CurrentOxygen => currentOxygen;
        public float MaxOxygen => maxOxygen;
        public float OxygenNormalized => Mathf.Clamp01(currentOxygen / maxOxygen);
        public float SuitIntegrity => currentSuitIntegrity;
        public float MaxSuitIntegrity => maxSuitIntegrity;
        public bool IsLowOxygen => lowWarningActive;
        public bool IsRefilling => isRefilling;

        private void Awake()
        {
            currentOxygen = maxOxygen;
            currentSuitIntegrity = maxSuitIntegrity;
        }

        private void Start()
        {
            EventBus.RaiseOxygenChanged(currentOxygen, maxOxygen);
            EventBus.RaiseSuitIntegrityChanged(currentSuitIntegrity, maxSuitIntegrity);
        }

        public void Tick(float deltaTime, bool isSprinting)
        {
            if (isRefilling)
            {
                currentOxygen = Mathf.Min(maxOxygen, currentOxygen + refillRatePerSecond * deltaTime);
                currentSuitIntegrity = Mathf.Min(maxSuitIntegrity, currentSuitIntegrity + 12f * deltaTime);
            }
            else
            {
                float drain = baseDrainPerSecond * (isSprinting ? sprintDrainMultiplier : 1f);
                currentOxygen = Mathf.Max(0f, currentOxygen - drain * deltaTime);

                // Fair warning instead of unfair instant death at 0% O2
                if (currentOxygen <= 0f)
                {
                    currentSuitIntegrity = Mathf.Max(0f, currentSuitIntegrity - zeroOxygenSuitDrainPerSecond * deltaTime);
                    if (currentSuitIntegrity <= 0f)
                    {
                        GameManager.Instance?.HandleOutOfOxygen();
                    }
                }
            }

            bool nowLow = currentOxygen <= lowOxygenThreshold;
            if (nowLow != lowWarningActive)
            {
                lowWarningActive = nowLow;
                EventBus.RaiseLowOxygenWarning(lowWarningActive);
                if (lowWarningActive)
                {
                    EventBus.RaiseNotification("WARNING: Oxygen Critical — Locate Refill Station");
                }
            }

            EventBus.RaiseOxygenChanged(currentOxygen, maxOxygen);
            EventBus.RaiseSuitIntegrityChanged(currentSuitIntegrity, maxSuitIntegrity);
        }

        public void SetRefilling(bool active)
        {
            if (isRefilling == active) return;
            isRefilling = active;
            if (active) EventBus.RaiseNotification("Refilling oxygen reserve...");
        }

        public void RestoreFull()
        {
            currentOxygen = maxOxygen;
            currentSuitIntegrity = maxSuitIntegrity;
            lowWarningActive = false;
            EventBus.RaiseLowOxygenWarning(false);
            EventBus.RaiseOxygenChanged(currentOxygen, maxOxygen);
            EventBus.RaiseSuitIntegrityChanged(currentSuitIntegrity, maxSuitIntegrity);
        }

        public void SetOxygenFromSave(float oxygen, float suit)
        {
            currentOxygen = Mathf.Clamp(oxygen, 5f, maxOxygen);
            currentSuitIntegrity = Mathf.Clamp(suit, 10f, maxSuitIntegrity);
            EventBus.RaiseOxygenChanged(currentOxygen, maxOxygen);
            EventBus.RaiseSuitIntegrityChanged(currentSuitIntegrity, maxSuitIntegrity);
        }
    }
}
