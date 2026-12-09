using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance;
    public GameObject player;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        Instance = this;

        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }
}
