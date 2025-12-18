using UnityEngine;

public class PersistentObjects : MonoBehaviour
{
    private static PersistentObjects instance;

    private void Awake()
    {
        if (GameObject.Find(name) != gameObject) 
        {
            Destroy(gameObject); 
            return;
        }

        DontDestroyOnLoad(gameObject); 
    }
}
