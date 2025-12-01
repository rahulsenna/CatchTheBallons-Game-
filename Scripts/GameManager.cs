using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Score Tracking")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int score = 0;
    [SerializeField] private int pointsPerCollectible = 10;

    private void Awake()
    {
        // Singleton pattern [web:72][web:74]
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
        Debug.Log($"Score: {score}");
    }

    public void CollectibleCollected()
    {
        AddScore(pointsPerCollectible);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    public int GetScore()
    {
        return score;
    }

    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }
}
