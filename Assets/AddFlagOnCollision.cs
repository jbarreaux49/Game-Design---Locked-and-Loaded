using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddFlagOnCollision : MonoBehaviour
{
    [Header("Flag Settings")]
    [SerializeField] private string requiredFlag; 
    [SerializeField] private string flagToAdd;   

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            PlayerController playerController = other.GetComponent<PlayerController>();

            if (playerController != null)
            {
                if (playerController.GetFlag(requiredFlag))
                {
                    playerController.SetFlag(flagToAdd, true);
                    Debug.Log("Le flag " + flagToAdd + " a été ajouté au joueur.");
                }
            }
        }
    }
}
