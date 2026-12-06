using UnityEngine;
using UnityEngine.SceneManagement; // Requerido para cambiar de escena

public class ControladorEscenas : MonoBehaviour
{
    [Header("Paneles del Menú")]
    public GameObject panelMenuPrincipal; // Arrastra aquí el panel con los botones principales
    public GameObject panelCreditos;      // Arrastra aquí el panel con la información/créditos

    // 1. Función para el botón "JUGAR"
    public void CambiarAlJuego()
    {
        SceneManager.LoadScene("RescateEdificio"); 
    }

    // 2. Función para el botón "VER INFORMACIÓN / CRÉDITOS"
    public void MostrarCreditos()
    {
        panelMenuPrincipal.SetActive(false); // Oculta los botones de Jugar/Salir
        panelCreditos.SetActive(true);       // Muestra el texto de información
    }

    // 3. Función para el botón "VOLVER" (dentro de los créditos)
    public void VolverAlMenu()
    {
        panelCreditos.SetActive(false);       // Oculta la información
        panelMenuPrincipal.SetActive(true);  // Vuelve a mostrar el menú principal
    }

    // 4. Función para el botón "SALIR"
    public void SalirDelJuego()
    {
        // Esto cierra el juego cuando esté compilado/exportado (Gafas VR, PC, etc.)
        Application.Quit();

        // Esto detiene el modo Play dentro del editor de Unity para que puedas probar que funciona
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

