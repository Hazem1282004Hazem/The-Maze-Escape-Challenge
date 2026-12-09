using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MazeGameManager : MonoBehaviour
    {
    public static MazeGameManager Instance;

    [Header("Game Settings")]
    public float timeRemaining = 120f;
    public int totalKeys = 3;
    private int collectedKeys = 0;
    private bool isGameOver = true; // تبدأ متوقفة لحد ما يدوس Start
    private bool isPaused = false;

    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject pausePanel;
    public GameObject endPanel;

    [Header("UI Texts")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI keysText;
    public TextMeshProUGUI statusText;

    [Header("Scene Objects")]
    public GameObject exitDoor;
    public GameObject puzzleDoor;

    [Header("Audio Clips")]
    public AudioSource sfxSource;
    public AudioClip keySound;
    public AudioClip doorSound;
    public AudioClip trapSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    private Vector3 currentRespawnPoint;

    void Awake()
        {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        }

    void Start()
        {
        Time.timeScale = 0f; // إيقاف الوقت والحركة في البداية
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (startPanel != null) startPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);
        UpdateKeysUI();
        }

    void Update()
        {
        if (isGameOver) return;

        // فتح أو غلق شاشة الإيقاف المؤقت بزرار P أو Esc
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
            {
            if (isPaused) ResumeGame();
            else PauseGame();
            }

        if (isPaused) return;

        if (timeRemaining > 0)
            {
            timeRemaining -= Time.deltaTime;
            int seconds = Mathf.CeilToInt(timeRemaining);
            if (timerText != null)
                {
                timerText.text = "Time: " + seconds;

                // تحويل لون الوقت للأحمر في آخر 20 ثانية لزيادة التوتر
                if (timeRemaining <= 20f)
                    {
                    timerText.color = Color.red;
                    }
                }
            }
        else
            {
            timeRemaining = 0;
            PlaySound(loseSound);
            EndGame("TIME'S UP! GAME OVER", Color.red);
            }
        }

    // دالة زرار البداية
    public void StartGame()
        {
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (startPanel != null) startPanel.SetActive(false);
        }

    // دالة إيقاف اللعبة مؤقتاً
    public void PauseGame()
        {
        isPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pausePanel != null) pausePanel.SetActive(true);
        }

    // دالة زرار استكمال اللعب (Resume)
    public void ResumeGame()
        {
        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        }

    public void SetRespawnPoint(Vector3 newPos)
        {
        currentRespawnPoint = newPos;
        }

    public Vector3 GetRespawnPoint()
        {
        return currentRespawnPoint;
        }

    public void CollectKey()
        {
        if (isGameOver) return;

        collectedKeys++;
        UpdateKeysUI();
        PlaySound(keySound);

        if (collectedKeys >= totalKeys && exitDoor != null)
            {
            // فتح الباب كمنطقة عبور للفوز وتغيير لونه للسماوي
            Collider doorCol = exitDoor.GetComponent<Collider>();
            if (doorCol != null) doorCol.isTrigger = true;

            Renderer doorRend = exitDoor.GetComponent<Renderer>();
            if (doorRend != null) doorRend.material.color = Color.cyan;
            }
        }

    public void OpenPuzzleDoor()
        {
        if (puzzleDoor != null && puzzleDoor.activeSelf)
            {
            puzzleDoor.SetActive(false);
            PlaySound(doorSound);
            }
        }

    public void PlayTrapSound()
        {
        PlaySound(trapSound);
        }

    public void WinGame()
        {
        if (isGameOver) return;
        PlaySound(winSound);
        EndGame("YOU ESCAPED! YOU WIN!", Color.green);
        }

    private void PlaySound(AudioClip clip)
        {
        if (sfxSource != null && clip != null)
            {
            sfxSource.PlayOneShot(clip);
            }
        }

    private void UpdateKeysUI()
        {
        if (keysText != null) keysText.text = "Keys: " + collectedKeys + " / " + totalKeys;
        }

    private void EndGame(string message, Color textColor)
        {
        isGameOver = true;
        isPaused = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(true);
        if (statusText != null)
            {
            statusText.text = message;
            statusText.color = textColor;
            }
        }

    // دالة زرار إعادة اللعب
    public void RestartLevel()
        {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    // دالة زرار الخروج
    public void QuitGame()
        {
        Debug.Log("Game Exited!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }