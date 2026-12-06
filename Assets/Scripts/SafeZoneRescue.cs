using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SafeZoneRescue : MonoBehaviour
{
    private void Awake()
    {
        BoxCollider zoneCollider = GetComponent<BoxCollider>();

        if (!zoneCollider.isTrigger)
        {
            Debug.LogError(
                "El Box Collider de ZonaSegura debe tener Is Trigger activado.",
                this
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        VictimRescue victim = other.GetComponentInParent<VictimRescue>();

        if (victim == null || victim.IsRescued)
            return;

        victim.CompleteRescue();

        if (victim.IsRescued)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterVictimRescued();

                Debug.Log(
                    "Rescate contabilizado: " + victim.gameObject.name,
                    victim.gameObject
                );
            }
            else
            {
                Debug.LogError("No se encontró GameManager.");
            }
        }
    }
}