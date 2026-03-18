using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button playButton;
    public Button quitButton;

    void Start()
    {
        // Assign button listeners
        playButton?.onClick.AddListener(StartGame);
        quitButton?.onClick.AddListener(QuitGame);
    }

    // Load GameScene and UIScene additively
    void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // Quit the application
    void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }
}