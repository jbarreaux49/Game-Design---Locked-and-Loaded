using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : SpaceController {
    [Header("Toolbar")]
    [SerializeField] private GameObject healthBar;
    [SerializeField] private GameObject toolbar;
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentHealth;
    [SerializeField] private Color activeSlotColor;

    [Header("Keybinds")]
    [SerializeField] private GameObject infoArea;
    [SerializeField] private GameObject keybindPrefab;
    [SerializeField] private List<KeybindController> keybinds;    

    [Header("Levelbar")]
    [SerializeField] private GameObject levelBar;
    [SerializeField] private TMP_Text level;
    [SerializeField] private int percentXP;
    [SerializeField] private int currentLevel;

    [Header("GameMenu")]
    [SerializeField] private GameObject pauseScreen;

    private LevelSystemAnimated levelSystemAnimated;    
    private float maxWidth;
    private int activeSlot;

    private void DisplayHealth() {
        float width = currentHealth * maxWidth / maxHealth;
        RectTransform rt = healthBar.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
    }

    public void SetPauseScreen(bool active) {
        pauseScreen.SetActive(active);
    }

    public void AddHealth(float health) {
        currentHealth += health;
        currentHealth = Math.Clamp(currentHealth, 0, maxHealth);
        DisplayHealth();
    }

    public bool RemoveHealth(float health) {
        currentHealth -= health;
        currentHealth = Math.Clamp(currentHealth, 0, maxHealth);
        DisplayHealth();
        return currentHealth > 0;
    }

    public void MoveSelectionRight() {
        int last = activeSlot;
        activeSlot++;
        if (activeSlot >= GetSlotCount()) activeSlot = 0;
        slots[last].GetComponent<Image>().color = new Color(0, 0, 0, 200f/255f);
        slots[activeSlot].GetComponent<Image>().color = activeSlotColor;
    }

    public void MoveSelectionLeft() {
        int last = activeSlot;
        activeSlot--;
        if (activeSlot < 0) activeSlot = GetSlotCount() - 1;
        slots[last].GetComponent<Image>().color = new Color(0, 0, 0, 200f/255f);
        slots[activeSlot].GetComponent<Image>().color = activeSlotColor;
    }

    public ItemBase GetActiveItem() {
        if (slots[activeSlot].transform.childCount == 0) return null;
        return slots[activeSlot].GetComponentInChildren<Item>().itemBase;
    }

    public void DestroyActiveItem() {
        if (slots[activeSlot].transform.childCount == 0) return;
        Destroy(slots[activeSlot].GetComponentInChildren<Item>().gameObject);
    }

    public void AddKeybind(string key, string desc) {
        GameObject obj = Instantiate(keybindPrefab, infoArea.transform);
        KeybindController keybind = obj.GetComponent<KeybindController>();
        keybind.Create(key, desc);
        keybinds.Add(keybind);
    }

    public bool IsKeyAlreadyExisting(string key, string desc) {
        foreach(KeybindController controller in keybinds) {
            if(controller.GetKey() == key && controller.GetDesc() == desc)
                return true;
        }
        return false;
    }

    public void ClearKeybinds() {
        foreach (KeybindController bind in keybinds) {
            Destroy(bind.gameObject);
        }
        keybinds.Clear();
    }

    public void ClearKeybind(string key, string desc) {
        KeybindController controller = null;
        foreach (KeybindController bind in keybinds) {
            if (bind.GetKey() == key && bind.GetDesc() == desc) {
                controller = bind;
            }
        }
        if (controller != null) {
            keybinds.Remove(controller);
            Destroy(controller.gameObject);
        }
    }

    public void SetToolbarVisibility(bool active) {
        toolbar.SetActive(active);
        healthBar.transform.parent.gameObject.SetActive(active);
    }


    // LEVEL management
    private void DisplayLevel() {
        float width = percentXP * maxWidth / 100;
        RectTransform rt = levelBar.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
        level.text = currentLevel.ToString();
    }

    public void AddXP(int percentage) {
        percentXP += percentage;
        while (percentXP >= 100) AddLevel();
        DisplayLevel();
    }

    public void SetLevelSystemAnimated(LevelSystemAnimated levelSystemAnimated) {
        this.levelSystemAnimated = levelSystemAnimated;

        SetLevel(levelSystemAnimated.GetLevel());
        SetXPBar(levelSystemAnimated.GetXpNormalized());

        levelSystemAnimated.OnXPChanged += LevelSystemAnimated_OnXPChanged;
        levelSystemAnimated.OnLevelChanged += LevelSystemAnimated_OnLevelChanged;
    }

    private void SetXPBar(float xpNormalized) {
        float width = (xpNormalized * 100) * maxWidth / 100;
        RectTransform rt = levelBar.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
    }

    private void SetLevel(int level) {
        this.level.text = (level +1).ToString();
    }

    private void LevelSystemAnimated_OnLevelChanged(object sender, EventArgs e) {
        SetLevel(levelSystemAnimated.GetLevel());
    }

    private void LevelSystemAnimated_OnXPChanged(object sender, EventArgs e) {
        SetXPBar(levelSystemAnimated.GetXpNormalized());
    }

    private void AddLevel() {
        currentLevel++;
        percentXP -= 100;
    }

    public int GetCurrentXP() {
        return percentXP;
    }

    public int GetLevel() {
        return currentLevel;
    }

    public void SetMaxHealth(float maxHealth) {
        this.maxHealth = maxHealth;
    }


    public override void Awake() {
        base.Awake();
        maxWidth = healthBar.GetComponent<RectTransform>().rect.width;
        currentHealth = maxHealth;
    }
}
