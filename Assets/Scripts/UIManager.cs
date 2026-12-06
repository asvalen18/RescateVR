using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Canvas")]
    [SerializeField] private GameObject hudCanvas;
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private GameObject youWinCanvas;

    [Header("Control del jugador VR")]
    [SerializeField] private GameObject locomotionSystem;
    [SerializeField] private Behaviour[] worldInteractors;

    [Header("Textos del HUD")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI extinguisherText;
    [SerializeField] private TextMeshProUGUI kitText;
    [SerializeField] private TextMeshProUGUI doorText;
    [SerializeField] private TextMeshProUGUI fireText;
    [SerializeField] private TextMeshProUGUI victimText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Puntuacion final")]
    [SerializeField] private TextMeshProUGUI victoryScoreText;
    [SerializeField] private TextMeshProUGUI defeatScoreText;

    private int currentScore = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (hudCanvas != null)
            hudCanvas.SetActive(true);

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        if (youWinCanvas != null)
            youWinCanvas.SetActive(false);

        SetPlayerGameState(true);

        // Comprobar referencias del HUD
        Debug.Log("========== REVISION UI MANAGER ==========");

        RevisarReferencia("HUD Canvas", hudCanvas);
        RevisarReferencia("Timer Text", timerText);
        RevisarReferencia("Extinguisher Text", extinguisherText);
        RevisarReferencia("Kit Text", kitText);
        RevisarReferencia("Door Text", doorText);
        RevisarReferencia("Fire Text", fireText);
        RevisarReferencia("Victim Text", victimText);
        RevisarReferencia("Score Text", scoreText);
        RevisarReferencia("Victory Score Text", victoryScoreText);
        RevisarReferencia("Defeat Score Text", defeatScoreText);

        Debug.Log("========== FIN REVISION UI MANAGER ==========");
    }

    // REVISION DE REFERENCIAS

    private void RevisarReferencia(string nombre, Object referencia)
    {
        if (referencia == null)
        {
            Debug.LogError("[UI] " + nombre + " NO esta asignado.", this);
        }
        else
        {
            Debug.Log("[UI] " + nombre + " asignado correctamente: " +
                      referencia.name, this);
        }
    }

    // BLOQUEAR O HABILITAR JUGADOR

    private void SetPlayerGameState(bool isEnabled)
    {
        if (locomotionSystem != null)
        {
            locomotionSystem.SetActive(isEnabled);
        }

        if (worldInteractors != null)
        {
            foreach (Behaviour interactor in worldInteractors)
            {
                if (interactor != null)
                {
                    interactor.enabled = isEnabled;
                }
            }
        }
    }

    // TEMPORIZADOR

    public void UpdateTimerUI(float timeRemaining)
    {
        if (timerText == null)
        {
            Debug.LogError("[UI] timerText es NULL.", this);
            return;
        }

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = string.Format(
            "Tiempo: {0:00}:{1:00}",
            minutes,
            seconds
        );
    }

    // EXTINTORES

    public void UpdateExtinguisherUI(int current, int total)
    {
        if (extinguisherText == null)
        {
            Debug.LogError("[UI] extinguisherText NO esta asignado.", this);
            return;
        }

        extinguisherText.text = string.Format(
            "Extintores: {0}", current
        );

        Debug.Log(
            "[UI] Texto de extintores actualizado: " +
            extinguisherText.text +
            " | Objeto: " + extinguisherText.gameObject.name +
            " | Canvas activo: " +
            (hudCanvas != null && hudCanvas.activeInHierarchy),
            this
        );
    }

    // BOTIQUINES

    public void UpdateKitUI(int current, int total)
    {
        if (kitText == null)
        {
            Debug.LogError("[UI] kitText NO esta asignado.", this);
            return;
        }

        kitText.text = string.Format(
            "Botiquines: {0}", current
        );
    }

    // PUERTAS

    public void UpdateDoorUI(int current, int total)
    {
        if (doorText == null)
        {
            Debug.LogError("[UI] doorText NO esta asignado.", this);
            return;
        }

        doorText.text = string.Format(
            "Puertas abiertas: {0}", current
        );
    }

    // INCENDIOS

    public void UpdateFireUI(int current, int total)
    {
        if (fireText == null)
        {
            Debug.LogError("[UI] fireText NO esta asignado.", this);
            return;
        }

        fireText.text = string.Format(
            "Incendios: {0}/{1}", current, total
        );
    }

    // VICTIMAS

    public void UpdateVictimUI(int current, int total)
    {
        if (victimText == null)
        {
            Debug.LogError("[UI] victimText NO esta asignado.", this);
            return;
        }

        victimText.text = string.Format(
            "Victimas: {0}/{1}", current, total
        );
    }

    // PUNTUACION

    public void UpdateScoreUI(int score)
    {
        currentScore = score;

        if (scoreText == null)
        {
            Debug.LogError("[UI] scoreText NO esta asignado.", this);
        }
        else
        {
            scoreText.text = string.Format(
                "Puntaje: {0}", currentScore
            );

            Debug.Log(
                "[UI] Texto de puntaje actualizado: " +
                scoreText.text +
                " | Objeto: " + scoreText.gameObject.name,
                this
            );
        }

        if (victoryScoreText != null)
        {
            victoryScoreText.text = string.Format(
                "Puntaje final: {0}", currentScore
            );
        }

        if (defeatScoreText != null)
        {
            defeatScoreText.text = string.Format(
                "Puntaje final: {0}", currentScore
            );
        }
    }

    // PANTALLA DE DERROTA

    public void ShowGameOverScreen()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Escena_Menu");
    /*    int finalScore = GameManager.Instance != null
            ? GameManager.Instance.GetTotalScore()
            : currentScore;

        UpdateScoreUI(finalScore);

        if (hudCanvas != null)
            hudCanvas.SetActive(false);

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(true);

        SetPlayerGameState(false);
    */
    }

    // PANTALLA DE VICTORIA

    public void ShowWinScreen()
    {
        int finalScore = GameManager.Instance != null
            ? GameManager.Instance.GetTotalScore()
            : currentScore;

        UpdateScoreUI(finalScore);

        if (hudCanvas != null)
            hudCanvas.SetActive(false);

        if (youWinCanvas != null)
            youWinCanvas.SetActive(true);

        SetPlayerGameState(false);
    }
}
