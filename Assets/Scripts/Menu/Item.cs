using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

[Serializable] public class Item : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler {
    [HideInInspector] public Transform oldParent;

    [SerializeField] private GameObject tooltipPrefab;
    [SerializeField] public ItemBase itemBase;
    [SerializeField] public bool IsLocked = false; 

    private GameObject tooltip;
    
    public void OnBeginDrag(PointerEventData eventData) {
        if (IsLocked) return;
        gameObject.GetComponent<Image>().raycastTarget = false;
        oldParent = transform.parent;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData) {
        if (IsLocked) return;
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData) {
        if (IsLocked) return;
        gameObject.GetComponent<Image>().raycastTarget = true;
        transform.SetParent(oldParent);
    }

    public void OnPointerEnter(PointerEventData eventData) {
        tooltip = Instantiate(tooltipPrefab, this.transform.parent.parent.parent.parent);
        tooltip.transform.SetAsLastSibling();
        TooltipController controller = tooltip.GetComponent<TooltipController>();
        controller.Show(this);
    }

    public void OnPointerExit(PointerEventData eventData) {
        Destroy(tooltip);
    }

    void Start() {
        gameObject.GetComponent<Image>().sprite = itemBase.icon;
    }

    void Update() {
        
    }
}
