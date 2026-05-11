using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 1;
    public float attackCooldown = 1f;

    private float lastAttackTime;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other == null) return;
        if (!other.CompareTag("Player")) return;

        if (Time.time < lastAttackTime + attackCooldown) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
            lastAttackTime = Time.time;
            Debug.Log("El enemigo atacó");
        }
    }
}