using UnityEngine;

public class Fruit : MonoBehaviour
{
    [SerializeField] private int slowness = 3;
    [SerializeField] private Vector2 spawnArea = new Vector2(22, 10);

    private void Start()
    {
        MoveToRandomPosition();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            GameLogic playerLogic = other.GetComponent<GameLogic>();

            if (player != null)
            {
                player.PenalizarVelocidad();
            }

            if (playerLogic != null)
            {
                playerLogic.Recolectar();
            }

            MoveToRandomPosition();
        }
    }

    void MoveToRandomPosition()
    {
        float x = Random.Range(-spawnArea.x, spawnArea.x);
        float y = Random.Range(-spawnArea.y, spawnArea.y);
        transform.position = new Vector2(x, y);
    }
}