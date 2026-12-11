using UnityEngine;
using static elements;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 100;
    public int health;
    public int meleeDamage = 10;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float chaseRange = 8f;
    public float shootRange = 5f;
    public float retreatRange = 1.5f;

    [Header("Combat")]
    public float shootCooldown = 1.5f;
    float shootTimer;

    public float meleeCooldown = 1f;
    float meleeTimer;

    [Header("Element")]
    public ElementType elementEnemy = ElementType.Fire;

    [Header("References")]
    public Transform firePoint;
    public GameObject fireProjectile;
    public GameObject waterProjectile;
    public GameObject grassProjectile;

    Rigidbody2D rb;
    Animator animator;
    Transform player;
    public Slider healthBar;
   
    public int CurrentHealth => health;



    int strafeDir = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        health = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }

        shootTimer = shootCooldown;
        meleeTimer = meleeCooldown;


        if (player == null)
            Debug.LogError("Player not found! Check Player tag.");
    }

    void Update()
    {
        if (player == null) return;

        meleeTimer -= Time.deltaTime;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > chaseRange)
            Idle();
        else if (distance > shootRange)
            ChasePlayer();
        else if (distance > retreatRange)
        {
            StrafePlayer();
            ShootTimer();
        }
        else
        {
            DoMeleeAttack();
        }
    }

    // ---------------- MOVEMENT ----------------
    void ChasePlayer()
    {
        Move((player.position - transform.position).normalized);
    }

    void StrafePlayer()
    {
        Vector2 toPlayer = (player.position - transform.position).normalized;
        Vector2 strafe = Vector2.Perpendicular(toPlayer) * strafeDir;
        Move(strafe);

        if (Random.value < 0.01f)
            strafeDir *= -1;
    }

    void Move(Vector2 dir)
    {
        rb.MovePosition(rb.position + dir * moveSpeed * Time.deltaTime);
        animator.SetFloat("Speed", 1f);
    }

    void Idle()
    {
        animator.SetFloat("Speed", 0f);
    }

    // ---------------- SHOOTING ----------------
    void ShootTimer()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            ShootAtPlayer();
            shootTimer = shootCooldown;
        }
    }

    // ---------------- MELEE ATTACK ----------------
    void DoMeleeAttack()
    {
        Idle();

        if (meleeTimer > 0f)
            return;

        meleeTimer = meleeCooldown;

        animator.SetTrigger("Attack");   // ?? PLAY ANIMATION
    }

    // Called by animation event
    public void DealMeleeDamage()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= retreatRange + 0.3f)
        {
            player.GetComponent<PlayerController>()?.TakeDamage(meleeDamage, elementEnemy);
        }
    }

    // ---------------- DAMAGE ----------------
    public void TakeDamage(int damage)
    {
        // Forward to elemental version (default / neutral)
        TakeDamage(damage, ElementType.Fire);
    }

    public void TakeDamage(int damage, ElementType attacker)
    {
        float multiplier = 1f;

        if (attacker == ElementType.Fire && elementEnemy == ElementType.Grass)
            multiplier = 1.5f;
        else if (attacker == ElementType.Water && elementEnemy == ElementType.Fire)
            multiplier = 1.5f;
        else if (attacker == ElementType.Grass && elementEnemy == ElementType.Water)
            multiplier = 1.5f;
        else if (attacker == elementEnemy)
            multiplier = 0.5f;

        int finalDamage = Mathf.RoundToInt(damage * multiplier);

        health = Mathf.Clamp(health - finalDamage, 0, maxHealth);


        if (healthBar != null)
            healthBar.value = health;

        Debug.Log($"Enemy took {finalDamage} damage ({attacker}) | HP: {health}");

        if (health <= 0)
            Destroy(gameObject);
    }


    void ShootAtPlayer()
    {
        if (firePoint == null) return;

        GameObject prefab = GetProjectileByElement();
        if (prefab == null) return;

        Vector2 dir = (player.position - firePoint.position).normalized;

        GameObject proj = Instantiate(prefab, firePoint.position, Quaternion.identity);

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
            p.Init(dir, elementEnemy, 1, Projectile.Owner.Enemy);
    }

    GameObject GetProjectileByElement()
    {
        if (elementEnemy == ElementType.Fire) return fireProjectile;
        if (elementEnemy == ElementType.Water) return waterProjectile;
        if (elementEnemy == ElementType.Grass) return grassProjectile;

        return null;
    }

}
