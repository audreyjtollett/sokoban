using UnityEngine;
using System.Collections;

public class GoalManager : MonoBehaviour
{
    private GameObject[] goals;
    private GameObject[] boxes;
    public GameObject winIcon;
    private GameManager gameManager;

    private bool levelCompleted = false;

    // 🔹 THIS IS SOLUTION 2 — place it here
    void OnEnable()
    {
        levelCompleted = false;  
    }

    void Start()
    {
        gameManager = GameManager.Instance;
        goals = GameObject.FindGameObjectsWithTag("Goal");
        boxes = GameObject.FindGameObjectsWithTag("Box");

        Box.OnAnyBoxMoved += CheckWinCondition;
    }

    void OnDestroy()
    {
        Box.OnAnyBoxMoved -= CheckWinCondition;
    }

    void CheckWinCondition()
    {
        if (levelCompleted) return;

        foreach (var goal in goals)
        {
            bool boxOnGoal = false;

            foreach (var box in boxes)
            {
                if (Vector2.Distance(goal.transform.position, box.transform.position) < 0.1f)
                {
                    boxOnGoal = true;
                    break;
                }
            }

            if (!boxOnGoal)
                return;
        }

        levelCompleted = true;
        Debug.Log("Level Complete!");
        OnLevelCompleted();
    }

    void OnLevelCompleted()
    {
        Debug.Log("You Win!");
        Instantiate(winIcon, new Vector3(0, 0, -1), Quaternion.identity);
        StartCoroutine(LoadSceneAfterDelay());
    }

    IEnumerator LoadSceneAfterDelay()
    {
        Debug.Log("Loading next scene...");
        yield return new WaitForSeconds(2);
        gameManager.LoadNextLevel();
    }
}
