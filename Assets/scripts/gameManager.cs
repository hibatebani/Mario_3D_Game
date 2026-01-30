using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class gameManager : MonoBehaviour
{
    [Header("Pause UI")]
    public GameObject breakPanel;

    private bool isPaused = false;
 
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
        breakPanel.SetActive(false);
       

        currentHearts = maxHearts;

        HideHeartsUI();
        HideTimerUI();

        currentTime = startSecond;
        targetTime = 0f;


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

         if (!gameStarted)
    {
        if (Input.GetKey(KeyCode.UpArrow) || 
            Input.GetKey(KeyCode.LeftArrow) || 
            Input.GetKey(KeyCode.RightArrow))
        {
           // timerStarted = true;
            gameStarted = true;
            Debug.Log("Le jeu démarre !");
        }
        else
        {
           
            return; 
        }
    }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
    {
        if (!gameEnded)
            TogglePause();
    }

        if (isPaused) return;
        if (!cameraReady || gameEnded) return;
        currentTime -= Time.deltaTime;
        UpdateClockUI();

        if (currentTime <= targetTime)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.gameOver);
            LoseGame("Time is over !");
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
        int seconds = Mathf.CeilToInt(currentTime);
        seconds = Mathf.Max(seconds, 0);

        timerText.text = $"00:{seconds:00}";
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
         Time.timeScale = 1f;
         restartDirectly = true;
         AudioManager.instance.PlaySFX(AudioManager.instance.startGame);
        //Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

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
    

     
    public void QuitGame()
{
    Debug.Log("Quitting Game...");
    Application.Quit();

#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#endif
}
    

    void TogglePause()
{
    if (isPaused)
        ResumeGame();
    else
        PauseGame();
}

void PauseGame()
{
    isPaused = true;
    Time.timeScale = 0f;

    breakPanel.SetActive(true);
    //AudioManager.instance.PlaySFX(AudioManager.instance.startGame); 
}

public void ResumeGame()
{
    isPaused = false;
    Time.timeScale = 1f;

    breakPanel.SetActive(false);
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

/*using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class gameManager : MonoBehaviour
{  
   // public PlayerBehavior player;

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
    public float startTime = 30f; 

    private float currentTime;

    public bool cameraReady = false ;
    public bool gameStarted = false;

   // private bool timerStarted = false;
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
       // cameraReady = false;
       // timerStarted = false;

        startPanel.SetActive(true);
        LosePanel.SetActive(false);
        winPanel.SetActive(false);
        // Auto-add UI Effects
         if (startPanel.GetComponent<UIPopupEffect>() == null) startPanel.AddComponent<UIPopupEffect>(); 
         if (LosePanel.GetComponent<UIPopupEffect>() == null) LosePanel.AddComponent<UIPopupEffect>();
          if (winPanel.GetComponent<UIPopupEffect>() == null) winPanel.AddComponent<UIPopupEffect>(); 
          // Auto-Style UI 
         UIStyleManager styler = gameObject.AddComponent<UIStyleManager>(); 
         styler.ApplyStyle(startPanel); styler.ApplyStyle(LosePanel); 
         styler.ApplyStyle(winPanel);
        currentHearts = maxHearts;

        HideHeartsUI();
        HideTimerUI();

        currentTime = startTime;
        UpdateTimerUI();

        if (restartDirectly)
        {
            restartDirectly = false;

            startPanel.SetActive(false);
            ShowHeartsUI();
            ShowTimerUI();

            gameStarted = true;
           // timerStarted = true;

            AudioManager.instance.StopMusic();
            FindFirstObjectByType<CameraMenuTransition>()?.StartCameraTransition();
        }
    }

    // -------------------------------------------------------
    // UPDATE
    // -------------------------------------------------------

   void Update()
{
   
    if (!cameraReady || gameEnded) {
         Debug.Log("Update bloqué : cameraReady = " + cameraReady);
        return;}

    if (!gameStarted)
    {
        if (Input.GetKey(KeyCode.UpArrow) || 
            Input.GetKey(KeyCode.LeftArrow) || 
            Input.GetKey(KeyCode.RightArrow))
        {
           // timerStarted = true;
            gameStarted = true;
            Debug.Log("Le jeu démarre !");
        }
        else
        {
           
            return; 
        }
    }


    currentTime -= Time.deltaTime;
    UpdateTimerUI();

    if (currentTime <= 0f)
    {
        currentTime = 0f;
        AudioManager.instance.PlaySFX(AudioManager.instance.gameOver);
        LoseGame("Time's up!");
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

        FindFirstObjectByType<CameraMenuTransition>()?.StartCameraTransition();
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
            AudioManager.instance.PlaySFX(AudioManager.instance.loseLife);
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
    // TIMER UI
    // -------------------------------------------------------

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(currentTime);
         seconds = Mathf.Max(seconds, 0);

        timerText.text = $"00:{seconds:00}";
       // timerText.text = seconds.ToString("00");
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
    
    public void QuitGame()
{
    Debug.Log("Quitting Game...");
    Application.Quit();

#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#endif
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

    IEnumerator ReturnToMenuAfterWin()
    {
        yield return new WaitForSecondsRealtime(6f);

        Time.timeScale = 1f;

        AudioManager.instance.PlayMusic(
            AudioManager.instance.beforeStart
        );

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
*/