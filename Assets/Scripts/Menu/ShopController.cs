using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShopController : SpaceController {
    [Header("Prefab Stuff")]
    [SerializeField] private GameObject containerBackpack;
    [SerializeField] private TMP_Text playerGoldText;
    [SerializeField] private Slot slot1;
    [SerializeField] private Slot slot2;
    [SerializeField] private Slot sellSlot;
    [SerializeField] private Button buyButton1;
    [SerializeField] private Button buyButton2;
    [SerializeField] private TMP_Text price1;
    [SerializeField] private TMP_Text price2;
    [SerializeField] private GameObject sellUI;
    [SerializeField] private TMP_Text sellPrice;
    [SerializeField] private Button sellButton;
    [SerializeField] private GameObject itemDropPrefab;
    private GameObject itemDrop;

    [Header("Only needed when using UI")]
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private GameObject inventoryBackpack;

    private int itemPrice1 = 0;
    private int itemPrice2 = 0;

    private List<Slot> inventorySlots;
    private int sellFactor;
    private bool open;

    // buyPremium: percentage that the shop wants on top of the items values (e.g.: 20 -> item.value + 20%)
    public void Create(InventoryController inventoryController, List<ItemBase> items, int buyPremium, int sellPremium) {
        this.inventoryController = inventoryController;
        inventorySlots = inventoryController.GetSlots();
        inventoryBackpack = inventorySlots[0].transform.parent.gameObject;
        playerGoldText.text = inventoryController.goldText.text;
        buyButton1.onClick.AddListener(BuySlot1);
        buyButton2.onClick.AddListener(BuySlot2);
        sellButton.onClick.AddListener(Sell);
        sellFactor = 1 - (sellPremium / 100);

        if (items.Count > 0) {
            GameObject itemObj1 = Instantiate(itemPrefab, slot1.transform);
            Item itemInSlot1 = itemObj1.GetComponent<Item>();
            itemInSlot1.itemBase = items[0];
            itemInSlot1.IsLocked = true;
            itemPrice1 = (int) (items[0].value * (1 + buyPremium/100));
            price1.text = itemPrice1.ToString();
        } else {
            buyButton1.transform.parent.gameObject.SetActive(false);
        }

        if (items.Count > 1) {
            GameObject itemObj2 = Instantiate(itemPrefab, slot2.transform);
            Item itemInSlot2 = itemObj2.GetComponent<Item>();
            itemInSlot2.itemBase = items[1];
            itemInSlot2.IsLocked = true;
            itemPrice2 = (int) (items[1].value * (1 + buyPremium/100));
            price2.text = itemPrice2.ToString();
        } else {
            buyButton2.transform.parent.gameObject.SetActive(false);
        }          
    }

    public void Open() {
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

    public void BuySlot1() {
        if (!inventoryController.RemoveGold(itemPrice1)) {
            Debug.Log("Not enough money!");
            return;
        }
        if (inventoryController.AddItem(slot1.GetComponentInChildren<Item>().itemBase)){
            Debug.Log("Item was bought successfully");
        }
        else{
            Debug.Log("The inventory is full!");
            CreatIteamAndDropItToTheFloor((slot1.GetComponentInChildren<Item>().itemBase));
        }
    }

    public void BuySlot2() {
        if (!inventoryController.RemoveGold(itemPrice2)) {
            Debug.Log("Not enough money!");
            return;
        }
        if (inventoryController.AddItem(slot2.GetComponentInChildren<Item>().itemBase)) {
            Debug.Log("Item was bought successfully");
        }
        else {
            Debug.Log("The inventory is full!");
            CreatIteamAndDropItToTheFloor((slot2.GetComponentInChildren<Item>().itemBase));
        }
    }

    private void CreatIteamAndDropItToTheFloor(ItemBase item)
    {
        Vector3 dropDirection = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, .5f),0);
        this.itemDrop = Instantiate(itemDropPrefab, GameObject.Find("Player").GetComponent<Transform>().parent);
        itemDrop.transform.position = GameObject.Find("Player").GetComponent<Transform>().position + dropDirection;
        itemDrop.GetComponent<Item>().itemBase = item;
        itemDrop.GetComponent<SpriteRenderer>().sprite = item.icon;
        itemDrop.GetComponent<DropedItem>().SetInventoryController(this.inventoryController);
    }

    public void Sell() {
        Item item = sellSlot.GetComponentInChildren<Item>();
        inventoryController.AddGold(item.itemBase.value * sellFactor);
        Destroy(item.gameObject);
    }

    void FixedUpdate() {
        playerGoldText.text = inventoryController.GetGold().ToString();
        sellUI.SetActive(sellSlot.transform.childCount > 0);
        if (sellSlot.transform.childCount > 0)
            sellPrice.text = (sellSlot.GetComponentInChildren<Item>().itemBase.value * sellFactor).ToString();
    }
}
