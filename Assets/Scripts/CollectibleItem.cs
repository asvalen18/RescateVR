using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Verificar si es el jugador o la mano/interactor VR
        if (other.CompareTag("Player") || other.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>() != null)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddItem();
            }

            Destroy(gameObject); // Destruir el objeto tras ser recolectado
        }
    }
}
