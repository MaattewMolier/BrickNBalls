using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;       // Paddle horizontal speed
    public float xLimit = 7.5f;         // How far paddle can move left/right

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get horizontal input (A/D keys or Left/Right arrows)
        float input = Input.GetAxisRaw("Horizontal");
        Vector2 newPos = rb.position + Vector2.right * input * moveSpeed * Time.deltaTime;

        // Clamp position within bounds
        newPos.x = Mathf.Clamp(newPos.x, -xLimit, xLimit);
        rb.MovePosition(newPos);
    }
}