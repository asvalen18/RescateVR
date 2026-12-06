
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class VictimRescue : MonoBehaviour
{
    [Header("Audio de Rescate")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoRecoger;
    [SerializeField] private AudioClip sonidoAreaSegura;
    [SerializeField] private bool reproducirRecogerSoloPrimeraVez = true;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private XRDirectInteractor currentInteractor;

    private bool isHeld = false;
    private bool isRescued = false;
    private bool yaSonoRecoger = false;

    private float dropCooldownTimer = 0f;
    private const float cooldownDuration = 0.6f;

    public bool IsHeld => isHeld;
    public bool IsRescued => isRescued;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 0 = 2D claro en VR
        }

        isHeld = false;
        isRescued = false;
        yaSonoRecoger = false;
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnVictimGrabbed);
        grabInteractable.selectExited.AddListener(OnVictimReleased);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnVictimGrabbed);
        grabInteractable.selectExited.RemoveListener(OnVictimReleased);
    }

    private void OnVictimGrabbed(SelectEnterEventArgs args)
    {
        isHeld = true;

        if (isRescued)
            return;

        if (!reproducirRecogerSoloPrimeraVez || !yaSonoRecoger)
        {
            yaSonoRecoger = true;
            ReproducirSonido(sonidoRecoger);
        }
    }

    private void OnVictimReleased(SelectExitEventArgs args)
    {
        isHeld = false;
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
        if (isRescued || dropCooldownTimer > 0f)
            return;

        if (grabInteractable.isSelected)
            return;

        XRDirectInteractor interactor =
            hitObject.GetComponentInParent<XRDirectInteractor>();

        if (interactor == null)
            return;

        XRInteractionManager manager =
            grabInteractable.interactionManager;

        if (manager == null)
        {
            Debug.LogError(
                "No se encontró XR Interaction Manager.",
                gameObject
            );
            return;
        }

        currentInteractor = interactor;

        manager.SelectEnter(
            interactor as IXRSelectInteractor,
            grabInteractable as IXRSelectInteractable
        );

        if (!grabInteractable.isSelected)
        {
            currentInteractor = null;
            isHeld = false;

            Debug.LogWarning(
                "No se pudo seleccionar la víctima.",
                gameObject
            );
        }
    }

    private void Update()
    {
        if (dropCooldownTimer > 0f)
            dropCooldownTimer -= Time.deltaTime;

        if (grabInteractable.isSelected &&
            currentInteractor != null &&
            Keyboard.current != null &&
            Keyboard.current.gKey.wasPressedThisFrame)
        {
            SoltarVictima();
        }
    }

    public void SoltarVictima()
    {
        XRInteractionManager manager =
            grabInteractable.interactionManager;

        if (manager == null || currentInteractor == null)
            return;

        manager.SelectExit(
            currentInteractor as IXRSelectInteractor,
            grabInteractable as IXRSelectInteractable
        );

        isHeld = false;
        currentInteractor = null;
        dropCooldownTimer = cooldownDuration;
    }

    public void CompleteRescue()
    {
        if (isRescued)
            return;

        isRescued = true;
        ReproducirSonido(sonidoAreaSegura);

        if (grabInteractable.isSelected)
            SoltarVictima();

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.useGravity = false;
        rb.isKinematic = true;

        grabInteractable.enabled = false;

        Debug.Log(
            "Víctima rescatada: " + gameObject.name,
            gameObject
        );
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (clip == null)
            return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else if (Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }
    }
}