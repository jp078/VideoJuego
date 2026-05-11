using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameObject[] hearts;
    public GameObject gameOverUI;

    private int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = hearts.Length;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("Vida restante: " + currentHealth);

        if (currentHealth >= 0 && currentHealth < hearts.Length && hearts[currentHealth] != null)
        {
            hearts[currentHealth].SetActive(false);
        }

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isDead = true;
        Debug.Log("GAME OVER");

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
            movement.enabled = false;

        Time.timeScale = 0f;
    }
}