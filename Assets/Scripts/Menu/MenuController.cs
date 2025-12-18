using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wilberforce;
using UnityEngine.UI;
using TMPro;

public enum MenuState {
    None,
    Inventory,
    Container,
    Shop,
    Dialog,
    SkillTree,
    Pause
}

public class MenuController : MonoBehaviour {
    [SerializeField] private GameObject containerPrefab;
    [SerializeField] private GameObject shopPrefab;
    [SerializeField] private GameObject dialogWindow;
    [SerializeField] public Sprite emptyPotion;

    private int containerCounter = 1;
    private int shopCounter = 1;
    private Dictionary<int, ContainerController> containers = new Dictionary<int, ContainerController>();
    private Dictionary<int, ShopController> shops = new Dictionary<int, ShopController>();
    
    public HUDController hudController;
    public InventoryController inventoryController;
    public SkillTreeController skillTreeController;

    private MenuState menuState = MenuState.None;
    private int activeContainerID = 0;  // currently open container
    private int activeShopID = 0;  // currently open shop

    private int testS = 0;
    private int testC = 0;

    //Just fot testing purporses when releasing the game should be set false
    public bool showCursor;

    [Header("Game Menu")]
    [SerializeField] private GameObject gameMenu;
    [SerializeField] private GameObject creditsMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Slider volumeSlider;

    // convenience functions
    public List<ItemBase> GetInventoryItems() {
        return hudController.GetItems().Concat(inventoryController.GetItems()).ToList();
    }

    public List<ItemBase> GetToolbarItems() {
        return hudController.GetItems();
    }

    public List<ItemBase> GetBackpackItems() {
        return inventoryController.GetItems();
    }

    public List<ArmorBase> GetArmorItems()
    {
        return inventoryController.GetArmors();
    }

    public void AddHealth(float health) {
        hudController.AddHealth(health);
    }

    public void SetMaxHealth(float maxHealth) {
        hudController.SetMaxHealth(maxHealth);
    }

    public bool ReduceHealth(float health) {
        return hudController.RemoveHealth(health);
    }

    public void AddGold(int amount) {
        inventoryController.AddGold(amount);
    }       

    public bool RemoveGold(int amount) {
        return inventoryController.RemoveGold(amount);
    }

    public void SetDialogueState(bool active, bool more) {
        menuState = active ? MenuState.Dialog : MenuState.None;
        hudController.SetToolbarVisibility(!active);
        ClearKeybinds();
        if (active) AddKeybind("X", more ? "Continue" : "End Conversation");
        else AddDefaultKeybinds();
    }

    public ItemBase GetActiveItem() {
        return hudController.GetActiveItem();
    }

    public void DestroyActiveItem() {
        hudController.DestroyActiveItem();
    }

    public bool IsDialogueActive() {
        return menuState == MenuState.Dialog;
    }

    public bool IsMenuActive() {
        return menuState != MenuState.None;
    }


    // INVENTORY mamnagement
    public void OpenInventory() {
        inventoryController.OpenInventory();
        menuState = MenuState.Inventory;
        ClearKeybinds();
        AddKeybind("Tab", "Close Inventory");
    }

    public void CloseInventory() {
        inventoryController.CloseInventory();
        menuState = MenuState.None;
        ClearKeybinds();
        AddDefaultKeybinds();
    }


    // CONTAINER management
    // create a new container instance to get an ID, open and close them using the respective functions
    public int CreateContainer(List<ItemBase> items, int gold) {
        GameObject containerObj = Instantiate(containerPrefab, gameObject.transform);
        hudController.gameObject.transform.SetAsLastSibling();
        dialogWindow.transform.SetAsLastSibling();
        ContainerController controller = containerObj.GetComponent<ContainerController>();
        controller.Create(inventoryController, items, gold);
        containers.Add(containerCounter, controller);
        return containerCounter++;
    }

    public void OpenContainer(int id) {
        if (activeContainerID != 0) CloseContainer();
        menuState = MenuState.Container;
        activeContainerID = id;
        containers[id].Open();
        ClearKeybinds();
        AddKeybind("Tab", "Close Container");
    }

    public void CloseContainer() {
        containers[activeContainerID].Close();
        menuState = MenuState.None;
        activeContainerID = 0;
        ClearKeybinds();
        AddDefaultKeybinds();
    }

    public int GetOpenContainer() {
        return activeContainerID;
    }


    // SHOP management
    // create a shop instance to get an ID, open and close the shop UI with the respective functions
    public int CreateShop(List<ItemBase> items, int buyPremium = 0, int sellPremium = 0) {
        GameObject shopObj = Instantiate(shopPrefab, gameObject.transform);
        hudController.gameObject.transform.SetAsLastSibling();
        dialogWindow.transform.SetAsLastSibling();
        ShopController controller = shopObj.GetComponent<ShopController>();
        controller.Create(inventoryController, items, buyPremium, sellPremium);
        shops.Add(shopCounter, controller);
        return shopCounter++;
    }

    public void OpenShop(int id) {
        if (activeShopID != 0) CloseShop();
        menuState = MenuState.Shop;
        activeShopID = id;
        shops[id].Open();
        ClearKeybinds();
        AddKeybind("Tab", "Close Shop");
    }

    public void CloseShop() {
        shops[activeShopID].Close();
        menuState = MenuState.None;
        activeShopID = 0;
        ClearKeybinds();
        AddDefaultKeybinds();
    }

    public int GetOpenShop() {
        return activeShopID;
    }


