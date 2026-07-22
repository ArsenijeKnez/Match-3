using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour, IGameObserver
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public Button resetButton;
    public static UIManager Instance;
    public GridManager gridManager;
    public GameObject gameOver;

    private int score = 0;
    private float timer;
    private bool timerRunning = false;

    public TextMeshProUGUI movesText;


    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        resetButton.onClick.AddListener(OnResetButtonClicked);
        StartTimer();
        gridManager.RegisterObserver(this);
        gameOver.SetActive(false);
    }

    void Update()
    {
        if (timerRunning)
        {
            timer += Time.deltaTime;
            UpdateTimerText();
        }
    }

    public void OnGemDestroyed(int points)
    {
        score += points;
        UpdateScore(score);
    }
    public void OnGameOver(bool state)
    {
        if (state) StopTimer();
        else StartTimer();
        gameOver.SetActive(state);
    }

    public void OnMovesChange(int moves)
    {
        movesText.text = "Moves: " + moves;
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }


    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
    }

    public void StartTimer()
    {
        timer = 0;
        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    void OnResetButtonClicked()
    {
        timer = 0;
        score = 0;
        gameOver.SetActive(false);
        UpdateScore(score);
        gridManager.ResetGrid();
        UpdateTimerText();
    }
}
