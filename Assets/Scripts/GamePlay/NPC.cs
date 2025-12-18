using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using dialogManager;
using Unity.VisualScripting;
using Unity.Mathematics;
using static UnityEngine.GraphicsBuffer;
using UnityEditor;
using TMPro;


public class NPC : MonoBehaviour
{
    [SerializeField] private DialogManager dialogueManager;
    [SerializeField] private List<DialogueEntry> dialogueLines;


    public PlayerController playerController;
    private bool isPlayerInRange = false;
    public bool requireInteraction = true;
    private bool isDialogueActive = false;
    private bool canInteract = true;


    [Header("ExperienceSystem")]
    [SerializeField] private int xp;


    [Header("Item Settings")]
    [SerializeField] private ItemBase requiredItem;
    [SerializeField] private string flagToSet;
    [SerializeField] private string requiredFlag;


    [Header("Verif Tag")]
    [SerializeField] private string nameTag;
    [SerializeField] private string checkFlagTag;
    [SerializeField] private string addFlag;




    private void Start()
    {
        playerController = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        dialogueManager = FindObjectOfType<DialogManager>();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MenuController menu = playerController.GetMenuController();
            if(!menu.IsKeyAlreadyExisting("X", "Interact"))
                menu.AddKeybind("X", "Interact");
    
            isPlayerInRange = true;

            CheckForItem();
            CheckForCondition();

            if (!requireInteraction && !isDialogueActive && canInteract)
            {
                StartDialogue();
            }
            if (requireInteraction && !isDialogueActive && canInteract && this.tag == "Interactible")
            {
                List<DialogueEntry> list = new List<DialogueEntry>();
                list.Add(new DialogueEntry("Press X to Enter Shopmenu"));
                dialogueManager.StartDialogue(list);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            dialogueManager.EndDialogue();

            //RemoveFlag();

            MenuController menu = playerController.GetMenuController();
            menu.ClearKeybinds();
            menu.AddDefaultKeybinds();
        }
    }


    private void Update()
    {
        if (requireInteraction && isPlayerInRange && !isDialogueActive && canInteract && Input.GetKeyDown(KeyCode.X))
        {
            StartDialogue();
        }


        if (isDialogueActive && !dialogueManager.IsActive())
        {
            isDialogueActive = false;
            StartCoroutine(ResetDialogueCooldown());


            if (playerController != null)
            {
                playerController.SetMovementEnabled(true);
            }
        }
    }


    private void StartDialogue()
    {
        if (isDialogueActive || !canInteract) return;


        isDialogueActive = true;
        canInteract = false;


        if (playerController != null)
        {
            OrientPlayerTowardsNPC();
            if (this.tag != "Interactible")
                playerController.SetMovementEnabled(false);
        }


        dialogueManager.StartDialogue(dialogueLines);
    }


    private IEnumerator ResetDialogueCooldown()
    {
        yield return new WaitForSeconds(0.2f);
        canInteract = true;
    }


    private void OrientPlayerTowardsNPC()
    {
        if (playerController == null) return;


        Vector2 direction = (transform.position - playerController.transform.position).normalized;


        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
            {
                playerController.SetAnimationDirection(Vector2.right);
            }
            else
            {
                playerController.SetAnimationDirection(Vector2.left);
            }
        }
        else
        {
            if (direction.y > 0)
            {
                playerController.SetAnimationDirection(Vector2.up);
            }
            else
            {
                playerController.SetAnimationDirection(Vector2.down);
            }
        }
    }


    private void CheckForItem()
    {
        if (playerController != null && playerController.inventoryController != null && requiredItem != null)
        {

            bool hasRequiredItem = playerController.inventoryController.HasItem(requiredItem)
                                    || playerController.GetMenuController().GetToolbarItems().Contains(requiredItem);
            
            bool meetsFlagCondition = string.IsNullOrEmpty(requiredFlag) || playerController.GetFlag(requiredFlag);

            if (hasRequiredItem && meetsFlagCondition)
            {
                if (!playerController.GetFlag(flagToSet))
                {
                    playerController.SetFlag(flagToSet, true);
                }
            }
        }
    }


    private void RemoveFlag()
    {
        if (playerController != null && !string.IsNullOrEmpty(flagToSet))
        {
            playerController.SetFlag(flagToSet, false); 
        }
    }


    private void CheckForCondition()
    {
        if (playerController != null && !string.IsNullOrEmpty(checkFlagTag) && !string.IsNullOrEmpty(nameTag) && !string.IsNullOrEmpty(addFlag))
        {
            if (playerController.GetFlag(checkFlagTag))
            {
                try
                {
                    GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag(nameTag);
                    if (objectsWithTag.Length == 0)
                    {
                        Debug.Log("yes");
                        playerController.SetFlag(addFlag, true);
                    }
                }
                catch (UnityException e)
                {
                    Debug.Log("not define so yes");
                    playerController.SetFlag(addFlag, true);
                }
            }
        }
    }


}

