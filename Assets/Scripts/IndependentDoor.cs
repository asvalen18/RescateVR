
using System.Collections;
using UnityEngine;

public class IndependentDoor : MonoBehaviour
{
    [Header("Configuracion de Animacion")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float speed = 3f;

    private bool isOpen = false;
    private bool hasBeenRegistered = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private Coroutine animationCoroutine;

    private void Start()
    {
        // Guarda la rotacion inicial de cada instancia
        closedRotation = transform.localRotation;

        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;

        // Registrar solamente la primera apertura
        if (isOpen && !hasBeenRegistered)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterDoorOpened();

                hasBeenRegistered = true;

                Debug.Log(
                    "Puerta registrada: +1 puerta y +5 puntos.",
                    gameObject
                );
            }
            else
            {
                Debug.LogError(
                    "No se encontro GameManager para registrar la puerta.",
                    gameObject
                );
            }
        }

        // Detener animacion anterior si existe
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine = StartCoroutine(AnimateDoor());
    }

    private IEnumerator AnimateDoor()
    {
        Quaternion targetRotation =
            isOpen ? openRotation : closedRotation;

        while (Quaternion.Angle(
            transform.localRotation,
            targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                Time.deltaTime * speed
            );

            yield return null;
        }

        transform.localRotation = targetRotation;

        animationCoroutine = null;
    }
}
