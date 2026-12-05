using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 3f; 
    public float tiempoDeVida = 15f;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        transform.Translate(Vector3.right * velocidad * Time.deltaTime);
    }
}
