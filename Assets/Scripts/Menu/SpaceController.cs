using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

public class SpaceController : MonoBehaviour {
    [SerializeField] protected GameObject itemPrefab;
    [SerializeField] private List<ItemBase> initialItems;
    [SerializeField] protected List<Slot> slots;
    private int size => slots.Count;

    public List<ItemBase> GetItems() {
        List<ItemBase> result = new List<ItemBase>();
        foreach (var slot in slots) {
            if (slot.transform.childCount == 0) continue;
            result.Add(slot.GetComponentInChildren<Item>().itemBase);
        }
        return result.ToList();
    }

    public List<Slot> GetSlots() {
        return slots.ToList();
    }

    public int GetSlotCount() {
        return size;
    }

    public bool AddItem(ItemBase item) {
        // search for free inventory slot
        foreach (var slot in slots) {
            if (slot.transform.childCount == 0) {
                GameObject itemObj = Instantiate(itemPrefab, slot.transform);
                Item itemInSlot = itemObj.GetComponent<Item>();
                itemInSlot.itemBase = item;
                return true;
            }
        }
        return false;
    }

    public bool HasItem(ItemBase item) {
        // search if item is present
        foreach (var slot in slots) {
            if (slot.transform.childCount > 0) {
                Item itemInSlot = slot.GetComponentInChildren<Item>();
                if (itemInSlot.itemBase == item) return true;
            }
        }
        return false;
    }

    public bool RemoveItem(ItemBase item) {
        foreach (var slot in slots) {
            if (slot.transform.childCount > 0) {
                Item itemInSlot = slot.GetComponentInChildren<Item>();
                if (itemInSlot.itemBase == item) {
                    Destroy(itemInSlot);
                    return true;
                }
            }
        }
        return false;
    }

    public bool IsFull() {
        // search for free slot
        foreach (var slot in slots) {
            if (slot.transform.childCount == 0)
                return false;
        }
        return true;
    }

    public void RemoveAllTooltips() {
        GameObject menuSystem = gameObject.transform.parent.gameObject;
        TooltipController[] tooltips = menuSystem.GetComponentsInChildren<TooltipController>();
        foreach (var tip in tooltips) {
            Destroy(tip.gameObject);
        }
    }

    public virtual void Awake() {
        // load initial items into inventory
        foreach (var item in initialItems.ToList()) {
            AddItem(item);
        }
    }
}
