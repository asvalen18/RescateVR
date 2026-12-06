

using UnityEngine;
using System;

public class FireController : MonoBehaviour
{
    private bool isExtinguished = false;

    public void ApagarFuego()
    {
        if (isExtinguished) return;

        isExtinguished = true;

        Debug.Log("[FUEGO 1] Se ejecutó ApagarFuego().", gameObject);

        if (GameManager.Instance == null)
        {
            Debug.LogError("[FUEGO ERROR] GameManager.Instance es NULL.", gameObject);
        }
        else
        {
            Debug.Log("[FUEGO 2] GameManager encontrado. Registrando incendio...", gameObject);

            try
            {
                GameManager.Instance.RegisterFireExtinguished();

                Debug.Log("[FUEGO 3] Registro completado correctamente.", gameObject);
            }
            catch (Exception e)
            {
                Debug.LogError("[FUEGO ERROR] Error al registrar el incendio: " + e, gameObject);
            }
        }

        Debug.Log("[FUEGO 4] Desactivando objeto de fuego.", gameObject);

        gameObject.SetActive(false);
    }
}
