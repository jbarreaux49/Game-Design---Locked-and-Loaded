using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ShopTrigger : MonoBehaviour {
    [Header("Gameplay")]
    [SerializeField] private List<ItemBase> items;
    [SerializeField] private int buyPremium;  // in percent
    [SerializeField] private int sellPremium;  // in percent

    private MenuController menuController;
    private int shopID;
    private bool inRange = false;

    private void Start() {
        menuController = FindObjectOfType<MenuController>();
        shopID = menuController.CreateShop(items);
    }

    void Update() {
        if (inRange && Input.GetKeyDown(KeyCode.X) && menuController.GetMenuState() == MenuState.None) {
            menuController.OpenShop(shopID);
        }
        if(inRange && !menuController.IsKeyAlreadyExisting("X", "Interact") && menuController.GetMenuState() == MenuState.None)
        {
            menuController.AddKeybind("X", "Interact");
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            inRange = true;
            menuController.ClearKeybinds();
            menuController.AddDefaultKeybinds();
            menuController.AddKeybind("X", "Interact");
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            inRange = false;
            menuController.ClearKeybinds();
            menuController.AddDefaultKeybinds();
            menuController.CloseShop();
        }
    }
}