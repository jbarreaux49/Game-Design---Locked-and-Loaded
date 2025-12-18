using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerTrigger : MonoBehaviour {
    [Header("Gameplay")]
    [SerializeField] private List<ItemBase> items;
    [SerializeField] private int gold;

    private MenuController menuController;
    private int containerID;
    private bool inRange = false;

    void Start() {
        menuController = FindObjectOfType<MenuController>();
        containerID = menuController.CreateContainer(items, gold);
    }

    void Update() {
        if (inRange && Input.GetKeyDown(KeyCode.X) && menuController.GetMenuState() == MenuState.None) {
            menuController.OpenContainer(containerID);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            inRange = true;
            menuController.ClearKeybinds();
            menuController.AddDefaultKeybinds();
            menuController.AddKeybind("X", "Open Container");
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            inRange = false;
            menuController.ClearKeybinds();
            menuController.AddDefaultKeybinds();
            menuController.CloseContainer();
        }
    }
}
