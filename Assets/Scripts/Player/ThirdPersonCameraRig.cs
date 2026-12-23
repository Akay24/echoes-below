using UnityEngine;

namespace EchoesBelow.Player
{
    /// <summary>
    /// Smooth third-person spring-arm camera rig with wall collision spherecast,
    /// damped rotation, sprint FOV boost, and discovery close-up focus hook.
    /// Compatible with Cinemachine when installed.
    /// </summary>
    public class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform followTarget;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0.45f, 1.45f, 0f);
        [SerializeField] private float defaultDistance = 4.6f;
        [SerializeField] private float minDistance = 1.6f;
        [SerializeField] private float collisionRadius = 0.28f;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float followSmoothSpeed = 10f;
        [SerializeField] private float baseFov = 68f;
        [SerializeField] private float sprintFov = 76f;

        private Camera cachedCamera;
        private float yaw;
        private float pitch = 14f;
        private float currentDistance;
        private Transform overrideFocus;

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            currentDistance = defaultDistance;
        }

        public void SetTarget(Transform target) => followTarget = target;
        public void SetDiscoveryFocus(Transform focus) => overrideFocus = focus;
        public void Rotate(float deltaYaw, float deltaPitch)
        {
            yaw += deltaYaw;
            pitch = Mathf.Clamp(pitch + deltaPitch, -38f, 65f);
        }

        public float Yaw => yaw;

        public void Tick(float deltaTime, bool sprinting)
        {
            if (followTarget == null) return;

            Vector3 pivot = followTarget.position + pivotOffset;
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredOffset = orbit * new Vector3(0f, 0f, -defaultDistance);
            float targetDist = defaultDistance;

            if (Physics.SphereCast(pivot, collisionRadius, desiredOffset.normalized, out RaycastHit hit, defaultDistance, collisionMask, QueryTriggerInteraction.Ignore))
            {
                targetDist = Mathf.Clamp(hit.distance - 0.15f, minDistance, defaultDistance);
            }

            currentDistance = Mathf.Lerp(currentDistance, targetDist, 1f - Mathf.Exp(-followSmoothSpeed * deltaTime));
            Vector3 desiredPos = pivot + orbit * new Vector3(0f, 0f, -currentDistance);
            transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-followSmoothSpeed * deltaTime));

            if (overrideFocus != null)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(overrideFocus.position - transform.position), dtFactor(deltaTime));
            else
                transform.LookAt(pivot);

            if (cachedCamera != null)
            {
                float targetFov = sprinting ? sprintFov : baseFov;
                cachedCamera.fieldOfView = Mathf.Lerp(cachedCamera.fieldOfView, targetFov, dtFactor(deltaTime));
            }
        }

        private static float dtFactor(float dt) => 1f - Mathf.Exp(-8f * dt);
    }
}