    // UTILITIES
    public void SetGamePause(bool active) {
        menuState = active ? MenuState.Pause : MenuState.None;
        Time.timeScale = active ? 0 : 1;
        ClearKeybinds();
        if (active) AddKeybind("Esc", "Unpause Game");
        else AddDefaultKeybinds();
        hudController.SetPauseScreen(active);
    }

    public void EndGame() {
        Debug.Log("This does not work inside the editor!");
        Application.Quit();
    }

    public void SetCreditsWindow(bool active) {
        creditsMenu.SetActive(active);
        gameMenu.SetActive(!active);
    }

    public void SetOptionsWindow(bool active) {
        optionsMenu.SetActive(active);
        gameMenu.SetActive(!active);
    }

    public void SetVolume() {
        audioSource.volume = volumeSlider.value; 
    }

    public void SetColorBlindess() {
        Colorblind colorblind = GameObject.Find("Main Camera").GetComponent<Colorblind>();
        colorblind.Type = ConvertStringDropdownIntoInt(GameObject.Find("DropdownColor").GetComponent<TMP_Dropdown>().captionText.text);
    }

    private int ConvertStringDropdownIntoInt(string text) {
        switch(text) {
            case "Normal":
                return 0;
            case "Protanopia":
                return 1;
            case "Deuteranopia":
                return 2;
            case "Tritanopia":
                return 3;
            default:
                return 0;
        }
    }

    public MenuState GetMenuState() {
        return menuState;
    }


    // KEYBINDS management
    // add a keybind or clear all keybinds
    public void AddKeybind(string key, string description) {
        hudController.AddKeybind(key, description);
    }

    public bool IsKeyAlreadyExisting(string key, string desc)
    {
        return hudController.IsKeyAlreadyExisting(key, desc);
    }

    public void AddDefaultKeybinds() {
        AddKeybind("Tab", "Open Inventory");
        AddKeybind("Esc", "Pause Game");
        AddKeybind("E", "Open Skilltree");
    }

    public void ClearKeybinds() {
        hudController.ClearKeybinds();
    }
    
    public void ClearKeybind(string key, string desc) {
        hudController.ClearKeybind(key, desc);
    }


    // LEVEL management
    // with AddXP() you add the percentage to the next level. When 100% is reached, the player has reached the next level.
    public void AddXP(int percentage) {
        hudController.AddXP(percentage);
    }

    public int GetCurrentXP() {
        return hudController.GetCurrentXP();
    }

    public int GetLevel() {
        return hudController.GetLevel();
    }

    public void SetLevelSystem(LevelSystemAnimated levelSystemAnimated) { 
       hudController.SetLevelSystemAnimated(levelSystemAnimated);
    }


    // SKILL TREE management
    public void OpenSkillTree() {
        skillTreeController.OpenSkillTreeMenu();
        menuState = MenuState.SkillTree;
        ClearKeybinds();
        AddKeybind("E", "Close Skilltree");
    }

    public void CloseSkillTree() {
        skillTreeController.CloseSkillTreeMenu();
        menuState = MenuState.None;
        ClearKeybinds();
        AddDefaultKeybinds();
    }

    public void SetPlayerSkills(PlayerSkills playerSkills) {
        skillTreeController.SetPlayerSkills(playerSkills);
    }


    // BUTTON management
    void Update() {
        switch (menuState) {
            case MenuState.None:
                HideCursor();
                if (Input.GetKeyDown(KeyCode.Tab)) OpenInventory();
                else if (Input.GetAxis("Mouse ScrollWheel") > 0f) hudController.MoveSelectionLeft();
                else if (Input.GetAxis("Mouse ScrollWheel") < 0f) hudController.MoveSelectionRight();
                else if (Input.GetKeyDown(KeyCode.Escape)) SetGamePause(true);
                else if(Input.GetKeyDown(KeyCode.E)) OpenSkillTree();
                
                // this is just here for testing purposes
                /*
                else if (Input.GetKeyDown(KeyCode.G)) {
                    testC = CreateContainer(GetToolbarItems(), 2500);
                } else if (Input.GetKeyDown(KeyCode.H)) {
                    OpenContainer(testC);
                } else if (Input.GetKeyDown(KeyCode.B)) {
                    testS = CreateShop(GetToolbarItems());
                } else if (Input.GetKeyDown(KeyCode.N)) {
                    OpenShop(testS);
                }*/
                
                break;
            case MenuState.Shop:
                ShowCursor();
                if (Input.GetKeyDown(KeyCode.Tab)) CloseShop();
                break;
            case MenuState.Container:
                ShowCursor();
                if (Input.GetKeyDown(KeyCode.Tab)) CloseContainer();
                break;
            case MenuState.Inventory:
                ShowCursor();
                if (Input.GetKeyDown(KeyCode.Tab)) CloseInventory();
                break;
            case MenuState.Pause:
                ShowCursor();
                if (Input.GetKeyDown(KeyCode.Escape)) SetGamePause(false);
                break;
            case MenuState.SkillTree:
                ShowCursor();
                if (Input.GetKeyDown(KeyCode.E)) CloseSkillTree();
                break;
        }
    }

    private void ShowCursor()
    { Cursor.visible = true; }

    private void HideCursor()
    {
        if(!showCursor)
            Cursor.visible = false;
    }

    void Awake() {
        // initialise
        OpenInventory();
        CloseInventory();
        OpenSkillTree();
        CloseSkillTree();
        SetVolume();
    }
}

