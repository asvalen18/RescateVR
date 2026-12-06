using UnityEngine;

public class FoamCollisionHandler : MonoBehaviour
{
    private void OnParticleCollision(GameObject other)
    {
        // Comprobamos si el objeto impactado tiene el script FireController
        FireController fuego = other.GetComponent<FireController>();
        if (fuego != null)
        {
            fuego.ApagarFuego();
        }
    }
}