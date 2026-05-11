using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float stopDistance = 0.5f;

    public float speedIncrease = 0.3f;
    public float maxSpeed = 6f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null)
            {
                player = obj.transform;
            }
        }
    }

    void FixedUpdate()
    {
        if (player == null || rb == null) return;

        Vector2 current = rb.position;
        Vector2 target = player.position;

        float distance = Vector2.Distance(current, target);

        if (distance > stopDistance)
        {
            Vector2 direction = (target - current).normalized;
            rb.MovePosition(current + direction * speed * Time.fixedDeltaTime);
        }
    }

    public void AumentarVelocidad()
    {
        speed += speedIncrease;

        if (speed > maxSpeed)
        {
            speed = maxSpeed;
        }

        Debug.Log("Velocidad enemigo: " + speed);
    }
}