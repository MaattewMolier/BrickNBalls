using UnityEngine;

public class BrickController : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    public int scoreValue = 10;
    private int currentHealth;

    private float hitCooldown = 0.1f;
    private float lastHitTime = -1f;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball")) return;
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;
        TakeDamage(1);
    }

    void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"Brick hit! HP: {currentHealth}");
        if (currentHealth <= 0)
        {
            Debug.Log("Brick destroyed! Calling ScheduleWinCheck");
            GameManager.Instance?.AddScore(scoreValue);
            GameManager.Instance?.ScheduleWinCheck();
            Destroy(gameObject);
        }
    }
}