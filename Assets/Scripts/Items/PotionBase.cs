using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EffectType {
    None,
    Healing,
    Strength,
    Speed
}

[CreateAssetMenu(menuName ="Item/Potion")]
public class PotionBase : ItemBase {
    [Header("Gameplay")]
    public EffectType effect;
    public int strength;

    public PotionBase() {
        type = ItemType.Potion;      
    }
}
