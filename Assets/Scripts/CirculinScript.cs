using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CirculinScript : MonoBehaviour
{
    PlayerInput playerInput;
    [Header("Parameters")]
    [SerializeField] float s0x;
    [SerializeField]  float s0y;
    [SerializeField] float v0x;
    [SerializeField] float v0y;
    [SerializeField] float velocity;
    [SerializeField] float angle;
    [SerializeField] float ax;
    [SerializeField] float ay;
    [Range(0f, 10.0f)] 
    public float t;
    [SerializeField] 
    bool push = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        //Acelecarión nula en el eje X
        ax = 0.0f;  
        //Aceleración constante por la gravedad (-9.8 m/s^2)
        ay = -9.8f; //m/s^2
        //Posición inicial en X
        s0x = transform.position.x;
        //Posición inicial en Y
        s0y = transform.position.y;
        //Velocidad inicial en el eje X, circulin corre
        v0x =  velocity * Mathf.Cos(angle * Mathf.Deg2Rad); //m/s
        //Velocidad inicial en el eje Y nula, aún está tocando el suelo (por suerte)
        v0y =  velocity * Mathf.Sin(angle * Mathf.Deg2Rad); ;
        //Tiempo inicial
        t = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (push) { 
            t = Time.deltaTime + t;

            //Calcular nuevas posiciones, solamente eso :)
            float sx = mru(t);
            float sy = mrua(t);

            transform.position = new Vector3(sx, sy, transform.position.z);
        }
    }

    //Función que calcula la nueva posición en el eje X (MRU)
    float mru(float t)
    {
        return s0x + v0x * t;
    }

    float mrua(float t)
    {
        return s0y + v0y * t + 0.5f * ay * (t * t);
    }

    public void PushCirculin(InputAction.CallbackContext context)
    {
        push = !push;
    }
}
