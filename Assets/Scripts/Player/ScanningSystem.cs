using System.Collections.Generic;
using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Player
{
    public class ScanningSystem : MonoBehaviour
    {
        [Header("Scanner Parameters")]
        [SerializeField] private float scanRange = 22f;
        [SerializeField] private float scanCooldown = 3.5f;
        [SerializeField] private float scanPulseDuration = 1.6f;
        [SerializeField] private Color highlightColor = new Color(0.18f, 0.92f, 1f, 1f);

        private float cooldownTimer;
        private float pulseTimer;
        private bool isScanning;
        private readonly List<GameObject> activeHighlights = new List<GameObject>();

        public bool IsScanning => isScanning;
        public float CooldownNormalized => scanCooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownTimer / scanCooldown);

        public void TriggerScan()
        {
            if (isScanning || cooldownTimer > 0f) return;

            isScanning = true;
            pulseTimer = 0f;
            cooldownTimer = scanCooldown;
            EventBus.RaiseScanPulse(true, 0f);

            ClearHighlights();

            Collider[] hits = Physics.OverlapSphere(transform.position, scanRange);
            int foundCount = 0;

            foreach (var col in hits)
            {
                var scannable = col.GetComponentInParent<IScannable>();
                if (scannable == null) continue;

                foundCount++;
                scannable.OnScanned();
                EventBus.RaiseObjectScanned(scannable);
                SpawnHighlightBeacon(col.bounds.center, scannable.IsObjectiveTarget);
            }

            if (foundCount > 0)
            {
                EventBus.RaiseNotification($"SONAR SCAN: {foundCount} signature{(foundCount == 1 ? "" : "s")} detected");
            }
            else
            {
                EventBus.RaiseNotification("SONAR SCAN: No nearby signatures");
            }
        }

        public void Tick(float deltaTime)
        {
            if (cooldownTimer > 0f) cooldownTimer = Mathf.Max(0f, cooldownTimer - deltaTime);

            if (!isScanning) return;

            pulseTimer += deltaTime;
            float t = Mathf.Clamp01(pulseTimer / scanPulseDuration);
            EventBus.RaiseScanPulse(true, t);

            if (pulseTimer >= scanPulseDuration)
            {
                isScanning = false;
                EventBus.RaiseScanPulse(false, 1f);
            }
        }

        private void SpawnHighlightBeacon(Vector3 center, bool isObjective)
        {
            var beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beacon.name = "ScanHighlight";
            beacon.transform.position = center;
            beacon.transform.localScale = Vector3.one * (isObjective ? 0.55f : 0.36f);
            var col = beacon.GetComponent<Collider>();
            if (col != null) Destroy(col);

            var r = beacon.GetComponent<Renderer>();
            if (r != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"));
                Color c = isObjective ? new Color(1f, 0.78f, 0.22f, 0.9f) : highlightColor;
                mat.color = c;
                r.material = mat;
            }

            activeHighlights.Add(beacon);
            Destroy(beacon, 4.5f);
        }

        private void ClearHighlights()
        {
            foreach (var h in activeHighlights)
            {
                if (h != null) Destroy(h);
            }
            activeHighlights.Clear();
        }
    }
}
