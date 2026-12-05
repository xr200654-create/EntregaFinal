using UnityEngine;
using UnityEngine.SceneManagement;

public class MovimientoMariposa : MonoBehaviour
{
    public Transform[] filas; 
    public GameObject[] iconosVidas; 
    public GameObject[] mariposasCuevas; 

    public string nombreEscenaGanar = "Ganaste";
    public string nombreEscenaPerder = "GameOver";

    public float pasoHorizontal = 1f;
    public float limiteX = 6f;

    private int filaActual = 0;
    private bool enNube = false;
    private int vidas;
    private int cuevasCompletadas = 0;

    void Start()
    {
        vidas = iconosVidas.Length;

       
        for (int i = 0; i < mariposasCuevas.Length; i++)
        {
            mariposasCuevas[i].SetActive(false);
        }

        if (filas.Length > 0)
        {
            transform.position = new Vector3(transform.position.x, filas[0].position.y, transform.position.z);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            Subir();
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            Bajar();
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoverHorizontal(-pasoHorizontal);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoverHorizontal(pasoHorizontal);
        }

        if (EsZonaDeAgua())
        {
            if (transform.position.x > limiteX || transform.position.x < -limiteX)
            {
                PerderVidaYReiniciar();
            }
        }
    }

    bool EsZonaDeAgua()
    {
        return filaActual != 0 && filaActual != 4 && filaActual != 8;
    }

    void Subir()
    {
        if (filaActual < filas.Length - 1)
        {
            transform.SetParent(null);
            enNube = false;
            filaActual++;
            transform.position = new Vector3(transform.position.x, filas[filaActual].position.y, transform.position.z);

           
            if (filaActual == 8)
            {
                LlegarACueva();
            }
            else
            {
                RevisarSiHayNube();
            }
        }
    }

    void Bajar()
    {
        if (filaActual > 0)
        {
            transform.SetParent(null);
            enNube = false;
            filaActual--;
            transform.position = new Vector3(transform.position.x, filas[filaActual].position.y, transform.position.z);
            RevisarSiHayNube();
        }
    }

    void MoverHorizontal(float desplazamiento)
    {
        float nuevaX = Mathf.Clamp(transform.position.x + desplazamiento, -limiteX, limiteX);
        transform.position = new Vector3(nuevaX, transform.position.y, transform.position.z);
        RevisarSiHayNube();
    }

    
    void LlegarACueva()
    {
        if (cuevasCompletadas < mariposasCuevas.Length)
        {
            mariposasCuevas[cuevasCompletadas].SetActive(true);
            cuevasCompletadas++;
        }

       
        if (cuevasCompletadas >= mariposasCuevas.Length)
        {
            SceneManager.LoadScene(nombreEscenaGanar);
        }
        else
        {
            
            RegresarAlInicio();
        }
    }

    void RevisarSiHayNube()
    {
        CancelInvoke("ComprobarAgua");
        if (EsZonaDeAgua())
        {
            Invoke("ComprobarAgua", 0.15f);
        }
    }

    void ComprobarAgua()
    {
        if (!enNube && EsZonaDeAgua())
        {
            PerderVidaYReiniciar();
        }
    }

    void PerderVidaYReiniciar()
    {
        CancelInvoke("ComprobarAgua");

        if (vidas > 0)
        {
            vidas--;
            iconosVidas[vidas].SetActive(false);
        }

        
        if (vidas <= 0)
        {
            SceneManager.LoadScene(nombreEscenaPerder);
        }
        else
        {
            RegresarAlInicio();
        }
    }

    void RegresarAlInicio()
    {
        CancelInvoke("ComprobarAgua");
        filaActual = 0;
        enNube = false;
        transform.SetParent(null);
        transform.position = new Vector3(0f, filas[0].position.y, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Nubes"))
        {
            enNube = true;
            transform.SetParent(collision.transform);
        }
        else if (collision.CompareTag("enemigos"))
        {
            PerderVidaYReiniciar();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Nubes") && collision.gameObject.activeInHierarchy && transform.parent == collision.transform)
        {
            transform.SetParent(null);
            enNube = false;
        }
    }
}
