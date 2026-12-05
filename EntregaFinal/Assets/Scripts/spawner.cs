using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject[] prefabs; 
    public float tiempoInicio = 0.5f; 
    public float tiempoEntreSpawns = 2.5f; 
    public float velocidadFila = 3f; 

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