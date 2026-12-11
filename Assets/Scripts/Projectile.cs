using UnityEngine;
using static elements;

public class Projectile : MonoBehaviour
{
    public enum Owner
    {
        Player,
        Enemy
    }

    public Owner owner;

    public float speed = 10f;
    public int damage;
    public ElementType element;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init(Vector2 dir, ElementType elem, int dmg, Owner projectileOwner)
    {
        element = elem;
        damage = dmg;
        owner = projectileOwner;

        Debug.Log($"[Init] Owner={owner}, Damage={damage}, Element={element}");

        rb.linearVelocity = dir.normalized * speed;
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (owner == Owner.Player)
        {
            EnemyController enemy = other.GetComponentInParent<EnemyController>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage, element);
                Destroy(gameObject);
            }
        }
        else if (owner == Owner.Enemy)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage, element);
                Destroy(gameObject);
            }
        }
    }
}
