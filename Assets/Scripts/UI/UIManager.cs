using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI ballsText;

    [Header("End Popup")]
    public GameObject endPopup;
    public TextMeshProUGUI endTitleText;
    public TextMeshProUGUI endScoreText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (endPopup != null) endPopup.SetActive(false);
        UpdateScore(0);
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    public void UpdateBalls(int balls)
    {
        if (ballsText != null) ballsText.text = $"Balls: {balls}";
    }

    public void ShowEndPopup(int score, string reason)
    {
        if (endPopup != null) endPopup.SetActive(true);

        if (endTitleText != null)
            endTitleText.text = reason == "win" ? "You Win!" : "Game Over!";
        if (endScoreText != null)
            endScoreText.text = $"Score: {score}";
    }

    // Called by RestartButton OnClick in Inspector
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Called by MenuButton OnClick in Inspector
    public void GoToMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}