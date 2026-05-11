using UnityEngine;
using TMPro;

public class GameLogic : MonoBehaviour
{
    [SerializeField] private int frutasRecolectadas;
    [SerializeField] private int puntos;
    [SerializeField] private TextMeshProUGUI puntosText;
    [SerializeField] public Stamina stamina;

    void Start()
    {
        frutasRecolectadas = 0;
        puntos = 0;

        if (stamina != null)
            stamina.ChangeStamina(frutasRecolectadas);

        ActualizarPuntosUI();
    }

    public void Recolectar()
    {
        frutasRecolectadas++;

        if (stamina != null)
            stamina.ChangeStamina(frutasRecolectadas);

        Debug.Log("Frutas actuales: " + frutasRecolectadas);
    }

    public bool TieneFrutas()
    {
        return frutasRecolectadas > 0;
    }

    public void GastarFruta()
    {
        if (frutasRecolectadas <= 0)
        {
            Debug.Log("No tienes frutas para disparar");
            return;
        }

        frutasRecolectadas--;

        if (stamina != null)
            stamina.ChangeStamina(frutasRecolectadas);

        Debug.Log("Frutas restantes: " + frutasRecolectadas);
    }

    public int ObtenerFrutas()
    {
        return frutasRecolectadas;
    }

    public void SumarPuntos(int cantidad)
    {
        puntos += cantidad;
        Debug.Log("Puntos: " + puntos);
        ActualizarPuntosUI();
    }

    void ActualizarPuntosUI()
    {
        if (puntosText != null)
            puntosText.text = "Puntos: " + puntos;
    }
}