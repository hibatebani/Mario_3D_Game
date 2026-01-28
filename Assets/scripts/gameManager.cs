using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class gameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI timerText;
    public GameObject LosePanel;
    public GameObject winPanel;

    [Header("Start UI")]
    public GameObject startPanel;

    [Header("Player Stats")]
    public int maxHearts = 3;
    private int currentHearts;

    [Header("Hearts UI")]
    public Image heart1;
    public Image heart2;
    public Image heart3;

    [Header("Time Settings")]
    public int startHour = 7;
    public int startMinute = 59;
    public int startSecond = 30;

    private float currentTime;
    private float targetTime;

    public bool cameraReady = false;
    public bool gameStarted = false;

    private bool timerStarted = false;
    private bool gameEnded = false;
    public static bool restartDirectly = false;

    private float lastHitTime = -1f;
    public float damageCooldown = 1f;

    // -------------------------------------------------------
    // START
    // -------------------------------------------------------

    void Start()
    {
        Time.timeScale = 1f;

        gameStarted = false;
        gameEnded = false;
        cameraReady = false;
        timerStarted = false;

        startPanel.SetActive(true);
        LosePanel.SetActive(false);
        winPanel.SetActive(false);

        // Auto-add UI Effects
        if (startPanel.GetComponent<UIPopupEffect>() == null) startPanel.AddComponent<UIPopupEffect>();
        if (LosePanel.GetComponent<UIPopupEffect>() == null) LosePanel.AddComponent<UIPopupEffect>();
        if (winPanel.GetComponent<UIPopupEffect>() == null) winPanel.AddComponent<UIPopupEffect>();

        // Auto-Style UI (New)
        UIStyleManager styler = gameObject.AddComponent<UIStyleManager>();
        styler.ApplyStyle(startPanel);
        styler.ApplyStyle(LosePanel);
        styler.ApplyStyle(winPanel);

        currentHearts = maxHearts;

        HideHeartsUI();
        HideTimerUI();

        currentTime = startHour * 3600 + startMinute * 60 + startSecond;
        targetTime = 8 * 3600;

        UpdateClockUI();

         // auto start after the cklick of restart button 
    if (restartDirectly)
    {
        restartDirectly = false;

        startPanel.SetActive(false);
        ShowHeartsUI();
        ShowTimerUI();

        gameStarted = true;
        timerStarted = true;

        AudioManager.instance.StopMusic();

        FindFirstObjectByType<CameraMenuTransition>()?.StartCameraTransition();
    }
    }

    // -------------------------------------------------------
    // UPDATE
    // -------------------------------------------------------

    void Update()
    {
        if (!cameraReady || gameEnded) return;

        if (!timerStarted)
        {
            if (Keyboard.current != null &&
               (Keyboard.current.wKey.isPressed ||
                Keyboard.current.aKey.isPressed ||
                Keyboard.current.dKey.isPressed))
            {
                timerStarted = true;
                gameStarted = true;
            }
            return;
        }

        currentTime += Time.deltaTime;
        UpdateClockUI();

        if (currentTime >= targetTime)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.gameOver);
            LoseGame("You are late for class!");
        }
    }

    // -------------------------------------------------------
    // START BUTTON
    // -------------------------------------------------------

    public void OnStartButtonClick()
    {
        AudioManager.instance.StopMusic();
        AudioManager.instance.PlaySFX(AudioManager.instance.startGame);

        startPanel.SetActive(false);
        ShowHeartsUI();
        ShowTimerUI();

        //FindFirstObjectByType<CameraMenuTransition>()?.StartCameraTransition();
          CameraMenuTransition cam =
        FindFirstObjectByType<CameraMenuTransition>();

    if (cam != null)
        cam.StartCameraTransition();
    }

    // -------------------------------------------------------
    // DAMAGE & HEARTS
    // -------------------------------------------------------

    public void TakeDamage()
    {
        if (gameEnded) return;
        if (Time.time - lastHitTime < damageCooldown) return;

        lastHitTime = Time.time;
        currentHearts--;
        UpdateHeartsUI();

        if (currentHearts > 0)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.loseLife);
        }
        else
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.gameOver);
            LoseGame("You lost all hearts!");
        }
    }

    void UpdateHeartsUI()
    {
        heart1.enabled = currentHearts >= 1;
        heart2.enabled = currentHearts >= 2;
        heart3.enabled = currentHearts >= 3;
    }

    // -------------------------------------------------------
    // CLOCK
    // -------------------------------------------------------

    void UpdateClockUI()
    {
        int hours = Mathf.FloorToInt(currentTime / 3600);
        int minutes = Mathf.FloorToInt((currentTime % 3600) / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        timerText.text = $"{hours:00}:{minutes:00}:{seconds:00}";
    }

    // -------------------------------------------------------
    // WIN / LOSE
    // -------------------------------------------------------

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        gameStarted = false;

        AudioManager.instance.PlaySFX(AudioManager.instance.win);

        winPanel.SetActive(true);
        Time.timeScale = 0f;

        StartCoroutine(ReturnToMenuAfterWin());
    }

    public void LoseGame(string message)
    {
        if (gameEnded) return;

        gameEnded = true;
        gameStarted = false;

        LosePanel.SetActive(true);

        TextMeshProUGUI text =
            LosePanel.GetComponentInChildren<TextMeshProUGUI>();

        if (text != null)
            text.text = message;

        Time.timeScale = 0f;
    }

    // -------------------------------------------------------
    // MENU / RESTART
    // -------------------------------------------------------

    public void RestartFromLose()
    {
         restartDirectly = true;
         AudioManager.instance.PlaySFX(AudioManager.instance.startGame);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }

    // -------------------------------------------------------
    // EXIT
    // -------------------------------------------------------
    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;

        AudioManager.instance.PlayMusic(
            AudioManager.instance.beforeStart
        );

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator ReturnToMenuAfterWin()
    {
        yield return new WaitForSecondsRealtime(6f);

        Time.timeScale = 1f;

        AudioManager.instance.PlayMusic(
            AudioManager.instance.beforeStart
        );

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // -------------------------------------------------------
    // UI HELPERS
    // -------------------------------------------------------

    void HideHeartsUI()
    {
        heart1.enabled = false;
        heart2.enabled = false;
        heart3.enabled = false;
    }

    void ShowHeartsUI()
    {
        UpdateHeartsUI();
    }

    void HideTimerUI()
    {
        if (timerText != null)
            timerText.gameObject.SetActive(false);
    }

    void ShowTimerUI()
    {
        if (timerText != null)
            timerText.gameObject.SetActive(true);
    }
}

