using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float health;
    [SerializeField] private float speed;
    [SerializeField] private float damage;

    private float healthMultiplier = 1;
    private float damageMultiplier = 1;

    [SerializeField] private GameObject target;
    private Rigidbody2D rb;
    private List<Vector3> path; 
    private int currentPathIndex = 0; 
    private AstarGrid pathfinder;

    [SerializeField] private int xpWhenKilled;
    [SerializeField] private int detectionDistance;


    //Attacking
    [SerializeField] private float attackRange = 5; 
    [SerializeField] private float attackSpeedMultiplier = 3f; 
    [SerializeField] private GameObject explosionPrefab; 

    public bool isAttacking = false;
    public float attackDuration = 0.5f; 
    private float attackTimer = 0f;

    //Repell after attack
    public bool isRepelling = false;
    private float repellingTimer = 0f; 
    private float repellingTime = 0.5f;
    private Vector2 repellPosition;

    [SerializeField] private GameObject damageTextPrefab; 

    [SerializeField] private GameObject droppedItem; 
    [SerializeField] private ItemBase itemBase;

    [SerializeField] private float dropRate = 0.5f;


    void Start()
    {
        CalculateDifficulty();
        this.health *= healthMultiplier;
        target = GameObject.FindWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        pathfinder = FindObjectOfType<AstarGrid>(); 
        InvokeRepeating(nameof(UpdatePath), 0f, 1f); 
        Debug.Log("nu den start");
    }

    void FixedUpdate()
    {   
        bool isWithinDetectionRange = Vector2.Distance(transform.position, target.transform.position) <= detectionDistance;
        if(isWithinDetectionRange){
            if(isRepelling){
                RepellingMove();
            }
            else if (isAttacking) 
            {
                AttackMove(); 
            }
            if (CanSeePlayer() || pathfinder == null) 
                if (Vector2.Distance(transform.position, target.transform.position) < attackRange)
                {
                    if(isAttacking == false && isRepelling == false){
                        isAttacking = true;
                        attackTimer = attackDuration;
                    }
                }
                else
                {
                    MoveStraightToPlayer();
                }
            else 
                FollowPath();
        }
    }

    private void AttackMove()
    {

        Vector2 targetPosition = target.transform.position;
        Vector2 currentPosition = transform.position;
        Vector2 direction = (targetPosition - currentPosition).normalized;
        FlipSprite(direction.x);

        rb.velocity = direction * speed * attackSpeedMultiplier; 
        
        attackTimer -= Time.fixedDeltaTime;
        if (attackTimer <= 0) 
        {
            isAttacking = false; 
        }
    }

    private void RepellingMove()
    {

        Vector2 targetPosition = target.transform.position;
        Vector2 currentPosition = transform.position;
        Vector2 direction = (currentPosition - repellPosition).normalized; 

        rb.velocity = direction * speed; 
        

        repellingTimer -= Time.fixedDeltaTime;
        if (repellingTimer <= 0) 
        {
            isRepelling = false;
        }
    }
    private void MoveStraightToPlayer()
    {
        Vector2 targetPosition = target.transform.position;
        Vector2 currentPosition = transform.position;
        Vector2 direction = (targetPosition - currentPosition).normalized;
        rb.velocity = direction * speed;
        Debug.Log(direction.x);
        FlipSprite(direction.x);

    }
    private void FlipSprite(float direction){
        if (direction > 0){
            Debug.Log("right");
            gameObject.transform.rotation = Quaternion.Euler(0, 180, 0); 
        }
        else if (direction < 0){
            Debug.Log("left");
              gameObject.transform.rotation = Quaternion.Euler(0, 0, 0); 
        }
    }

    private bool CanSeePlayer()
    {
        if (target == null) return false;
        Vector2 direction = (target.transform.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, target.transform.position);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, LayerMask.GetMask("SolidObjects", "SolidObjects3"));
        return hit.collider == null; 
    }


    private void UpdatePath()
    {
        if (target == null || pathfinder == null) return;
        path = pathfinder.FindPath(transform.position, target.transform.position);
        currentPathIndex = 0;
    }

    private void FollowPath()
    {
        if (path == null || path.Count == 0) return;
        Vector2 targetPosition = path[currentPathIndex];
        Vector2 currentPosition = transform.position;
        Vector2 direction = (targetPosition - currentPosition).normalized;
        rb.velocity = direction * speed;

        if (Vector2.Distance(currentPosition, targetPosition) < 0.1f)
        {
            currentPathIndex++;
            if (currentPathIndex >= path.Count) 
            {
                path = null; 
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
           
           
            if(isAttacking){

                GameObject damageTextInstance = null;
                PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();

                float damageCalculated = CalculateDamage(playerController);


                damageTextInstance = ShowDamageText(damageCalculated, collision.transform.position);

                isRepelling = true;
                isAttacking = false;
                repellingTimer = repellingTime;
                repellPosition = target.transform.position;
                collision.gameObject.GetComponent<PlayerController>().Damage(damageCalculated);
               
               
            }

        }
    }
     private GameObject ShowDamageText(float damage, Vector3 position)
    {
        if (damageTextPrefab != null)
        {
            GameObject damageTextInstance = Instantiate(damageTextPrefab, position, Quaternion.identity);
            TextMeshPro textComponent = damageTextInstance.GetComponent<TextMeshPro>();

            if (textComponent != null)
            {
                textComponent.text = damage.ToString("F2");
            }

            return damageTextInstance; 
        }
        return null;
    }
   public bool TakeDamage(float damage){
     
       this.health -= damage;
       bool killedEnemy = (health <= 0f);


       if(killedEnemy && Random.value <= dropRate){
           GameObject spawnedObject = Instantiate(droppedItem, transform.position, Quaternion.identity);
           spawnedObject.GetComponent<Item>().itemBase = this.itemBase;
           spawnedObject.GetComponent<SpriteRenderer>().sprite = this.itemBase.icon;
           spawnedObject.GetComponent<DropedItem>().SetInventoryController(target.GetComponent<PlayerController>().inventoryController);
       }

       return killedEnemy;

   }

    public int GetXpWhenKilled()
    { return xpWhenKilled; }

    private float CalculateDamage(PlayerController playerController)
    {
        float damage = this.damage;
        float totalArmor = 0f;
        float S = 70;
 
        foreach (ArmorBase armor in playerController.GetMenuController().GetArmorItems())
        {
            if(armor != null)
            {
                totalArmor += armor.protection;
            }
        }
        // Formular of calcualting damge: damgemultiplier = 1 / (1 + armorvalue/Scalingfactor))
        damage *= 1 / (1 + totalArmor / S);
        return damage * damageMultiplier;
    }

    private void CalculateDifficulty()
    {
        int diff = GameInfo.Difficulty;

        if (diff == null) diff = 1;

        switch(diff)
        {
            case 0:
                healthMultiplier = 1f;
                damageMultiplier = 1f;
                break;
            case 1:
                healthMultiplier = 2f;
                damageMultiplier = 1.5f;
                break;
            case 2:
                healthMultiplier = 3f;
                damageMultiplier = 2f;
                break;
        }
    }
}
