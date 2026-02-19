using Unity.VisualScripting;
using UnityEngine;

public class CuadradinScript : MonoBehaviour
{


    Vector3 startingPosition;

    float acumulatedTime;
    //Transform myTransform;
    bool Acumulate = true;

    float velocidad;

    public float gravity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;

        //myTransform = GetComponent<Transform>();
        velocidad = 5.0f;

        acumulatedTime = 0.0f;

        gravity = -0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        //myTransform.position  = new Vector3(5.0f, 0.0f,0.0f);
        // Position -> x,y,z
        //transform.position = new Vector3(5.0f, 0.0f, 0.0f);
        // Moverlo -> Concepto de velocidad
        // Estamos cambiando la position a lo largo del tiempo

        velocidad = velocidad + gravity;

        if (Acumulate) { 
            acumulatedTime += Time.deltaTime;
            Debug.Log(acumulatedTime);

        }

        if (acumulatedTime > 10.0f) { 
            Acumulate = false;
        }

        if (Acumulate) { 
            transform.position = new Vector3(transform.position.x, transform.position.y + velocidad * Time.deltaTime, transform.position.z);
        }
        else
        {
            Debug.Log("Objeto detenido");
            Vector3 deltaPosition = transform.position - startingPosition;
            Debug.Log(deltaPosition);
            float distanciaRecorrida = deltaPosition.magnitude;
            float velocidad = distanciaRecorrida / 10.0f;
            Debug.Log($"Velocidad: {velocidad}");

        }
    }
}
