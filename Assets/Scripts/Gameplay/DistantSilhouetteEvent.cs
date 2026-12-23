using UnityEngine;

namespace EchoesBelow.Gameplay
{
    /// <summary>
    /// Moves a distant leviathan silhouette smoothly across the abyss once the player triggers the approach volume.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class DistantSilhouetteEvent : MonoBehaviour
    {
        [SerializeField] private Transform silhouette;
        [SerializeField] private Vector3 endOffset = new Vector3(48f, 4f, 0f);
        [SerializeField] private float speed = 4.2f;

        private bool active;
        private Vector3 targetPos;

        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        public void Configure(Transform target, Vector3 offset, float moveSpeed = 4.2f)
        {
            silhouette = target;
            endOffset = offset;
            speed = moveSpeed;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (active || !other.CompareTag("Player") || silhouette == null) return;
            active = true;
            targetPos = silhouette.position + endOffset;
            Core.EventBus.RaiseNotification("...movement detected in the trench ahead.");
        }

        private void Update()
        {
            if (!active || silhouette == null) return;
            silhouette.position = Vector3.MoveTowards(silhouette.position, targetPos, speed * Time.deltaTime);
            if (Vector3.Distance(silhouette.position, targetPos) < 0.25f)
            {
                silhouette.gameObject.SetActive(false);
                active = false;
            }
        }
    }
}
