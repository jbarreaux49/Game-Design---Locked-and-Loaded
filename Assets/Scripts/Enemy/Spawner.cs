using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemy; 
    public float respawnDelay = 3f;

    private GameObject currentEnemy;

    private void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (currentEnemy == null) 
        {
            currentEnemy = Instantiate(enemy, transform.position, Quaternion.identity);
            StartCoroutine(WatchForDestruction(currentEnemy)); 
        }
    }

    private IEnumerator WatchForDestruction(GameObject enemyInstance)
    {
        while (enemyInstance != null)
        {
            yield return null;
        }

        yield return new WaitForSeconds(respawnDelay);
        
        SpawnEnemy();
    }
}
