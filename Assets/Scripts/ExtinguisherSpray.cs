
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class ExtinguisherSpray : MonoBehaviour
{
    [Header("Espuma")]
    [SerializeField] private ParticleSystem foamParticles;

    [Header("Audio de espuma")]
    [SerializeField] private AudioSource sprayAudioSource;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private XRDirectInteractor currentInteractor;

    private bool isHeld = false;
    private bool isSpraying = false;

    // Evita contabilizar varias veces el mismo extintor.
    private bool hasBeenRegistered = false;

    private float dropCooldownTimer = 0f;
    private const float cooldownDuration = 0.6f;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        if (foamParticles == null)
        {
            foamParticles = GetComponentInChildren<ParticleSystem>();
        }

        if (sprayAudioSource == null)
        {
            sprayAudioSource = GetComponent<AudioSource>();
        }

        if (sprayAudioSource != null)
        {
            sprayAudioSource.playOnAwake = false;
            sprayAudioSource.loop = true;
        }
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnExtinguisherGrabbed);
        grabInteractable.selectExited.AddListener(OnExtinguisherReleased);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnExtinguisherGrabbed);
        grabInteractable.selectExited.RemoveListener(OnExtinguisherReleased);

        SetSprayAudio(false);
    }

    // CONTROL DE SONIDO DE ESPUMA

    private void SetSprayAudio(bool active)
    {
        if (sprayAudioSource == null)
            return;

        if (active)
        {
            if (!sprayAudioSource.isPlaying)
            {
                sprayAudioSource.Play();
            }
        }
        else
        {
            if (sprayAudioSource.isPlaying)
            {
                sprayAudioSource.Stop();
            }
        }
    }

    // CONFIRMAR QUE EL EXTINTOR FUE AGARRADO

    private void OnExtinguisherGrabbed(SelectEnterEventArgs args)
    {
        isHeld = true;

        if (!hasBeenRegistered)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterExtinguisherCollected();

                hasBeenRegistered = true;

                Debug.Log(
                    "Extintor contabilizado: +1 extintor y +10 puntos.",
                    gameObject
                );
            }
            else
            {
                Debug.LogError(
                    "No se encontró GameManager. No se contabilizó el extintor.",
                    gameObject
                );
            }
        }
    }

    private void OnExtinguisherReleased(SelectExitEventArgs args)
    {
        isHeld = false;
        isSpraying = false;

        if (foamParticles != null)
        {
            foamParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        SetSprayAudio(false);
    }

    // DETECCIÓN DE CONTACTO

    private void OnTriggerEnter(Collider other)
    {
        IntentarAgarrar(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        IntentarAgarrar(collision.gameObject);
    }

    // AGARRAR EXTINTOR

    private void IntentarAgarrar(GameObject hitObject)
    {
        if (dropCooldownTimer > 0f)
            return;

        if (grabInteractable.isSelected)
            return;

        XRDirectInteractor interactor =
            hitObject.GetComponentInParent<XRDirectInteractor>();

        if (interactor == null)
            return;

        XRInteractionManager manager =
            grabInteractable.interactionManager;

        if (manager != null)
        {
            currentInteractor = interactor;

            if (rb != null)
            {
                rb.isKinematic = false;
            }

            manager.SelectEnter(
                interactor as IXRSelectInteractor,
                grabInteractable as IXRSelectInteractable
            );

            if (grabInteractable.isSelected)
            {
                isHeld = true;
            }
            else
            {
                currentInteractor = null;
                isHeld = false;

                Debug.LogWarning(
                    "El Interaction Manager no confirmó el agarre.",
                    gameObject
                );
            }
        }
    }

    private void Update()
    {
        if (dropCooldownTimer > 0f)
        {
            dropCooldownTimer -= Time.deltaTime;
        }

        // SOLTAR CON G

        if (grabInteractable.isSelected && currentInteractor != null)
        {
            if (Keyboard.current != null &&
                Keyboard.current.gKey.wasPressedThisFrame)
            {
                SoltarExtintor();
            }
        }

        // ACTIVAR ESPUMA CON F

        if (!isHeld)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (foamParticles != null)
            {
                isSpraying = !isSpraying;

                if (isSpraying)
                {
                    foamParticles.Clear();
                    foamParticles.Play(true);
                    SetSprayAudio(true);

                    Debug.Log("Espuma ACTIVADA", gameObject);
                }
                else
                {
                    foamParticles.Stop(
                        true,
                        ParticleSystemStopBehavior.StopEmittingAndClear
                    );
                    SetSprayAudio(false);

                    Debug.Log("Espuma DETENIDA", gameObject);
                }
            }
        }
    }

    // SOLTAR EXTINTOR

    public void SoltarExtintor()
    {
        XRInteractionManager manager =
            grabInteractable.interactionManager;

        if (manager != null && currentInteractor != null)
        {
            if (foamParticles != null)
            {
                foamParticles.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );
            }

            isSpraying = false;
            SetSprayAudio(false);

            manager.SelectExit(
                currentInteractor as IXRSelectInteractor,
                grabInteractable as IXRSelectInteractable
            );

            isHeld = false;

            dropCooldownTimer = cooldownDuration;
            currentInteractor = null;
        }
    }
}