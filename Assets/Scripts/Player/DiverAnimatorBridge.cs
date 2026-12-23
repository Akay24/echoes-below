using UnityEngine;

namespace EchoesBelow.Player
{
    /// <summary>
    /// Bridges gameplay state and movement velocity to a Unity Humanoid Animator Controller
    /// with smooth parameter damping so transitions never snap or slide.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class DiverAnimatorBridge : MonoBehaviour
    {
        [Header("Damping")]
        [SerializeField] private float speedDampTime = 0.14f;
        [SerializeField] private float verticalDampTime = 0.16f;

        private Animator animator;
        private static readonly int HashSpeed = Animator.StringToHash("Speed");
        private static readonly int HashVertical = Animator.StringToHash("VerticalSpeed");
        private static readonly int HashGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int HashSprinting = Animator.StringToHash("IsSprinting");
        private static readonly int HashTurn = Animator.StringToHash("TurnRate");
        private static readonly int HashInteract = Animator.StringToHash("TriggerInteract");
        private static readonly int HashScan = Animator.StringToHash("TriggerScan");
        private static readonly int HashDiscovery = Animator.StringToHash("TriggerDiscovery");
        private static readonly int HashDamage = Animator.StringToHash("TriggerDamage");
        private static readonly int HashVictory = Animator.StringToHash("TriggerVictory");

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void UpdateLocomotion(float speedNormalized, float verticalSpeed, bool isGrounded, bool isSprinting, float turnRate, float deltaTime)
        {
            if (animator == null) return;
            animator.SetFloat(HashSpeed, speedNormalized, speedDampTime, deltaTime);
            animator.SetFloat(HashVertical, verticalSpeed, verticalDampTime, deltaTime);
            animator.SetBool(HashGrounded, isGrounded);
            animator.SetBool(HashSprinting, isSprinting);
            animator.SetFloat(HashTurn, turnRate, 0.12f, deltaTime);
        }

        public void TriggerInteract() => animator?.SetTrigger(HashInteract);
        public void TriggerScan() => animator?.SetTrigger(HashScan);
        public void TriggerDiscovery() => animator?.SetTrigger(HashDiscovery);
        public void TriggerDamage() => animator?.SetTrigger(HashDamage);
        public void TriggerVictory() => animator?.SetTrigger(HashVictory);
    }
}
