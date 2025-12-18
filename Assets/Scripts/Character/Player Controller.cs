using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System;
using Unity.VisualScripting;



public class PlayerController : CharacterController
{
    [Header("Player Values")]
    [SerializeField] private float health = 100;
    private float healthBefore = 100;
    [SerializeField] private float maxHealth = 100;
    [SerializeField] int speed = 3;
    private LevelSystem levelSystem;
    private LevelSystemAnimated levelSystemAnimated;
    private float damageMultiplier = 1f;

    [Header("PlayerSkills")]
    private PlayerSkills playerSkills;

    private bool isMovementEnabled = true;
    private Vector2 input;

    [Header("Player Flags")]
    [SerializeField] public List<PlayerFlag> flagList = new List<PlayerFlag>();

    private Dictionary<string, bool> playerFlags = new Dictionary<string, bool>();

    private List<PlayerFlag> previousFlagList = new List<PlayerFlag>();

    [Header("Inventory System")]
    public InventoryController inventoryController;

    [Header("Attack System")]
    [SerializeField] private List<Sprite> attackSprites;
    [SerializeField] private float attackDuration = 1.5f; 
    [SerializeField] private GameObject attackPrefab; 
    private bool isAttacking = false;
    [SerializeField] private GameObject damageTextPrefab; 


    [Header("Menu System")]
    [SerializeField] private MenuController menuController;
    private Vector2 lastFacingDirection = Vector2.right;


    void Awake()
    { 
        playerSkills = new PlayerSkills();
        playerSkills.OnSkillUnlocked += PlayerSkills_OnSkillUnlocked;
        menuController.SetPlayerSkills(playerSkills);

        if (flagList == null)
            flagList = new List<PlayerFlag>();

        if (inventoryController == null)
        {
            inventoryController = FindObjectOfType<InventoryController>();
        }

        RefreshDictionary();
        SavePreviousFlags();
    }

    void Update()
    {
        CheckForFlagChanges();

        HandleUpdate();
        healthBefore = health;

        if (Input.GetKeyDown(KeyCode.X) && !isAttacking && CanAttack())
        {
            StartCoroutine(Attack());
        }
        ItemBase activeItem = menuController.GetActiveItem();
        if (activeItem && activeItem.type != ItemType.Weapon && menuController.GetMenuState() == MenuState.None)
        {
            if (activeItem.type == ItemType.Potion)
            {
                PotionBase potion = activeItem as PotionBase;
                if (!menuController.IsKeyAlreadyExisting("X", "Use Potion"))
                    menuController.AddKeybind("X", "Use Potion");
            }
        }
        else
        {
            if (menuController.IsKeyAlreadyExisting("X", "Use Potion"))
                menuController.ClearKeybind("X", "Use Potion");
        }
    }

