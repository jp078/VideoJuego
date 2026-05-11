using UnityEngine;

public class TierraProjectile : MonoBehaviour
{
    public float lifeTime = 2f;
    private bool hitSomething = false;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hitSomething) return;

        if (other.CompareTag("Enemy"))
        {
            hitSomething = true;

            EnemyMove enemy = other.GetComponent<EnemyMove>();
            if (enemy != null)
            {
                enemy.AumentarVelocidad();
            }

            GameLogic logic = FindFirstObjectByType<GameLogic>();
            if (logic != null)
            {
                logic.SumarPuntos(10);
            }

            Destroy(gameObject);
        }
    }
}