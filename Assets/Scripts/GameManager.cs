using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuracion de la mision")]
    [SerializeField] private float missionDuration = 25f * 60f;
    [SerializeField] private int targetFires = 4;
    [SerializeField] private int targetVictims = 3;

    [Header("Puntuacion por accion")]
    [SerializeField] private int pointsPerVictim = 100;
    [SerializeField] private int pointsPerFire = 75;
    [SerializeField] private int pointsPerKit = 20;
    [SerializeField] private int pointsPerExtinguisher = 10;
    [SerializeField] private int pointsPerDoor = 5;

    [Header("Contadores")]
    private int collectedExtinguishers = 0;
    private int collectedKits = 0;
    private int openedDoors = 0;
    private int extinguishedFires = 0;
    private int rescuedVictims = 0;

    [Header("Puntuacion total")]
    private int totalScore = 0;

    [Header("Audio")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip collectSFX;
    [SerializeField] private AudioClip collectExtinguisherSFX;
    [SerializeField] private AudioClip collectKitSFX;
    [SerializeField] private AudioClip winSFX;
    [SerializeField] private AudioClip gameOverSFX;

    [Header("Interfaz y Transicion de Escena")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private string menuSceneName = "Escena_Menu";
    [SerializeField] private float delayBeforeLoadScene = 1.5f;

    private float timeRemaining;
    private bool isTimerRunning = false;
    private bool isGameOver = false;
    private bool missionStarted = false;
    private bool isTransitioningToMenu = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        timeRemaining = missionDuration;
        isTimerRunning = false;
        isGameOver = false;
        missionStarted = false;
        isTransitioningToMenu = false;

        if (uiManager == null)
            uiManager = UIManager.Instance;

        collectedExtinguishers = 0;
        collectedKits = 0;
        openedDoors = 0;
        extinguishedFires = 0;
        rescuedVictims = 0;
        totalScore = 0;

        UpdateUI();
        StartMission();
    }

    private void Update()
    {
        if (!isTimerRunning || isGameOver)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateUI();
            TriggerGameOver();
            return;
        }

        if (uiManager != null)
            uiManager.UpdateTimerUI(timeRemaining);
    }

    // INICIO DE LA MISION

    public void StartMission()
    {
        if (missionStarted || isGameOver)
            return;

        missionStarted = true;
        isTimerRunning = true;

        if (bgmSource != null && !bgmSource.isPlaying)
            bgmSource.Play();

        UpdateUI();
    }

    // EXTINTORES RECOGIDOS

    public void RegisterExtinguisherCollected()
    {
        Debug.Log(
            "[GM] Registro de extintor. Mision iniciada: " +
            missionStarted + " | Juego terminado: " + isGameOver
        );

        if (isGameOver || !missionStarted)
            return;

        collectedExtinguishers++;
        AddScore(pointsPerExtinguisher);

        PlaySFX(collectExtinguisherSFX != null ? collectExtinguisherSFX : collectSFX);
        UpdateUI();
    }

    // BOTIQUINES RECOGIDOS

    public void RegisterKitCollected()
    {
        if (isGameOver || !missionStarted)
            return;

        collectedKits++;
        AddScore(pointsPerKit);

        PlaySFX(collectKitSFX != null ? collectKitSFX : collectSFX);
        UpdateUI();
    }

    // PUERTAS ABIERTAS

    public void RegisterDoorOpened()
    {
        if (isGameOver || !missionStarted)
            return;

        openedDoors++;
        AddScore(pointsPerDoor);

        UpdateUI();
    }

    // INCENDIOS EXTINGUIDOS

    public void RegisterFireExtinguished()
    {
        if (isGameOver || !missionStarted)
            return;

        if (extinguishedFires >= targetFires)
            return;

        extinguishedFires++;
        AddScore(pointsPerFire);

        UpdateUI();
        CheckVictory();
    }

    // VICTIMAS RESCATADAS

    public void RegisterVictimRescued()
    {
        if (isGameOver || !missionStarted)
            return;

        if (rescuedVictims >= targetVictims)
            return;

        rescuedVictims++;
        AddScore(pointsPerVictim);

        UpdateUI();
        CheckVictory();
    }

    // SUMAR PUNTOS

    private void AddScore(int points)
    {
        totalScore += points;

        if (totalScore < 0)
            totalScore = 0;
    }

    // COMPATIBILIDAD CON CollectibleItem.cs

    public void AddItem()
    {
        RegisterExtinguisherCollected();
    }

    // COMPROBAR VICTORIA

    private void CheckVictory()
    {
        if (extinguishedFires >= targetFires &&
            rescuedVictims >= targetVictims)
        {
            TriggerWin();
        }
    }

    // ACTUALIZAR HUD

    private void UpdateUI()
    {
        if (uiManager == null)
        {
            Debug.LogError(
                "[GM] No hay una referencia valida a UIManager."
            );
            return;
        }

        uiManager.UpdateTimerUI(timeRemaining);

        uiManager.UpdateExtinguisherUI(
            collectedExtinguishers, 0
        );

        uiManager.UpdateKitUI(collectedKits, 0);
        uiManager.UpdateDoorUI(openedDoors, 0);

        uiManager.UpdateFireUI(
            extinguishedFires, targetFires
        );

        uiManager.UpdateVictimUI(
            rescuedVictims, targetVictims
        );

        uiManager.UpdateScoreUI(totalScore);
    }

    // VICTORIA

    private void TriggerWin()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isTimerRunning = false;

        StopBGM();
        PlaySFX(winSFX);

        if (uiManager != null)
            uiManager.ShowWinScreen();

        IrAMenuConResultado(EstadoFinalPartida.Victoria);
    }

    // DERROTA

    private void TriggerGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isTimerRunning = false;

        StopBGM();
        PlaySFX(gameOverSFX);

        if (uiManager != null)
            uiManager.ShowGameOverScreen();

        IrAMenuConResultado(EstadoFinalPartida.Derrota);
    }

    // TRANSICION A ESCENA_MENU CON RESULTADO Y PUNTAJE

    private void IrAMenuConResultado(EstadoFinalPartida estado)
    {
        if (isTransitioningToMenu)
            return;

        isTransitioningToMenu = true;
        ResultadoPartida.GuardarResultado(estado, totalScore);

        StartCoroutine(CargarEscenaMenuRoutine());
    }

    private IEnumerator CargarEscenaMenuRoutine()
    {
        if (delayBeforeLoadScene > 0f)
            yield return new WaitForSecondsRealtime(delayBeforeLoadScene);

        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    // EFECTOS DE SONIDO

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    private void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
            bgmSource.Stop();
    }

    // CONSULTAR ESTADO DE LA MISION

    public bool IsMissionFinished()
    {
        return isGameOver;
    }

    public int GetTotalScore()
    {
        return totalScore;
    }

    // =====================================
    // PRUEBAS TEMPORALES DE PANTALLAS
    // =====================================

    [ContextMenu("PRUEBA - YOU WIN")]
    private void TestYouWin()
    {
        Debug.Log("[PRUEBA] Activando pantalla YOU WIN y cargando menu.");
        TriggerWin();
    }

    [ContextMenu("PRUEBA - GAME OVER")]
    private void TestGameOver()
    {
        Debug.Log("[PRUEBA] Activando pantalla GAME OVER y cargando menu.");
        TriggerGameOver();
    }
}