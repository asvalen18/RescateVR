using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public class AutoGrabOnTouch : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private XRDirectInteractor currentInteractor; // Guardamos quién tiene el objeto

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verificar si la mano o controlador tocó el objeto y no lo tenemos agarrado aún
        XRDirectInteractor interactor = other.GetComponentInParent<XRDirectInteractor>();

        if (interactor != null && !grabInteractable.isSelected)
        {
            XRInteractionManager manager = grabInteractable.interactionManager;
            if (manager != null)
            {
                // Guardamos la referencia del interactor para poder soltarlo después
                currentInteractor = interactor;

                // Forzar el agarre
                manager.SelectEnter(interactor as IXRSelectInteractor, grabInteractable as IXRSelectInteractable);
                Debug.Log("Extintor agarrado por toque.");
            }
        }
    }

    private void Update()
    {
        // Si el extintor está seleccionado y presionamos una tecla (ej. la letra G o Q) para soltarlo
        if (grabInteractable.isSelected && currentInteractor != null)
        {
            if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
            {
                SoltarExtintor();
            }
        }
    }

    public void SoltarExtintor()
    {
        XRInteractionManager manager = grabInteractable.interactionManager;
        if (manager != null && currentInteractor != null)
        {
            // Forzar la liberación del objeto
            manager.SelectExit(currentInteractor as IXRSelectInteractor, grabInteractable as IXRSelectInteractable);
            Debug.Log("Extintor soltado.");
            
            // Limpiar la referencia
            currentInteractor = null;
        }
    }
}