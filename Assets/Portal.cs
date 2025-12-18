using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System;

public class Portal : MonoBehaviour {
    [SerializeField] private string sceneToLoad = null;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private DestinationIdentifier destinationPortal;

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D other) {
        Debug.Log("A");
        if (!isTransitioning && other.gameObject.name == "Player") {
            StartCoroutine(SwitchScene(other.GetComponent<PlayerController>()));
        }
    }

    private IEnumerator SwitchScene(PlayerController player) {
        player.SetMovementEnabled(false); 
        isTransitioning = true;
        DontDestroyOnLoad(gameObject);

        yield return SceneManager.LoadSceneAsync(sceneToLoad);

        var destPortal = FindObjectsOfType<Portal>().FirstOrDefault(x => x != this && x.destinationPortal == this.destinationPortal);
        if (destPortal != null) {
            player.StopMovement();
            player.transform.position = destPortal.SpawnPoint.position;
        }



        isTransitioning = false;
        player.SetMovementEnabled(true); 
        Destroy(gameObject); 
    }

    public Transform SpawnPoint => spawnPoint;
}

public enum DestinationIdentifier { A, B, C, D, E }
