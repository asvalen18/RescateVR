using UnityEngine;

public class DoorKnobTrigger : MonoBehaviour
{
    private IndependentDoor doorScript;

    private void Start()
    {
        doorScript = GetComponentInParent<IndependentDoor>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Solo activa la puerta si lo que toca la esfera es la mano/controlador
        if (other.CompareTag("GameController") || other.CompareTag("Player"))
        {
            Debug.Log("Mano detectada correctamente: " + other.gameObject.name);
            
            if (doorScript != null)
            {
                doorScript.ToggleDoor();
            }
        }
    }
}