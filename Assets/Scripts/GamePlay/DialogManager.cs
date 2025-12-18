using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace dialogManager
{
    public class DialogManager : MonoBehaviour
    {
        [Header("Dialogue UI Elements")]
        [SerializeField] private GameObject dialogueBubble;
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private TMP_Text yesText;
        [SerializeField] private TMP_Text noText;

        [Header("Menu Controller")]
        [SerializeField] private MenuController menuController;

        [Header("ItemDrop")]
        [SerializeField] private GameObject itemDropPrefab;
        private GameObject itemDrop;

        private List<DialogueEntry> currentDialogues;
        private int currentLineIndex = -1;
        private bool isActive = false;
        private bool hasChoice = false;
        private int selectedChoice = 0;
        private List<string> pendingFlagsToDisable = new List<string>();

        public PlayerController playerController;
        private List<string> pendingFlags = new List<string>();

        private List<int> validDialogueIndexes = new List<int>();
        private int currentValidIndex = 0; 



        private void Start()
        {
            if (dialogueBubble != null)
                dialogueBubble.SetActive(false);

            if (yesText != null) yesText.gameObject.SetActive(false);
            if (noText != null) noText.gameObject.SetActive(false);

            playerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (isActive)
            {
                if (!hasChoice)
                {
                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        ShowNextLine();
                    }
                }
                else
                {
                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                    {
                        selectedChoice = 0;
                        UpdateChoiceHighlight();
                    }
                    else if (Input.GetKeyDown(KeyCode.RightArrow))
                    {
                        selectedChoice = 1;
                        UpdateChoiceHighlight();
                    }
                    else if (Input.GetKeyDown(KeyCode.X))
                    {
                        HandleChoice();
                    }
                }
            }
        }

        public void StartDialogue(List<DialogueEntry> dialogues)
        {
            if (dialogues == null || dialogues.Count == 0)
            {
                Debug.LogWarning("No dialogues assigned!");
                return;
            }

            currentDialogues = dialogues;
            pendingFlags.Clear();
            isActive = true;
            dialogueBubble.SetActive(true);

            FindValidDialogues(); 

            if (validDialogueIndexes.Count == 0)
            {
                EndDialogue();
                return;
            }

            currentValidIndex = 0;
            currentLineIndex = validDialogueIndexes[currentValidIndex]; 
            
            ShowLine();
            menuController.SetDialogueState(true, dialogues.Count > 1);
        }



        private void FindValidDialogues()
        {
            validDialogueIndexes.Clear(); 
            currentValidIndex = 0;
            string currentFlag = ""; 
            List<int> tempIndexes = new List<int>(); 

 
            for (int i = currentDialogues.Count - 1; i >= 0; i--) 
            {
                DialogueEntry dialogue = currentDialogues[i];

                if (!string.IsNullOrEmpty(dialogue.requiredFlag))
                {
                    if (!playerController.GetFlag(dialogue.requiredFlag)) 
                    {
                        continue; 
                    }
                }

                currentFlag = dialogue.requiredFlag;
                break;
            }

            for (int i = currentDialogues.Count - 1; i >= 0; i--) 
            {
                DialogueEntry dialogue = currentDialogues[i];

                if (dialogue.requiredFlag == currentFlag) 
                {
                    tempIndexes.Add(i); 
                }
            }

            tempIndexes.Reverse(); 
            validDialogueIndexes = tempIndexes;
        }



        public void EndDialogue()
        {
            isActive = false;
            dialogueBubble.SetActive(false);
            yesText.gameObject.SetActive(false);
            noText.gameObject.SetActive(false);
            playerController.SetMovementEnabled(true);
            menuController.SetDialogueState(false, false);

            foreach (string flag in pendingFlags)
            {
                playerController.SetFlag(flag, true); 
            }
            pendingFlags.Clear();

            foreach (string flag in pendingFlagsToDisable)
            {
                playerController.DisableFlag(flag); 
            }
            pendingFlagsToDisable.Clear();
        }

        private void ShowLine()
        {
            if (currentLineIndex == -1)
            {
                EndDialogue();
                return;
            }

            DialogueEntry currentDialogue = currentDialogues[currentLineIndex];
            dialogueText.text = currentDialogue.text;

            if (currentDialogue.isChoice)
            {
                hasChoice = true;
                ActivateChoice();
                UpdateChoiceHighlight();
            }
            else
            {
                hasChoice = false;
                DeactivateChoice();

                foreach (string flag in currentDialogue.setFlags)
                {
                    playerController.SetFlag(flag, true);
                }
                foreach (string flag in currentDialogue.disableFlags)
                {
                    playerController.DisableFlag(flag);
                }

                HandleItemTransaction(currentDialogue);
            }
        }

        private void ShowNextLine()
        {
            if (currentValidIndex < validDialogueIndexes.Count - 1) 
            {
                currentValidIndex++; 
                currentLineIndex = validDialogueIndexes[currentValidIndex];
                ShowLine(); 
            }
            else 
            {
                EndDialogue();
            }
        }



        private void ActivateChoice()
        {
            yesText.gameObject.SetActive(true);
            noText.gameObject.SetActive(true);
            UpdateChoiceHighlight();
        }

        private void DeactivateChoice()
        {
            yesText.gameObject.SetActive(false);
            noText.gameObject.SetActive(false);
        }

        private void UpdateChoiceHighlight()
        {
            yesText.color = (selectedChoice == 0) ? Color.yellow : Color.black;
            noText.color = (selectedChoice == 1) ? Color.yellow : Color.black;
        }


        private void HandleChoice()
        {
            DialogueEntry currentDialogue = currentDialogues[currentLineIndex];
            List<FlagChoice> selectedFlags = (selectedChoice == 0) ? currentDialogue.yesTags : currentDialogue.noTags;

            bool newFlagSet = false;
            string newFlag = "";

            foreach (FlagChoice choice in selectedFlags)
            {
                if (!string.IsNullOrEmpty(choice.flagToSet))
                {
                    playerController.SetFlag(choice.flagToSet, true);
                    newFlag = choice.flagToSet;
                    newFlagSet = true;
                }

                if (!string.IsNullOrEmpty(choice.flagToDisable))
                {
                    playerController.DisableFlag(choice.flagToDisable);
                }
            }

            hasChoice = false;
            DeactivateChoice();

            if (newFlagSet)
            {
                FindValidDialogues();

                if (validDialogueIndexes.Count > 0)
                {
                    currentValidIndex = 0;
                    currentLineIndex = validDialogueIndexes[currentValidIndex];
                    ShowLine();
                    return;
                }
            }

            ShowNextLine();
        }



        public bool IsActive()
        {
            return isActive;
        }



        private void HandleItemTransaction(DialogueEntry currentDialogue)
        {
            if (playerController == null || playerController.inventoryController == null)
            {
                Debug.LogWarning("PlayerController or InventoryController is missing!");
                return;
            }

            if (currentDialogue.itemToTake != null && playerController.inventoryController.HasItem(currentDialogue.itemToTake))
            {
                Debug.Log($"Removing {currentDialogue.itemToTake.itemName} from inventory.");
                playerController.inventoryController.RemoveItem(currentDialogue.itemToTake);
            }

            if (currentDialogue.itemToGive != null)
            {
                Debug.Log($"🎒 Attempting to give {currentDialogue.itemToGive.itemName}.");

                if (playerController.inventoryController.IsFull())
                {
                    Debug.Log($"Inventory is full! Cannot add {currentDialogue.itemToGive.itemName}.");
                    CreatIteamAndDropItToTheFloor(currentDialogue.itemToGive);
                }
                else
                {
                    playerController.inventoryController.AddItem(currentDialogue.itemToGive);
                }
            }
        }
        private void CreatIteamAndDropItToTheFloor(ItemBase item)
        {
            Vector3 dropDirection = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, .5f), 0);
            this.itemDrop = Instantiate(itemDropPrefab, GameObject.Find("Player").GetComponent<Transform>().parent);
            itemDrop.transform.position = GameObject.Find("Player").GetComponent<Transform>().position + dropDirection;
            itemDrop.GetComponent<Item>().itemBase = item;
            itemDrop.GetComponent<SpriteRenderer>().sprite = item.icon;
            itemDrop.GetComponent<DropedItem>().SetInventoryController(playerController.inventoryController);
        }

    }

[System.Serializable]
public class DialogueEntry
{
    public string text;
    public bool isChoice;
    public string requiredFlag;

    [SerializeField] public List<string> setFlags = new List<string>();
    [SerializeField] public List<string> disableFlags = new List<string>();

    [SerializeField] public List<FlagChoice> yesTags = new List<FlagChoice>();
    [SerializeField] public List<FlagChoice> noTags = new List<FlagChoice>();

    [Header("Item Transactions")]
    public ItemBase itemToGive;
    public ItemBase itemToTake;

    public DialogueEntry(string text)
    {
        this.text = text;
        this.isChoice = false;
        this.requiredFlag = null;
        this.setFlags = new List<string>();
        this.disableFlags = new List<string>();
        this.yesTags = new List<FlagChoice>();
        this.noTags = new List<FlagChoice>();
        this.itemToGive = null;
        this.itemToTake = null;
    }
    }

}
