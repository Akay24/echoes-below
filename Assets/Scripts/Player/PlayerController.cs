using UnityEngine;
using UnityEngine.InputSystem;
using EchoesBelow.Core;

namespace EchoesBelow.Player
{
    [RequireComponent(typeof(UnderwaterMovement))]
    [RequireComponent(typeof(OxygenSystem))]
    [RequireComponent(typeof(FlashlightSystem))]
    [RequireComponent(typeof(ScanningSystem))]
    [RequireComponent(typeof(InteractionSystem))]
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private DiverCameraEffects cameraEffects;

        [Header("Look Settings")]
        [SerializeField] private float baseLookSensitivity = 0.14f;
        [SerializeField] private float maxPitchAngle = 82f;

        private UnderwaterMovement movement;
        private OxygenSystem oxygen;
        private FlashlightSystem flashlight;
        private ScanningSystem scanner;
        private InteractionSystem interaction;

        private float pitch;
        private float yaw;

        public Camera PlayerCamera => playerCamera;
        public OxygenSystem Oxygen => oxygen;
        public FlashlightSystem Flashlight => flashlight;
        public ScanningSystem Scanner => scanner;

        private void Awake()
        {
            movement = GetComponent<UnderwaterMovement>();
            oxygen = GetComponent<OxygenSystem>();
            flashlight = GetComponent<FlashlightSystem>();
            scanner = GetComponent<ScanningSystem>();
            interaction = GetComponent<InteractionSystem>();

            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            if (cameraEffects == null && playerCamera != null) cameraEffects = playerCamera.GetComponent<DiverCameraEffects>();

            yaw = transform.eulerAngles.y;
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.escapeKey.wasPressedThisFrame)
                {
                    GameManager.Instance.TogglePause();
                    return;
                }
                if (kb.tabKey.wasPressedThisFrame)
                {
                    GameManager.Instance.ToggleInventory();
                    return;
                }
            }

            if (GameManager.Instance.CurrentState != GameState.Playing)
            {
                movement.Halt();
                return;
            }

            float dt = Time.deltaTime;
            HandleLook();

            Vector2 moveInput = ReadMoveInput(kb);
            float verticalInput = ReadVerticalInput(kb);
            bool sprint = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);

            movement.Move(moveInput, verticalInput, sprint, playerCamera != null ? playerCamera.transform : transform, dt);
            oxygen.Tick(dt, movement.IsSprinting);
            flashlight.Tick(dt);
            scanner.Tick(dt);
            interaction.Tick(playerCamera != null ? playerCamera.transform : transform);

            if (cameraEffects != null)
            {
                cameraEffects.Tick(dt, movement.SpeedNormalized, moveInput.x);
            }

            if (kb != null)
            {
                if (kb.fKey.wasPressedThisFrame) flashlight.Toggle();
                if (kb.eKey.wasPressedThisFrame) interaction.TryInteract();
                if (kb.qKey.wasPressedThisFrame) scanner.TriggerScan();
            }

            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                scanner.TriggerScan();
            }
        }

        private void HandleLook()
        {
            if (Mouse.current == null || playerCamera == null) return;
            Vector2 delta = Mouse.current.delta.ReadValue();
            float sens = baseLookSensitivity * (GameManager.Instance != null ? GameManager.Instance.MouseSensitivity : 1f);

            yaw += delta.x * sens;
            pitch = Mathf.Clamp(pitch - delta.y * sens, -maxPitchAngle, maxPitchAngle);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private static Vector2 ReadMoveInput(Keyboard kb)
        {
            if (kb == null) return Vector2.zero;
            float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) -
                      (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
            float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f) -
                      (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
            Vector2 v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        private static float ReadVerticalInput(Keyboard kb)
        {
            if (kb == null) return 0f;
            float up = kb.spaceKey.isPressed ? 1f : 0f;
            float down = (kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed || kb.cKey.isPressed) ? 1f : 0f;
            return up - down;
        }
    }
}
