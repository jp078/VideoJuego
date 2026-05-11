using UnityEngine;
using UnityEngine.UI;

public class Stamina : MonoBehaviour
{
    [SerializeField]
    public Image stamina;

    [SerializeField]
    public Sprite[] listaStaminas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //para stamina inicial usar stamina5 en negro
        //stamina.sprite = listaStaminas[3];
        stamina.sprite = listaStaminas[5];
        stamina.color = new Color(0, 0, 0, 1);

        //cada que pasemos de inicial a otro, cambiar color a blanco
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeStamina(int frutas)
    {
        if (frutas == 0){
            stamina.sprite = listaStaminas[5];
            stamina.color = new Color(0, 0, 0, 1);
        }else if (frutas == 1 || frutas == 2){
            stamina.sprite = listaStaminas[0];
            stamina.color = new Color(255, 255, 255, 1);
        }else if (frutas == 3 || frutas == 4){
            stamina.sprite = listaStaminas[1];
        }else if (frutas == 5 || frutas == 6){
            stamina.sprite = listaStaminas[2];
        }else if (frutas == 7 || frutas == 8){
            stamina.sprite = listaStaminas[3];
        }else if (frutas == 9){
            stamina.sprite = listaStaminas[4];
        }else if (frutas == 10){
            stamina.sprite = listaStaminas[5];
        }
    }
}