using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteChanger : MonoBehaviour
{
    [Header("Sprites Settings")]
    public List<Sprite> spriteList;
    private SpriteRenderer spriteRenderer;
    private int currentSpriteIndex = 0;

    [Header("Flag Settings")]
    public PlayerController playerController;
    public string flagToCheck;

    [Header("Interaction Settings")]
    public bool requireInteraction = true;
    public bool disableIf; 
    public bool deactivateTeleportation; 
    public GameObject teleportationObject; 
    public bool disableNPCIfFlagPresent;
    private bool isPlayerInRange = false;
    private bool hasSpriteChanged = false;

    private NPC npcScript;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerController = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        npcScript = GetComponent<NPC>();

        if (playerController != null && playerController.GetFlag(flagToCheck))
        {
            hasSpriteChanged = true;
        }

        if (hasSpriteChanged && spriteList.Count > 0)
        {
            spriteRenderer.sprite = spriteList[spriteList.Count - 1];
            if (teleportationObject != null)
            {
                teleportationObject.SetActive(false);
            }
            if (disableNPCIfFlagPresent && npcScript != null)
            {
                npcScript.enabled = false;
                Debug.Log("Script NPC désactivé dès le départ car le flag est actif !");
            }
        }
        else if (spriteList.Count > 0)
        {
            spriteRenderer.sprite = spriteList[0];
        }
    }

    private void Update()
    {
        if (!isPlayerInRange || playerController == null || string.IsNullOrEmpty(flagToCheck))
            return;

        if (!playerController.GetFlag(flagToCheck))
            return;

        if (requireInteraction)
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                ChangeSprite();
            }
        }
        else
        {
            ChangeSprite();
        }
    }

    private void ChangeSprite()
    {
        if (disableIf)
        {
            gameObject.SetActive(false);
            Debug.Log("Objet désactivé car le flag est actif !");
            return;
        }

        if (teleportationObject != null)
        {
            teleportationObject.SetActive(false);
            Debug.Log("Objet de téléportation désactivé !");
        }

        if (disableNPCIfFlagPresent && npcScript != null && playerController.GetFlag(flagToCheck))
        {
            npcScript.enabled = false;
            Debug.Log("Script NPC désactivé car le flag est présent !");
        }

        if (currentSpriteIndex < spriteList.Count - 1)
        {
            currentSpriteIndex++;
            spriteRenderer.sprite = spriteList[currentSpriteIndex];
            hasSpriteChanged = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
