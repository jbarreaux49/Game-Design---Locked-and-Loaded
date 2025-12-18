using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Item/Weapon")]
public class WeaponBase : ItemBase {
    [Header("Gameplay")]
    public float damage = 1.0f;
    public float speed = 1.0f;
    public float area = 1.0f;

    public WeaponBase() {
        type = ItemType.Weapon;
    }
}
