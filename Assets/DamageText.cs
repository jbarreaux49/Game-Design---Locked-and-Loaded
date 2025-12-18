using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    public float floatSpeed = 1f; 
    public float fadeDuration = 1f; 
    private TextMeshPro textMesh;
    private float startTime;

    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        startTime = Time.time;
    }

    void Update()
    {
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        float elapsed = Time.time - startTime;
        if (elapsed >= fadeDuration)
        {
            Destroy(gameObject);
        }
        else
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, alpha);
        }
    }
}