    public override void HandleUpdate()
    {
        if(!isMovementEnabled || isAttacking)
        {
            _animator.MoveX = 0;
            _animator.MoveY = 0;
            _animator.IsMoving = false;
            return;
        }

        if (!isMoving)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            if (input.x != 0) input.y = 0;

            if (input != Vector2.zero)
            {
                StartCoroutine(Move(input));
            }
        }
        base.HandleUpdate();
    }


    private IEnumerator Attack()
    {
        isAttacking = true;

        Vector3 attackPosition = transform.position + (Vector3)(GetFacingDirection() * 0.5f);
        GameObject attackObject = null;
        GameObject damageTextInstance = null; 

        if (attackPrefab != null && attackSprites.Count > 0)
        {
            attackObject = Instantiate(attackPrefab, attackPosition, Quaternion.identity, transform);
            SpriteRenderer attackRenderer = attackObject.GetComponent<SpriteRenderer>();

            if (attackRenderer != null)
            {
                float frameTime = attackDuration / attackSprites.Count;
                float damage = 0; 

                // this handles the usage of potions ---------------------------------------------
                ItemBase activeItem = menuController.GetActiveItem();
                if (activeItem && activeItem.type != ItemType.Weapon) {
                    if (activeItem.type == ItemType.Potion) {
                        PotionBase potion = activeItem as PotionBase;
                        switch (potion.effect) {
                            case EffectType.Healing:
                                //float amount = Mathf.Clamp(health + potion.strength, 0, maxHealth);
                                Heal(potion.strength);
                                menuController.DestroyActiveItem();
                                break;
                            case EffectType.Strength:
                                damageMultiplier += potion.strength / 100;
                                menuController.DestroyActiveItem();
                                break;
                            case EffectType.Speed:
                                speed += potion.strength;
                                menuController.DestroyActiveItem();
                                break;
                        }
                    }
                }
                // --------------------------------------------------------------------------------

                WeaponBase weapon = activeItem as WeaponBase;
                damage = (weapon != null) ? weapon.damage* damageMultiplier : 1f* damageMultiplier; 

                Vector2 attackDirection = GetFacingDirection();
                Vector2 attackOrigin = (Vector2)transform.position + (attackDirection * 0.5f);
                float attackRange = 1.5f;
                Vector2 boxSize = new Vector2(1.5f, 1.5f);

                RaycastHit2D[] hits = Physics2D.BoxCastAll(attackOrigin, boxSize, 0, attackDirection, attackRange);

                bool enemyHit = false;
                Vector3 enemyPosition = Vector3.zero;

                foreach (var hit in hits)
                {
                    if (hit.collider.CompareTag("Enemy"))
                    {
                        enemyHit = true;
                        enemyPosition = hit.collider.transform.position;

                        if (hit.collider.gameObject.GetComponent<Enemy>().TakeDamage(damage))
                        {
                            Destroy(hit.collider.gameObject);
                            levelSystem.AddXP(hit.collider.gameObject.GetComponent<Enemy>().GetXpWhenKilled());
                        }
                    }
                }

                for (int i = 0; i < attackSprites.Count; i++)
                {
                    attackRenderer.sprite = attackSprites[i];

                    if (i == 0 && enemyHit)
                    {
                        damageTextInstance = ShowDamageText(damage, enemyPosition);
                    }

                    yield return new WaitForSeconds(frameTime);
                }
            }
        }


        if (damageTextInstance != null)
        {
            Destroy(damageTextInstance);
        }

        if (attackObject != null)
        {
            Destroy(attackObject);
        }

        isAttacking = false;
    }



    private GameObject ShowDamageText(float damage, Vector3 position)
    {
        if (damageTextPrefab != null)
        {
            GameObject damageTextInstance = Instantiate(damageTextPrefab, position, Quaternion.identity);
            TextMeshPro textComponent = damageTextInstance.GetComponent<TextMeshPro>();

            if (textComponent != null)
            {
                textComponent.text = damage.ToString();
            }

            return damageTextInstance; 
        }
        return null;
    }


    private Vector2 GetFacingDirection()
    {
        if (_animator.MoveX > 0)
            lastFacingDirection = Vector2.right;
        else if (_animator.MoveX < 0)
            lastFacingDirection = Vector2.left;
        else if (_animator.MoveY > 0)
            lastFacingDirection = Vector2.up;
        else if (_animator.MoveY < 0)
            lastFacingDirection = Vector2.down;

        return lastFacingDirection;
    }


    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return; 

        Vector2 attackDirection = GetFacingDirection();
        Vector2 attackOrigin = (Vector2)transform.position + (attackDirection * 0.5f);
        
        float attackRange = 1.5f;
        Vector2 boxSize = new Vector2(1.5f, 1.5f);

        Vector2 boxCenter = attackOrigin + attackDirection * (attackRange / 2);

        Gizmos.color = Color.red; 
        Gizmos.DrawWireCube(boxCenter, boxSize); 
    }

    private bool CanAttack()
    {
        if (menuController != null)
        {
            if (menuController.IsDialogueActive() || menuController.IsMenuActive())
            {
                return false;
            }
        }
        return isMovementEnabled; 
    }


    int CheckHealth()
    {
        if (health > healthBefore) return 1;
        if (health < healthBefore) return 2;
        return 0;
    }

    public float Health { set { health = value; } get { return health; } }

    public void SetMovementEnabled(bool isEnabled)
    {
        isMovementEnabled = isEnabled;
    }

    public bool IsMovementEnabled()
    {
        return isMovementEnabled;
    }

    public bool GetFlag(string flagName)
    {
        return playerFlags.ContainsKey(flagName) && playerFlags[flagName] == true;
    }

   
    public void SetFlag(string flagName, bool value)
    {
        if (playerFlags.ContainsKey(flagName))
        {
            if (playerFlags[flagName] != value) 
            {
                playerFlags[flagName] = value;
                UpdateFlagList(flagName, value);
            }
        }
        else
        {
            playerFlags.Add(flagName, value);
            flagList.Add(new PlayerFlag(flagName, value));
        }

        RefreshInspector();
    }

    private void CheckForFlagChanges()
    {
        if (flagList.Count != previousFlagList.Count)
        {
            RefreshDictionary(); 
            SavePreviousFlags();
            return;
        }

        for (int i = 0; i < flagList.Count; i++)
        {
            if (flagList[i].flagName != previousFlagList[i].flagName || flagList[i].value != previousFlagList[i].value)
            {
                RefreshDictionary(); 
                SavePreviousFlags();
                return;
            }
        }
    }

    private void UpdateFlagList(string flagName, bool value)
    {
        foreach (var flag in flagList)
        {
            if (flag.flagName == flagName)
            {
                flag.value = value;
                return;
            }
        }
    }

    private void SavePreviousFlags()
    {
        previousFlagList.Clear();
        foreach (var flag in flagList)
        {
            previousFlagList.Add(new PlayerFlag(flag.flagName, flag.value));
        }
    }

    private void RefreshDictionary()
    {
        playerFlags.Clear();
        foreach (var flag in flagList)
        {
            playerFlags[flag.flagName] = flag.value;
        }
    }

    public void DisableFlag(string flagName)
    {
        if (playerFlags.ContainsKey(flagName))
        {
            playerFlags[flagName] = false; 
            UpdateFlagList(flagName, false); 
            RefreshInspector();
        }
    }


    private void RefreshInspector()
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    public void SetAnimationDirection(Vector2 direction)
    {
        if (_animator != null)
        {
            _animator.MoveX = direction.x;
            _animator.MoveY = direction.y;
        }
    }

    public void AddXP(int amount)
    {
        levelSystem.AddXP(amount);
    }

    public void SetLevelSystem(LevelSystem system)
    {
        this.levelSystem = system;
        levelSystem.OnLevelChanged += LevelSystem_OnLevelChanged;
    }

    private void LevelSystem_OnLevelChanged(object sender, EventArgs e)
    {
        playerSkills.AddSkillPoint();
    }
   
    private void PlayerSkills_OnSkillUnlocked(object sender, PlayerSkills.OnSkillUnlockedEventArgs e)
    {
        switch (e.skill)
        {
            case PlayerSkills.Skills.Health_1:
                this.Health = 120;
                this.maxHealth = 120;
                menuController.SetMaxHealth(maxHealth);
                break;
            case PlayerSkills.Skills.Health_2:
                this.Health = 140;
                this.maxHealth = 140;
                menuController.SetMaxHealth(maxHealth);
                break;
            case PlayerSkills.Skills.Damage:
                this.damageMultiplier = 1.5f;
                break;
            case PlayerSkills.Skills.Speed:
                this.speed = 7;
                break;
        }
    }

    public void Heal(float amount)
    {
        if (health + amount <= maxHealth)
        {
            health += amount;
            menuController.AddHealth(amount);
        }
        else if(health <= maxHealth)
        {
            health = maxHealth;
            menuController.AddHealth(amount);
        }
    }
    public void Damage(float amount)
    {
        menuController.ReduceHealth(amount);
        health -= amount;
    }

    public void AddXp(int amount)
    {
        levelSystem.AddXP(amount);
    }

    public PlayerSkills GetPlayerSkills()
    { return this.playerSkills; }

    public MenuController GetMenuController()
    { return this.menuController; }

    public void StopMovement()
    {
        StopAllCoroutines(); 
        isMoving = false;
        input = Vector2.zero;
        _animator.MoveX = 0;
        _animator.MoveY = 0;
        _animator.IsMoving = false;
    }

}
