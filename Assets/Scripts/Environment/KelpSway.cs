using UnityEngine;

namespace EchoesBelow.Environment
{
    public class KelpSway : MonoBehaviour
    {
        [SerializeField] private float swayAngle = 8f;
        [SerializeField] private float swaySpeed = 1.15f;
        private Quaternion baseRot;
        private float seed;

        private void Awake()
        {
            baseRot = transform.localRotation;
            seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            float z = Mathf.Sin(Time.time * swaySpeed + seed) * swayAngle;
            float x = Mathf.Cos(Time.time * swaySpeed * 0.7f + seed) * swayAngle * 0.5f;
            transform.localRotation = baseRot * Quaternion.Euler(x, 0f, z);
        }
    }
}
