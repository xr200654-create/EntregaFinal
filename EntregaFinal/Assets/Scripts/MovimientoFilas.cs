using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 3f; // Positivo = derecha, Negativo = izquierda
    public float tiempoDeVida = 15f; // Segundos antes de destruirse solo

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        transform.Translate(Vector3.right * velocidad * Time.deltaTime);
    }
}
