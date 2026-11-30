using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int GlobalCounter { get; set; }

    public void Awake()
    {
        if (Instance!=null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void IncrementCounter()
    {
        GlobalCounter++;
        Debug.Log($"Contador global: {GlobalCounter}");
    }
    
}
