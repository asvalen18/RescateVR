

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class BotiquinInteractable : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private XRDirectInteractor currentInteractor;

    private bool registrado = false;

    private float dropCooldownTimer = 0f;
    private const float cooldownDuration = 0.6f;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        IntentarAgarrar(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        IntentarAgarrar(collision.gameObject);
    }

    private void IntentarAgarrar(GameObject hitObject)
    {
        if (dropCooldownTimer > 0f) return;
        if (grabInteractable.isSelected) return;

        XRDirectInteractor interactor =
            hitObject.GetComponentInParent<XRDirectInteractor>();

        if (interactor == null) return;

        XRInteractionManager manager =
            grabInteractable.interactionManager;

        if (manager == null) return;

        currentInteractor = interactor;

        if (rb != null)
            rb.isKinematic = false;

        manager.SelectEnter(
            interactor as IXRSelectInteractor,
            grabInteractable as IXRSelectInteractable
        );

        // Registrar únicamente la primera recogida
        if (!registrado)
        {
            registrado = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterKitCollected();
                Debug.Log("Botiquín recogido y registrado.", gameObject);
            }
            else
            {
                Debug.LogError("No se encontró GameManager.");
            }
        }
    }

    private void Update()
    {
        if (dropCooldownTimer > 0f)
            dropCooldownTimer -= Time.deltaTime;

        // Soltar el botiquín con la tecla G
        if (grabInteractable.isSelected &&
            currentInteractor != null &&
            Keyboard.current != null &&
            Keyboard.current.gKey.wasPressedThisFrame)
        {
            SoltarBotiquin();
        }
    }

    public void SoltarBotiquin()
    {
        XRInteractionManager manager =
            grabInteractable.interactionManager;

        if (manager != null && currentInteractor != null)
        {
            manager.SelectExit(
                currentInteractor as IXRSelectInteractor,
                grabInteractable as IXRSelectInteractable
            );

            dropCooldownTimer = cooldownDuration;
            currentInteractor = null;
        }
    }
}
