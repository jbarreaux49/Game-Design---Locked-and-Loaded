using UnityEngine;

public class Debugger : MonoBehaviour
{
    private void Start()
    {
#if (UNITY_EDITOR || DEBUG)
        gameObject.SetActive(true);
#else
        gameObject.SetActive(false);
#endif
    }
}