using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = null;   // Nom de la scène à charger

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Vérifie que c'est bien le joueur qui entre en collision avec le téléporteur
        if (other.CompareTag("Player"))
        {
            // Charge la nouvelle scène
            StartCoroutine(LoadNewScene());
        }
    }

    private IEnumerator LoadNewScene()
    {
        // Charge la nouvelle scène de manière asynchrone
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);

        // Attente que la scène soit complètement chargée
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
