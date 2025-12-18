using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ArmorSlot : MonoBehaviour, IDropHandler {
    [SerializeField] private ArmorSlotType slotType;
    public void OnDrop(PointerEventData eventData) {
        if (transform.childCount == 0) {
            Item item = eventData.pointerDrag.GetComponent<Item>();
            if (item.itemBase.type != ItemType.Armor) return;
            ArmorBase armor = (ArmorBase) item.itemBase;
            if (armor.slotType != slotType) return;
            item.oldParent = transform;
        }
    }
}
