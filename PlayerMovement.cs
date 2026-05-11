using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions inputActions;

    public float xMin = -23f, xMax = 23f;
    public float yMin = -9f, yMax = 9f;

    public float velocidadBase = 30f;  
    private float velocidadActual;

    public float recuperacion = 10f;    
    public float penalizacion = 5f;     

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Start()
    {
        velocidadActual = velocidadBase;
    }

    void Update()
    {
        Vector2 desplazamiento = inputActions.Player.Move.ReadValue<Vector2>();

        transform.Translate(desplazamiento * Time.deltaTime * velocidadActual, Space.World);

        if (velocidadActual < velocidadBase)
        {
            velocidadActual += recuperacion * Time.deltaTime;

            if (velocidadActual > velocidadBase)
                velocidadActual = velocidadBase;
        }
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, xMin, xMax);
        pos.y = Mathf.Clamp(pos.y, yMin, yMax);
        transform.position = pos;
    }

    public void PenalizarVelocidad()
    {
        velocidadActual -= penalizacion;

        if (velocidadActual < 10f) 
            velocidadActual = 10f;
    }
}