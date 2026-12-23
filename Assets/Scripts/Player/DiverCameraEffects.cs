using UnityEngine;

namespace EchoesBelow.Player
{
    public class DiverCameraEffects : MonoBehaviour
    {
        [SerializeField] private float idleBobAmplitude = 0.03f;
        [SerializeField] private float idleBobFrequency = 1.15f;
        [SerializeField] private float swimBobAmplitude = 0.06f;
        [SerializeField] private float swimBobFrequency = 3.4f;
        [SerializeField] private float rollTiltAmount = 1.6f;

        private Vector3 baseLocalPos;
        private float bobTimer;
        private float currentRoll;

        private void Awake()
        {
            baseLocalPos = transform.localPosition;
        }

        public void Tick(float deltaTime, float speedNormalized, float strafeInput)
        {
            float freq = Mathf.Lerp(idleBobFrequency, swimBobFrequency, speedNormalized);
            float amp = Mathf.Lerp(idleBobAmplitude, swimBobAmplitude, speedNormalized);
            bobTimer += deltaTime * freq;

            float bobY = Mathf.Sin(bobTimer) * amp;
            float bobX = Mathf.Cos(bobTimer * 0.5f) * amp * 0.45f;
            transform.localPosition = baseLocalPos + new Vector3(bobX, bobY, 0f);

            float targetRoll = -strafeInput * rollTiltAmount;
            currentRoll = Mathf.Lerp(currentRoll, targetRoll, 1f - Mathf.Exp(-6f * deltaTime));
            Vector3 euler = transform.localEulerAngles;
            transform.localEulerAngles = new Vector3(euler.x, euler.y, currentRoll);
        }
    }
}
