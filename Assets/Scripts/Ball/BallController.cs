using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Speed Settings")]
    public float minSpeed = 6f;
    public float maxSpeed = 15f;

    [Header("Stuck Prevention")]
    public float minVerticalRatio = 0.2f;  // Minimum vertical component of velocity
    public float stuckCheckInterval = 2f;   // How often to check if ball is stuck
    public float stuckThreshold = 0.5f;     // How far ball must travel to not be "stuck"

    private Rigidbody2D rb;
    private float destroyY;
    private float nextStuckCheck;
    private Vector2 lastPosition;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        Camera cam = Camera.main;
        destroyY = cam != null ? cam.transform.position.y - cam.orthographicSize - 1f : -10f;
    }

    void Start()
    {
        nextStuckCheck = Time.time + stuckCheckInterval;
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        ClampSpeed();
        PreventHorizontalStuck();
    }

    // Keeps ball speed within bounds
    void ClampSpeed()
    {
        if (rb == null) return;
        float speed = rb.linearVelocity.magnitude;
        if (speed < minSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * minSpeed;
        else if (speed > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

    // If ball moves too horizontally, nudge it vertically
    void PreventHorizontalStuck()
    {
        if (rb == null) return;

        Vector2 vel = rb.linearVelocity;
        float speed = vel.magnitude;

        // Check if vertical component is too small
        float verticalRatio = Mathf.Abs(vel.y) / speed;
        if (verticalRatio < minVerticalRatio)
        {
            // Add vertical nudge while preserving speed
            float nudge = minVerticalRatio * speed;
            vel.y = vel.y >= 0 ? nudge : -nudge;
            rb.linearVelocity = vel.normalized * speed;
        }
    }

    void Update()
    {
        // Periodically check if ball is genuinely stuck in one spot
        if (Time.time >= nextStuckCheck)
        {
            float distanceMoved = Vector2.Distance(transform.position, lastPosition);

            if (distanceMoved < stuckThreshold)
            {
                // Ball barely moved — kick it in a new direction
                Debug.Log("Ball stuck! Applying random kick.");
                Vector2 randomDir = new Vector2(Random.Range(-0.5f, 0.5f), 1f).normalized;
                rb.linearVelocity = randomDir * minSpeed;
            }

            lastPosition = transform.position;
            nextStuckCheck = Time.time + stuckCheckInterval;
        }

        // Destroy when ball falls below screen
        if (transform.position.y < destroyY)
            Destroy(gameObject);
    }
}