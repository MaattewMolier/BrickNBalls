using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball Settings")]
    public GameObject ballPrefab;
    public int maxBalls = 5;
    public float launchSpeed = 8f;

    [Header("Launch Point")]
    public Transform launchPoint;

    private int ballsRemaining;
    private GameObject activeBall;
    private bool loseTriggered = false;

    void Start()
    {
        ballsRemaining = maxBalls;
        UIManager.Instance?.UpdateBalls(ballsRemaining);
    }

    void Update()
    {
        // Trigger lose only if game not already ended (e.g. by win)
        if (!loseTriggered && activeBall == null && ballsRemaining <= 0)
        {
            if (!GameManager.Instance.IsGameEnded())
            {
                loseTriggered = true;
                GameManager.Instance?.CheckGameOver("lose");
            }
            return;
        }

        if (activeBall == null && ballsRemaining > 0)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                LaunchBall();
        }
    }

    void LaunchBall()
    {
        Vector3 spawnPos = launchPoint != null
            ? launchPoint.position
            : transform.position + Vector3.up * 0.5f;

        activeBall = Instantiate(ballPrefab, spawnPos, Quaternion.identity);

        Rigidbody2D rb = activeBall.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 direction = new Vector2(Random.Range(-0.5f, 0.5f), 1f).normalized;
            rb.linearVelocity = direction * launchSpeed;
        }

        ballsRemaining--;
        UIManager.Instance?.UpdateBalls(ballsRemaining);
        Debug.Log($"Ball launched! Balls remaining: {ballsRemaining}");
    }

    public int GetBallsRemaining() => ballsRemaining;
}