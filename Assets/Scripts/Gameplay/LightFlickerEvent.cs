using UnityEngine;

namespace EchoesBelow.Gameplay
{
    public class LightFlickerEvent : MonoBehaviour
    {
        [SerializeField] private Light targetLight;
        [SerializeField] private float baseIntensity = 8f;
        [SerializeField] private float flickerSpeed = 7.5f;
        [SerializeField, Range(0f, 1f)] private float flickerDepth = 0.65f;

        private float seed;

        private void Awake()
        {
            if (targetLight == null) targetLight = GetComponent<Light>();
            seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            if (targetLight == null || !targetLight.enabled) return;
            float n = Mathf.PerlinNoise(Time.time * flickerSpeed, seed);
            float factor = n < 0.25f ? (1f - flickerDepth) : Mathf.Lerp(1f - flickerDepth * 0.25f, 1f, n);
            targetLight.intensity = baseIntensity * factor;
        }
    }
}
