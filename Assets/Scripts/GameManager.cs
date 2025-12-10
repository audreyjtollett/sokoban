using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int currentLevelIndex = 0;
    private string[] levels = { "Level1", "Level2", "Level3" };

    void Awake()
    {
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

    public void StartGame()
    {
        currentLevelIndex = 0;
        SceneManager.LoadScene(levels[currentLevelIndex]);
    }

    public void LoadNextLevel()
    {
        Debug.Log("DEBUGGING YYA");
        currentLevelIndex++;

        if (currentLevelIndex >= levels.Length)
        {
            // All levels complete → go to win screen
            SceneManager.LoadScene("WinScreen");
        }
        else
        {
            SceneManager.LoadScene(levels[currentLevelIndex]);
        }
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
