using UnityEngine;

public class CanvasFollowCamera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cameraTransform;

    [Header("Ajustes de Posición")]
    [SerializeField] private float distance = 1.2f;      // Distancia frente a la cara (1.2m evita atravesar paredes)
    [SerializeField] private float heightOffset = -0.1f; // Ligera inclinación hacia abajo para no tapar la vista
    [SerializeField] private float smoothSpeed = 10f;    // Velocidad de suavizado para evitar temblores

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        // 1. Calcular posición objetivo frente a la Main Camera
        Vector3 targetPosition = cameraTransform.position 
                               + (cameraTransform.forward * distance) 
                               + (cameraTransform.up * heightOffset);

        // 2. Mover suavemente el Canvas
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);

        // 3. Orientar el Canvas hacia la mirada del jugador (evita giros al revés)
        transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position);
    }
}