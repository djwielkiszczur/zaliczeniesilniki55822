using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public LevelSequence LevelSequence;
    private int CurrentLevelIndex = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if(LevelSequence == null)
        {
            Debug.LogError("No level sequence loaded");
        }
    }

    private void Start()
    {
        CurrentLevelIndex = LevelSequence.IndexOf(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        int nextLevel = CurrentLevelIndex + 1;
        if (nextLevel < LevelSequence.levels.Count)
        {
            CurrentLevelIndex++;
            LoadLevel(CurrentLevelIndex);
        }
        else
        {
            Debug.LogWarning("No more levels");
        }
    }

    public void LoadLevel(int index)
    {
        SceneManager.LoadScene(LevelSequence.levels[index], LoadSceneMode.Single);
    }

    public void ReloadCurrentLevel()
    {
        LoadLevel(CurrentLevelIndex);
    }
}
