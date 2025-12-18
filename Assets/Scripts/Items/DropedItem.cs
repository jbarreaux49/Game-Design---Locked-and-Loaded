using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropedItem : MonoBehaviour
{
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private MenuController menuController;
    [SerializeField] private bool inRange = false;
    [SerializeField] private bool showMessage = false;
    [SerializeField]string message;

    void Awake()
    {
        menuController = GameObject.Find("MenuSystem").GetComponent<MenuController>();
        Debug.Log("IM Created");
    }

    void Update()
    {
        if (inventoryController == null) {
            inventoryController = InventoryController.Instance;
        }

        if(inRange && menuController.GetMenuState() == MenuState.None && !menuController.IsKeyAlreadyExisting("F", "PickUp Item"))
        {
            menuController.AddKeybind("F", "PickUp Item");
        }
        if(inRange && Input.GetKeyDown(KeyCode.F) && !inventoryController.IsFull())
        {
            inventoryController.AddItem(this.GetComponent<Item>().itemBase);
            Destroy(gameObject);
        }
        if (inRange && Input.GetKeyDown(KeyCode.F) && inventoryController.IsFull())
        {
            Debug.Log("Inventory full");
            StartCoroutine(ShowMessage("Inventory full",1f));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = true;
            Debug.Log("In Range");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = false;
            Debug.Log("Out of Range");
            menuController.ClearKeybinds();
            menuController.AddDefaultKeybinds();
        }
    }

    void OnGUI()
    {
        if (showMessage)
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 30;
            style.normal.textColor = Color.red;

            float x = Screen.width / 2 - 100;
            float y = Screen.height / 2 - 25;

            GUI.Label(new Rect(x, y, 200, 50), message, style);
        }
    }

    IEnumerator ShowMessage(string text, float duration)
    {
        message = text;
        showMessage = true;
        yield return new WaitForSeconds(duration);
        showMessage = false;
    }

    public void SetInventoryController(InventoryController inventoryController)
    { this.inventoryController = inventoryController; }
}
