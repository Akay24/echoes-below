using UnityEngine;
using EchoesBelow.Player;

namespace EchoesBelow.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class OxygenRefillStation : MonoBehaviour
    {
        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            other.GetComponent<OxygenSystem>()?.SetRefilling(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            other.GetComponent<OxygenSystem>()?.SetRefilling(false);
        }
    }
}
