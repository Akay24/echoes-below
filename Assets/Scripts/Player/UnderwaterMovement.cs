using UnityEngine;

namespace EchoesBelow.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class UnderwaterMovement : MonoBehaviour
    {
        [Header("Swim Speeds")]
        [SerializeField] private float baseSwimSpeed = 5.2f;
        [SerializeField] private float sprintSwimSpeed = 8.4f;
        [SerializeField] private float verticalSwimSpeed = 4.2f;
        [SerializeField] private float acceleration = 7.5f;
        [SerializeField] private float waterDrag = 4.2f;

        [Header("Bounds")]
        [SerializeField] private float minDepthY = -28f;
        [SerializeField] private float maxSurfaceY = 8f;

        private CharacterController controller;
        private Vector3 currentVelocity;

        public Vector3 CurrentVelocity => currentVelocity;
        public float SpeedNormalized => Mathf.Clamp01(currentVelocity.magnitude / sprintSwimSpeed);
        public bool IsSprinting { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void Move(Vector2 moveInput, float verticalInput, bool sprint, Transform cameraTransform, float deltaTime)
        {
            IsSprinting = sprint && (moveInput.sqrMagnitude > 0.01f || Mathf.Abs(verticalInput) > 0.01f);
            float targetSpeed = IsSprinting ? sprintSwimSpeed : baseSwimSpeed;

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;

            Vector3 desiredDirection = (forward * moveInput.y + right * moveInput.x);
            if (desiredDirection.sqrMagnitude > 1f) desiredDirection.Normalize();

            Vector3 targetVelocity = desiredDirection * targetSpeed;
            targetVelocity.y += verticalInput * verticalSwimSpeed;

            float rate = targetVelocity.sqrMagnitude > 0.01f ? acceleration : waterDrag;
            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, 1f - Mathf.Exp(-rate * deltaTime));

            Vector3 motion = currentVelocity * deltaTime;
            float projectedY = transform.position.y + motion.y;
            if (projectedY > maxSurfaceY && motion.y > 0f) motion.y = 0f;
            if (projectedY < minDepthY && motion.y < 0f) motion.y = 0f;

            controller.Move(motion);
        }

        public void Halt()
        {
            currentVelocity = Vector3.zero;
            IsSprinting = false;
        }
    }
}
