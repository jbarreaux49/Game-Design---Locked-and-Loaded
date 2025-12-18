using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType {
    Weapon,
    Armor,
    Potion,
    Misc
}

[CreateAssetMenu(menuName ="Item/Item")]
public class ItemBase : ScriptableObject {
    [Header("Information")]
    public string itemName;
    public string description;
    [HideInInspector] public ItemType type;
    public int value;

    [Header("Visuals")]
    public Sprite icon;

    public ItemBase() {
        type = ItemType.Misc;
    }
}
