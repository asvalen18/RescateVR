using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuResultadoController : MonoBehaviour
{
    [Header("Escena de Juego")]
    [SerializeField] private string nombreEscenaJuego = "RescateEdificio";

    [Header("Canvas en Escena_Menu")]
    [SerializeField] private GameObject canvasMenuPrincipal;
    [SerializeField] private GameObject canvasYouWin;
    [SerializeField] private GameObject canvasGameOver;

    [Header("Textos de Puntaje (TextMeshPro)")]
    [SerializeField] private TMP_Text textoPuntajeYouWin;
    [SerializeField] private TMP_Text textoPuntajeGameOver;

    [Header("Sonidos de Resultado")]
    [SerializeField] private AudioSource audioSourceResultado;
    [SerializeField] private AudioClip sonidoYouWin;
    [SerializeField] private AudioClip sonidoGameOver;

    [Header("Formato y Posicion frente al jugador")]
    [SerializeField] private string prefijoPuntaje = "Puntaje: ";
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private float distanciaFrente = 2.0f;
    [SerializeField] private float alturaOffset = 0f;
    [SerializeField] private bool invertirFrente180 = false;

    private IEnumerator Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (canvasMenuPrincipal != null) canvasMenuPrincipal.SetActive(false);
        if (canvasYouWin != null) canvasYouWin.SetActive(false);
        if (canvasGameOver != null) canvasGameOver.SetActive(false);

        // Espera un frame para que XR Origin / Device Simulator posicione la camara
        yield return null;

        ResolverCamara();

        if (ResultadoPartida.estadoFinal == EstadoFinalPartida.Victoria)
        {
            ActivarYCentrar(canvasYouWin);
            if (textoPuntajeYouWin != null)
                textoPuntajeYouWin.text = $"{prefijoPuntaje}{ResultadoPartida.puntajeFinal}";

            ReproducirSonido(sonidoYouWin);
        }
        else if (ResultadoPartida.estadoFinal == EstadoFinalPartida.Derrota)
        {
            ActivarYCentrar(canvasGameOver);
            if (textoPuntajeGameOver != null)
                textoPuntajeGameOver.text = $"{prefijoPuntaje}{ResultadoPartida.puntajeFinal}";

            ReproducirSonido(sonidoGameOver);
        }
        else if (canvasMenuPrincipal != null)
        {
            ActivarYCentrar(canvasMenuPrincipal);
        }

        ResultadoPartida.LimpiarTodo();
    }

    public void MostrarMenuPrincipal()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (canvasYouWin != null) canvasYouWin.SetActive(false);
        if (canvasGameOver != null) canvasGameOver.SetActive(false);

        ResolverCamara();
        ActivarYCentrar(canvasMenuPrincipal);
    }

    public void IniciarJuegoLimpio()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        ResultadoPartida.LimpiarTodo();

        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void SalirDelJuego()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        ResultadoPartida.LimpiarTodo();

        Debug.Log("[MenuResultadoController] Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ResolverCamara()
    {
        if (camaraJugador == null || !camaraJugador.isActiveAndEnabled)
        {
            camaraJugador = Camera.main;
        }
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (clip == null) return;

        if (audioSourceResultado == null)
        {
            audioSourceResultado = GetComponent<AudioSource>();
        }

        if (audioSourceResultado != null)
        {
            audioSourceResultado.spatialBlend = 0f;
            audioSourceResultado.PlayOneShot(clip);
        }
        else if (camaraJugador != null)
        {
            AudioSource.PlayClipAtPoint(clip, camaraJugador.transform.position);
        }
    }

    private void ActivarYCentrar(GameObject canvasObj)
    {
        if (canvasObj == null) return;
        canvasObj.SetActive(true);
        CentrarFrenteACamara(canvasObj.transform);
    }

    private void CentrarFrenteACamara(Transform objetivo)
    {
        ResolverCamara();
        if (camaraJugador == null) return;

        Transform camT = camaraJugador.transform;
        Vector3 forwardPlano = Vector3.ProjectOnPlane(camT.forward, Vector3.up).normalized;
        if (forwardPlano.sqrMagnitude < 0.001f)
            forwardPlano = camT.forward.normalized;

        Vector3 posicion = camT.position + forwardPlano * distanciaFrente + Vector3.up * alturaOffset;
        objetivo.position = posicion;

        Vector3 direccionHaciaCamara = posicion - camT.position;
        if (invertirFrente180)
        {
            direccionHaciaCamara = -direccionHaciaCamara;
        }

        if (direccionHaciaCamara.sqrMagnitude > 0.0001f)
            objetivo.rotation = Quaternion.LookRotation(direccionHaciaCamara.normalized, Vector3.up);
    }
}