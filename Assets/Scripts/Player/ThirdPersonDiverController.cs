using UnityEngine;
using UnityEngine.InputSystem;
using EchoesBelow.Core;

namespace EchoesBelow.Player
{
    /// <summary>
    /// Full third-person diver controller supporting walking/running on station grates,
    /// 3D underwater swimming, camera-relative rotation, and animated environment interactions.
    /// </summary>
    [RequireComponent(typeof(UnderwaterMovement))]
    [RequireComponent(typeof(OxygenSystem))]
    [RequireComponent(typeof(FlashlightSystem))]
    [RequireComponent(typeof(ScanningSystem))]
    [RequireComponent(typeof(InteractionSystem))]
    public class ThirdPersonDiverController : MonoBehaviour
    {
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private DiverAnimatorBridge animatorBridge;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float lookSensitivity = 0.16f;

        private UnderwaterMovement movement;
        private OxygenSystem oxygen;
        private FlashlightSystem flashlight;
        private ScanningSystem scanner;
        private InteractionSystem interaction;
        private CharacterController cc;

        private void Awake()
        {
            movement = GetComponent<UnderwaterMovement>();
            oxygen = GetComponent<OxygenSystem>();
            flashlight = GetComponent<FlashlightSystem>();
            scanner = GetComponent<ScanningSystem>();
            interaction = GetComponent<InteractionSystem>();
            cc = GetComponent<CharacterController>();
            if (animatorBridge == null) animatorBridge = GetComponentInChildren<DiverAnimatorBridge>();
            if (cameraRig == null) cameraRig = FindFirstObjectByType<ThirdPersonCameraRig>();
            cameraRig?.SetTarget(transform);
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            var kb = Keyboard.current;

            if (kb != null)
            {
                if (kb.escapeKey.wasPressedThisFrame) { GameManager.Instance.TogglePause(); return; }
                if (kb.tabKey.wasPressedThisFrame) { GameManager.Instance.ToggleInventory(); return; }
            }

            if (GameManager.Instance.CurrentState != GameState.Playing)
            {
                movement.Halt();
                return;
            }

            float dt = Time.deltaTime;
            if (Mouse.current != null && cameraRig != null)
            {
                Vector2 md = Mouse.current.delta.ReadValue();
                float s = lookSensitivity * GameManager.Instance.MouseSensitivity;
                cameraRig.Rotate(md.x * s, -md.y * s);
            }

            float x = kb != null ? ((kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f)) : 0f;
            float y = kb != null ? ((kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f)) : 0f;
            Vector2 moveInput = new Vector2(x, y);
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

            float vertical = kb != null ? ((kb.spaceKey.isPressed ? 1f : 0f) - ((kb.leftCtrlKey.isPressed || kb.cKey.isPressed) ? 1f : 0f)) : 0f;
            bool sprint = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);

            Transform camTr = cameraRig != null ? cameraRig.transform : transform;
            movement.Move(moveInput, vertical, sprint, camTr, dt);

            float turnRate = 0f;
            if (moveInput.sqrMagnitude > 0.01f && cameraRig != null)
            {
                Vector3 fwd = Vector3.ProjectOnPlane(camTr.forward, Vector3.up).normalized;
                Vector3 rgt = Vector3.ProjectOnPlane(camTr.right, Vector3.up).normalized;
                Vector3 dir = (fwd * moveInput.y + rgt * moveInput.x).normalized;
                Quaternion targetRot = Quaternion.LookRotation(dir);
                turnRate = Quaternion.Angle(transform.rotation, targetRot) / 90f;
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 1f - Mathf.Exp(-rotationSpeed * dt));
            }

            cameraRig?.Tick(dt, movement.IsSprinting);
            oxygen.Tick(dt, movement.IsSprinting);
            flashlight.Tick(dt);
            scanner.Tick(dt);
            interaction.Tick(camTr);

            animatorBridge?.UpdateLocomotion(movement.SpeedNormalized, vertical, cc != null && cc.isGrounded, movement.IsSprinting, turnRate, dt);

            if (kb != null)
            {
                if (kb.fKey.wasPressedThisFrame) flashlight.Toggle();
                if (kb.eKey.wasPressedThisFrame) { animatorBridge?.TriggerInteract(); interaction.TryInteract(); }
                if (kb.qKey.wasPressedThisFrame) { animatorBridge?.TriggerScan(); scanner.TriggerScan(); }
            }
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                animatorBridge?.TriggerScan();
                scanner.TriggerScan();
            }
        }
    }
}
