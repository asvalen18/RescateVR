using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ProximityFireAudio : MonoBehaviour
{
    [SerializeField] private float activationDistance = 1.5f;
    [SerializeField] private Transform playerTarget;
    [SerializeField] private bool ignoreHeightDifference = true;
    [SerializeField] private bool playOnlyOnce = false;

    private AudioSource fireAudio;
    private bool hasTriggered = false;

    private void Awake()
    {
        fireAudio = GetComponent<AudioSource>();
        fireAudio.playOnAwake = false;
        fireAudio.loop = true;
    }

    private void Start()
    {
        if (playerTarget == null)
        {
            if (Camera.main != null)
            {
                playerTarget = Camera.main.transform;
            }
            else
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                    playerTarget = playerObj.transform;
            }
        }

        if (playerTarget == null)
        {
            Debug.LogWarning("[ProximityFireAudio] No se encontró Main Camera ni objeto con Tag 'Player'.", this);
        }
    }

    private void Update()
    {
        if (fireAudio == null || playerTarget == null) return;
        if (playOnlyOnce && hasTriggered) return;

        Vector3 firePos = transform.position;
        Vector3 playerPos = playerTarget.position;

        if (ignoreHeightDifference)
        {
            firePos.y = 0f;
            playerPos.y = 0f;
        }

        float distance = Vector3.Distance(firePos, playerPos);

        if (distance <= activationDistance)
        {
            if (!fireAudio.isPlaying)
            {
                fireAudio.Play();
                hasTriggered = true;
            }
        }
        else if (!playOnlyOnce && fireAudio.isPlaying)
        {
            fireAudio.Stop();
        }
    }
}