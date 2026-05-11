using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject tierraPrefab;
    public Transform firePoint;
    public float projectileSpeed = 10f;

    private GameLogic gameLogic;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        gameLogic = GetComponent<GameLogic>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        Debug.Log("PlayerShoot iniciado");
        Debug.Log("GameLogic: " + gameLogic);
        Debug.Log("TierraPrefab: " + tierraPrefab);
        Debug.Log("FirePoint: " + firePoint);
        Debug.Log("SpriteRenderer: " + spriteRenderer);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Presionaste espacio");
            Disparar();
        }
    }

    void Disparar()
    {
        if (gameLogic == null)
        {
            Debug.LogError("Falta GameLogic");
            return;
        }

        if (tierraPrefab == null)
        {
            Debug.LogError("Falta Tierra Prefab");
            return;
        }

        if (firePoint == null)
        {
            Debug.LogError("Falta FirePoint");
            return;
        }

        if (!gameLogic.TieneFrutas())
        {
            Debug.Log("No tienes frutas para disparar");
            return;
        }

        GameObject tierra = Instantiate(tierraPrefab, firePoint.position, Quaternion.identity);

        if (tierra == null)
        {
            Debug.LogError("No se creó la bala");
            return;
        }

        Rigidbody2D rb = tierra.GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("La Tierra no tiene Rigidbody2D");
            return;
        }

        float direction = 1f;

        if (spriteRenderer != null && spriteRenderer.flipX)
            direction = -1f;

        rb.linearVelocity = new Vector2(direction * projectileSpeed, 0f);

        Debug.Log("Bala disparada");
        gameLogic.GastarFruta();
    }
}