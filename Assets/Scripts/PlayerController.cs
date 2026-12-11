using System.Collections;
using UnityEngine;
using static elements;
using static Projectile;
using UnityEngine.UI;
using Unity.Multiplayer.Center.Common;

public class PlayerController : MonoBehaviour
{
    public Transform firepoint;

    public GameObject FireProjectile;
    public GameObject WaterProjectile;
    public GameObject GrassProjectile;

    public Collider2D meleeHitbox;

    public float moveSpeed = 5f;
    public float meleeDuration = 0.2f;

    public int health;
    public int MaxHealth = 100;
    public int CurrentHealth => health;
    


    public Slider hpBar;

    public ElementType selectedElement = ElementType.Fire;

    Rigidbody2D rb;
    Animator animator;
    Vector2 moveInput;

    void Start()
    {
        health = MaxHealth;
        hpBar.maxValue = MaxHealth;
        hpBar.value = health;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        MovementInput();

        if (Input.GetMouseButtonDown(0))
            Shoot();

        if (Input.GetKeyDown(KeyCode.Space))
            StartCoroutine(MeleeAttack());

        ChangeElement();
    }

    void ChangeElement()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            selectedElement = ElementType.Fire;
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            selectedElement = ElementType.Water;
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            selectedElement = ElementType.Grass;
    }



    void MovementInput()
    {
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        animator.SetFloat("Speed", moveInput.sqrMagnitude);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    IEnumerator MeleeAttack()
    {
        animator.SetTrigger("Kick");
        meleeHitbox.enabled = true;
        yield return new WaitForSeconds(meleeDuration);
        meleeHitbox.enabled = false;
    }

    void Shoot()
    {
        GameObject prefab = FireProjectile;

        if (selectedElement == ElementType.Water)
            prefab = WaterProjectile;
        else if (selectedElement == ElementType.Grass)
            prefab = GrassProjectile;

        GameObject proj = Instantiate(prefab, firepoint.position, Quaternion.identity);

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        Vector2 dir = (mouseWorld - firepoint.position).normalized;

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
        {
            p.Init(dir, selectedElement, 1, Owner.Player);
        }
    }




    public void TakeDamage(int damage, ElementType enemyElement)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, MaxHealth);
        hpBar.value = health;

        if (health <= 0)
        {
            // Handle player death (not implemented here)
            Debug.Log("Player has died!");
        }
        Debug.Log("Player HP: " + health);
    }
}
