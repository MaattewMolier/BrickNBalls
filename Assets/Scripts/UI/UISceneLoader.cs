using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UISceneLoader : MonoBehaviour
{
    void Awake()
    {
        Debug.Log("UISceneLoader: Awake called");

        if (!SceneManager.GetSceneByName("UIScene").isLoaded)
            StartCoroutine(LoadUIScene());
        else
            Debug.Log("UIScene already loaded");
    }

    IEnumerator LoadUIScene()
    {
        Debug.Log("UISceneLoader: Starting to load UIScene...");

        AsyncOperation op = SceneManager.LoadSceneAsync("UIScene", LoadSceneMode.Additive);
        while (!op.isDone)
            yield return null;

        Debug.Log($"UISceneLoader: UIScene loaded! UIManager.Instance = {UIManager.Instance}");
    }
}