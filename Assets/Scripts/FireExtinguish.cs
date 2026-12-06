using UnityEngine;

public class FireExtinguish : MonoBehaviour
{
    [Header("Audio del fuego y recompensa")]
    [SerializeField] private AudioSource fireAudioSource;
    [SerializeField] private ProximityFireAudio proximityFireAudio;
    [SerializeField] private AudioClip rewardClip;
    [SerializeField] private AudioSource rewardAudioSource;

    private bool isExtinguished = false;

    private ParticleSystem[] fireParticles;
    private Light[] fireLights;
    private Collider fireCollider;

    private void Awake()
    {
        fireParticles =
            GetComponentsInChildren<ParticleSystem>(true);

        fireLights =
            GetComponentsInChildren<Light>(true);

        fireCollider = GetComponent<Collider>();

        if (fireAudioSource == null)
        {
            fireAudioSource = GetComponentInChildren<AudioSource>();
        }

        if (proximityFireAudio == null)
        {
            proximityFireAudio = GetComponent<ProximityFireAudio>();
        }
    }

    // Se ejecuta cuando una partícula colisiona con el fuego.
    private void OnParticleCollision(GameObject other)
    {
        Debug.Log(
            "COLISIÓN - Fuego: " + gameObject.name +
            " | Objeto recibido: " + other.name,
            gameObject
        );

        if (isExtinguished)
            return;

        if (!other.CompareTag("Foam"))
            return;

        ApagarFuego();
    }

    public void ApagarFuego()
    {
        if (isExtinguished)
            return;

        isExtinguished = true;

        // Desactivar proximidad y detener el sonido del fuego.
        if (proximityFireAudio != null)
        {
            proximityFireAudio.enabled = false;
        }

        if (fireAudioSource != null)
        {
            fireAudioSource.loop = false;
            fireAudioSource.Stop();
        }

        // Reproducir sonido de recompensa.
        PlayRewardSound();

        // Registrar el incendio en GameManager.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterFireExtinguished();

            Debug.Log(
                "INCENDIO REGISTRADO: " + gameObject.name +
                " | ID: " + GetInstanceID(),
                gameObject
            );
        }
        else
        {
            Debug.LogError(
                "No se encontró GameManager para registrar el incendio.",
                gameObject
            );
        }

        // Detener todas las llamas.
        foreach (ParticleSystem fire in fireParticles)
        {
            fire.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        // Apagar las luces del incendio.
        foreach (Light fireLight in fireLights)
        {
            fireLight.enabled = false;
        }

        // Desactivar el collider.
        if (fireCollider != null)
        {
            fireCollider.enabled = false;
        }

        Debug.Log("¡Fuego extinguido!", gameObject);
    }

private void PlayRewardSound()
{
    if (rewardClip == null)
    {
        Debug.LogWarning("[FireExtinguish] No hay Reward Clip asignado.", this);
        return;
    }

    if (rewardAudioSource != null)
    {
        rewardAudioSource.enabled = true;
        rewardAudioSource.PlayOneShot(rewardClip);
        return;
    }

    if (GameManager.Instance != null)
    {
        GameManager.Instance.PlaySFX(rewardClip);
        return;
    }

    if (fireAudioSource != null)
    {
        fireAudioSource.enabled = true;
        fireAudioSource.PlayOneShot(rewardClip);
    }
    else
    {
        AudioSource.PlayClipAtPoint(rewardClip, transform.position);
    }
}
}