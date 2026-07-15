using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour {
    public object SceneData;
    public static GameManager Instance;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        transform.parent = null;
        DontDestroyOnLoad(this);
    }
}
