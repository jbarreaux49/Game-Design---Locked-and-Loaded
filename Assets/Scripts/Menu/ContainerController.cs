using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ContainerController : SpaceController {
    [Header("Prefab Stuff")]
    [SerializeField] private GameObject containerBackpack;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text playerGoldText;
    [SerializeField] private Button takeButton;
    
    [Header("Only needed when using UI")]
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private GameObject inventoryBackpack;
    [SerializeField] private List<ItemBase> containerContent;
    [SerializeField] private int gold;

    private List<Slot> inventorySlots;
    private bool open;

    public bool IsOpen() {  
        return open;
    }

    public void Create(InventoryController inventoryController, List<ItemBase> containerItems, int goldAmount) {
        this.inventoryController = inventoryController;
        inventorySlots = inventoryController.GetSlots();
        inventoryBackpack = inventorySlots[0].transform.parent.gameObject;
        playerGoldText.text = inventoryController.goldText.text;
        takeButton.onClick.AddListener(TakeGold);
        goldText.text = gold.ToString();
        gold = goldAmount;
        foreach (var item in containerItems.ToList()) {
            AddItem(item);
        }
    }

    public void Open() {
        // move inventory slots to container screen
        foreach (var slot in inventorySlots) {
            slot.transform.SetParent(containerBackpack.transform);
        }
        playerGoldText.text = inventoryController.goldText.text;
        gameObject.SetActive(true);
        open = true;
    }

    public void Close() {
        // move inventory slots back to inventory screen
        foreach (var slot in inventorySlots) {
            slot.transform.SetParent(inventoryBackpack.transform);
        }
        gameObject.SetActive(false);
        RemoveAllTooltips();
        open = false;
    }

    public void TakeGold() {
        int amount = gold;
        gold = 0;
        goldText.text = "0";
        inventoryController.AddGold(amount);
        playerGoldText.text = inventoryController.GetGold().ToString();
    }

    public override void Awake() {
        base.Awake();
        if (inventoryController != null)  // only if container is created through editor
            Create(inventoryController, containerContent, gold);
    }

    void FixedUpdate() {
        playerGoldText.text = inventoryController.GetGold().ToString();
    }
}

