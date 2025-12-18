using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TooltipController : MonoBehaviour {
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private List<GameObject> stats;

    public void Show(Item item) {
        nameText.text = item.itemBase.itemName;
        descText.text = item.itemBase.description;
        stats[0].GetComponentInChildren<TMP_Text>().text = item.itemBase.value.ToString();
        stats[0].SetActive(true);
        switch (item.itemBase.type) {
            case ItemType.Weapon:
                stats[1].GetComponentInChildren<TMP_Text>().text = ((WeaponBase) item.itemBase).damage.ToString();
                stats[1].SetActive(true);
                stats[2].GetComponentInChildren<TMP_Text>().text = ((WeaponBase) item.itemBase).speed.ToString();
                stats[2].SetActive(true);
                stats[3].GetComponentInChildren<TMP_Text>().text = ((WeaponBase) item.itemBase).area.ToString();
                stats[3].SetActive(true);
                break;
            case ItemType.Armor:
                stats[4].GetComponentInChildren<TMP_Text>().text = ((ArmorBase) item.itemBase).protection.ToString();
                stats[4].SetActive(true);
                break;
            case ItemType.Potion:
                PotionBase potion = (PotionBase) item.itemBase;
                switch (potion.effect) {
                    case EffectType.Healing:
                        stats[5].GetComponentInChildren<TMP_Text>().text = potion.strength.ToString();
                        stats[5].SetActive(true);
                        break;
                    case EffectType.Strength:
                        stats[1].GetComponentInChildren<TMP_Text>().text = potion.strength.ToString();
                        stats[1].SetActive(true);
                        break;
                    case EffectType.Speed:
                        stats[6].GetComponentInChildren<TMP_Text>().text = potion.strength.ToString();
                        stats[6].SetActive(true);
                        break;
                }
                break;
        }

        gameObject.SetActive(true);
    }


    public void Show(string title, string desc = "") {
        nameText.text = title;
        descText.text = desc;
    }

    public void Hide() {
        foreach (var stat in stats) {
            stat.SetActive(false);
        }
        gameObject.SetActive(false);
    }
}
