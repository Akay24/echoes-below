using UnityEngine;

namespace EchoesBelow.Environment
{
    public class BioluminescentPulse : MonoBehaviour
    {
        [SerializeField] private Light glowLight;
        [SerializeField] private float minIntensity = 1.2f;
        [SerializeField] private float maxIntensity = 3.4f;
        [SerializeField] private float speed = 1.4f;
        private float seed;

        private void Awake()
        {
            if (glowLight == null) glowLight = GetComponent<Light>();
            seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            if (glowLight == null) return;
            float t = 0.5f + 0.5f * Mathf.Sin(Time.time * speed + seed);
            glowLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        }
    }
}
