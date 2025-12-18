using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class InventoryController : SpaceController {

    public static InventoryController Instance { get; private set; } 

    [Header("Children")]
    [Header("Children")]
    [SerializeField] private GameObject backpack;

    [Header("Armor Slots")]
    [SerializeField] private ArmorSlot armorHeadSlot;
    [SerializeField] private ArmorSlot armorBodySlot;
    [SerializeField] private ArmorSlot armorLegsSlot;
    [SerializeField] private ArmorSlot armorFeetSlot;

    [Header("Gold")]
    [SerializeField] public TMP_Text goldText;
    [SerializeField] private int gold;



    public ArmorBase GetArmor(ArmorSlotType type) {
        Item armor;
        switch (type) {
            case ArmorSlotType.Head:
                armor = armorHeadSlot.GetComponentInChildren<Item>();
                break;
            case ArmorSlotType.Body:
                armor = armorBodySlot.GetComponentInChildren<Item>();
                break;
            case ArmorSlotType.Legs:
                armor = armorLegsSlot.GetComponentInChildren<Item>();
                break;
            case ArmorSlotType.Feet:
                armor = armorFeetSlot.GetComponentInChildren<Item>();
                break;
            default:
                armor = null;
                break;
        }
        if (armor != null) return (ArmorBase) armor.itemBase;
        else return null;
    }

    public List<ArmorBase> GetArmors() {
        return new List<ArmorBase> {
            GetArmor(ArmorSlotType.Head),
            GetArmor(ArmorSlotType.Body),
            GetArmor(ArmorSlotType.Legs),
            GetArmor(ArmorSlotType.Feet)
        };
    }

    public int GetGold() {
        return gold;
    }

    public void AddGold(int amount) {
        gold += amount;
        goldText.text = gold.ToString();
    }

    public bool RemoveGold(int amount) {
        if (gold - amount < 0) return false;
        gold -= amount;
        goldText.text = gold.ToString();
        return true;
    }

    public void OpenInventory() {
        List<Slot> invSlots = GetSlots();
        foreach (var slot in invSlots) {
           slot.transform.SetParent(backpack.transform);
        }
        gameObject.SetActive(true);
    }

    public void CloseInventory() {
        gameObject.SetActive(false);
        RemoveAllTooltips();
    }

    public override void Awake() {
        base.Awake();
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        goldText.text = gold.ToString();
    }

    void FixedUpdate() {
        goldText.text = GetGold().ToString();
    }
}