/*
=======================================
old version , before sound effect 
========================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
public class gameManager : MonoBehaviour
{
    [Header("UI References")]
   // public TextMeshProUGUI heartsText;
    public TextMeshProUGUI timerText;
    public GameObject LosePanel;
    public GameObject winPanel;

    [Header("Player Stats")]
    public int maxHearts = 3;
    private int currentHearts;

    [Header("Time Settings")]
    public int startHour = 7;
    public int startMinute = 59;
    public int startSecond = 30;

 [Header("Hearts UI")]
    public Image heart1;
    public Image heart2;
    public Image heart3;

    //private int hearts = 3; 
    private float currentTime; 
    private float targetTime;  // 8:00:00 in seconds
     public bool cameraReady = false;
    private bool gameEnded = false;
    public bool gameStarted = false;
    private bool timerStarted = false;
    private float lastHitTime = -1f;
     public float damageCooldown = 1f;


    [Header("Start UI")]
public GameObject startPanel;


void Start()
{
    Time.timeScale = 1f;

    gameStarted = false;
    gameEnded = false;
    cameraReady = false;

    startPanel.SetActive(true);
    LosePanel.SetActive(false);
    winPanel.SetActive(false);

    currentHearts = maxHearts;
    HideHeartsUI();   // hearts hidden at menu
    HideTimerUI();

    currentTime = startHour * 3600 + startMinute * 60 + startSecond;
    targetTime = 8 * 3600;
    UpdateClockUI();
}



public void OnStartButtonClick()
{
    startPanel.SetActive(false);
    ShowHeartsUI();
    ShowTimerUI();

    CameraMenuTransition cam =
        FindFirstObjectByType<CameraMenuTransition>();

    if (cam != null)
        cam.StartCameraTransition();
}


void Update()
{
    if (!cameraReady || gameEnded) return;
//Keyboard.current.aKey.isPressed
    if (!timerStarted)
    {
       if (Keyboard.current != null &&
   (Keyboard.current.wKey.isPressed||
    Keyboard.current.aKey.isPressed ||
    Keyboard.current.dKey.isPressed))
{
    timerStarted = true;
    gameStarted = true;
}

        return;
    }

    currentTime += Time.deltaTime;
    UpdateClockUI();

    if (currentTime >= targetTime)
    {
        LoseGame("You are late for class!");
    }
}

    // -------------------------------------------------------
    // HEART SYSTEM
    // -------------------------------------------------------
   
    public void TakeDamage()
{
    if (gameEnded) return;
    if (Time.time - lastHitTime < damageCooldown) return;

    lastHitTime = Time.time;

    currentHearts--;
    UpdateHeartsUI();

    if (currentHearts <= 0)
        LoseGame("You lost all hearts!");
}

    void UpdateHeartsUI()
    {
        switch (currentHearts)
        {
            case 3:
                heart1.enabled = true;
                heart2.enabled = true;
                heart3.enabled = true;
                break;

            case 2:
                heart1.enabled = true;
                heart2.enabled = true;
                heart3.enabled = false;
                break;

            case 1:
                heart1.enabled = true;
                heart2.enabled = false;
                heart3.enabled = false;
                break;

            case 0:
                heart1.enabled = false;
                heart2.enabled = false;
                heart3.enabled = false;
                break;
        }
    }

    // -------------------------------------------------------
    // CLOCK SYSTEM
    // -------------------------------------------------------
    void UpdateClockUI()
    {
        int hours = Mathf.FloorToInt(currentTime / 3600);
        int minutes = Mathf.FloorToInt((currentTime % 3600) / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        timerText.text = $"{hours:00}:{minutes:00}:{seconds:00}";
    }

    // -------------------------------------------------------
    // WIN / LOSE
    // -------------------------------------------------------
    public void WinGame()
{
    if (gameEnded) return;

    gameEnded = true;
    gameStarted = false;
    startPanel.SetActive(false);
    winPanel.SetActive(true);
    Time.timeScale = 0f;
   StartCoroutine(ReturnToMenuAfterWin());
   RestartGame();
}


    public void LoseGame(string message)
    {
        gameEnded = true;
        startPanel.SetActive(false);
         Time.timeScale = 0f;
        LosePanel.SetActive(true);

        // If the GameOver panel has a TMP text attached
        TextMeshProUGUI text = LosePanel.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null)
            text.text = message;

           // Time.timeScale = 0f;

    }

public void RestartGame()
{
    Time.timeScale = 1f;
    UnityEngine.SceneManagement.SceneManager
        .LoadScene(UnityEngine.SceneManagement.SceneManager
        .GetActiveScene().buildIndex);
          HideHeartsUI();
          HideTimerUI();
}

void HideHeartsUI()
{
    heart1.enabled = false;
    heart2.enabled = false;
    heart3.enabled = false;
}

void ShowHeartsUI()
{
    UpdateHeartsUI();
}

private IEnumerator ReturnToMenuAfterWin()
{
    yield return new WaitForSecondsRealtime(10f);

    Time.timeScale = 1f;

    winPanel.SetActive(false);
   // startPanel.SetActive(true);

    cameraReady = false;
    gameEnded = true ;

    HideHeartsUI();
    HideTimerUI();
}

void HideTimerUI()
{
    if (timerText != null)
        timerText.gameObject.SetActive(false);
}

void ShowTimerUI()
{
    if (timerText != null)
        timerText.gameObject.SetActive(true);
}

}*/