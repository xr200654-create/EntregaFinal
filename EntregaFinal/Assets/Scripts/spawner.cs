using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject[] prefabs; // Arrastra aquí los enemigos o nubes de esta fila
    public float tiempoInicio = 0.5f; // Cuándo sale el primero
    public float tiempoEntreSpawns = 2.5f; // Cada cuántos segundos se repite
    public float velocidadFila = 3f; // Negativo para ir a la izquierda

    void Start()
    {
        InvokeRepeating("GenerarObjeto", tiempoInicio, tiempoEntreSpawns);
    }

    void GenerarObjeto()
    {
        if (prefabs.Length == 0) return;

        int indiceAleatorio = Random.Range(0, prefabs.Length);
        GameObject nuevo = Instantiate(prefabs[indiceAleatorio], transform.position, Quaternion.identity);

        nuevo.GetComponent<Movimiento>().velocidad = velocidadFila;
    }
}