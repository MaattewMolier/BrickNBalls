using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int score = 0;
    private bool gameEnded = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int points)
    {
        if (gameEnded) return;
        score += points;
        UIManager.Instance?.UpdateScore(score);
    }

    // Called by each dying brick — checks if it was the last one
    public void ScheduleWinCheck()
    {
        if (gameEnded) return;
        Invoke(nameof(CheckWin), 0.1f);
    }

    void CheckWin()
    {
        if (gameEnded) return;
        int remaining = FindObjectsByType<BrickController>(FindObjectsSortMode.None).Length;
        Debug.Log($"CheckWin: {remaining} bricks remaining");
        if (remaining == 0)
            CheckGameOver("win");
    }

    public void CheckGameOver(string reason)
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log($"CheckGameOver: {reason}");
        StartCoroutine(ShowEndWithDelay(reason));
    }

    IEnumerator ShowEndWithDelay(string reason)
    {
        yield return new WaitForSeconds(0.3f);
        UIManager.Instance?.ShowEndPopup(score, reason);
    }

    public bool IsGameEnded() => gameEnded;
    public int GetScore() => score;
}