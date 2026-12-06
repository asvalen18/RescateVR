using UnityEngine;

public class PickupSound : MonoBehaviour
{
    [Header("Audio de Recoleccion")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoRecoleccion;
    [SerializeField] private bool reproducirSoloPrimeraVez = true;

    private bool yaSono = false;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 0 = 2D claro en VR
        }

        yaSono = false;
    }

    // Llámalo desde Select Entered de XRGrabInteractable o desde tu script al recogerlo
    public void ReproducirSonidoRecoleccion()
    {
        if (sonidoRecoleccion == null) return;
        if (reproducirSoloPrimeraVez && yaSono) return;

        yaSono = true;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(sonidoRecoleccion);
        }
        else if (Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(sonidoRecoleccion, Camera.main.transform.position);
        }
    }
}