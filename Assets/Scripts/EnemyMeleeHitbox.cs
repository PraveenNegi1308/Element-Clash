using UnityEngine;

public class EnemyMeleeHitbox : MonoBehaviour
{
    public int damage = 10;
    public elements.ElementType enemyElement;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage, enemyElement);
        }
    }
}
