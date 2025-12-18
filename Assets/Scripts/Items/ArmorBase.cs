using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArmorType {
    Heavy,
    Light
}

public enum ArmorSlotType {
    Head,
    Body,
    Legs,
    Feet
}

[CreateAssetMenu(menuName ="Item/Armor")]
public class ArmorBase : ItemBase {
    [Header("Gameplay")]
    public ArmorType armorType;
    public ArmorSlotType slotType;
    public float protection = 1.0f;

    public ArmorBase() {
        type = ItemType.Armor;
    }
}
