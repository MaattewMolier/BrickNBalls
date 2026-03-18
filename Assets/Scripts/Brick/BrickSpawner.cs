using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
    public static BrickSpawner Instance;

    [Header("Brick Prefab")]
    public GameObject brickPrefab;

    [Header("Grid Settings")]
    public int columns = 7;
    public int rows = 3;
    public float spacingX = 1.4f;
    public float spacingY = 0.9f;
    public Vector2 startPosition = new Vector2(-4.5f, 2f);

    // Flag to confirm bricks were spawned — prevents false win on scene load
    public bool GameStarted { get; private set; } = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SpawnBricks();
    }

    void SpawnBricks()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float x = startPosition.x + col * spacingX;
                float y = startPosition.y - row * spacingY;
                Instantiate(brickPrefab, new Vector3(x, y, 0f), Quaternion.identity);
            }
        }

        GameStarted = true;
        Debug.Log($"Spawned {rows * columns} bricks.");
    }

    // Keep this for compatibility but it's no longer the main win check
    public void CheckAllBricksDestroyed()
    {
        BrickController[] remaining = FindObjectsByType<BrickController>(FindObjectsSortMode.None);
        Debug.Log($"Remaining bricks: {remaining.Length}");
    }
}