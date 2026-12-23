using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Player
{
    public class InteractionSystem : MonoBehaviour
    {
        [SerializeField] private float interactDistance = 3.8f;
        [SerializeField] private LayerMask interactLayer = ~0;

        private IInteractable currentTarget;
        private string lastPrompt = string.Empty;

        public IInteractable CurrentTarget => currentTarget;

        public void Tick(Transform cameraTransform)
        {
            if (cameraTransform == null) return;

            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            IInteractable found = null;

            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer, QueryTriggerInteraction.Collide))
            {
                var candidate = hit.collider.GetComponentInParent<IInteractable>();
                if (candidate != null && candidate.CanInteract)
                {
                    found = candidate;
                }
            }

            currentTarget = found;
            string prompt = currentTarget != null ? $"[E] {currentTarget.InteractionPrompt}" : string.Empty;
            if (prompt != lastPrompt)
            {
                lastPrompt = prompt;
                EventBus.RaiseInteractionPromptChanged(prompt);
            }
        }

        public void TryInteract()
        {
            if (currentTarget == null || !currentTarget.CanInteract) return;
            currentTarget.Interact(gameObject);
            lastPrompt = string.Empty;
            EventBus.RaiseInteractionPromptChanged(string.Empty);
        }
    }
}
