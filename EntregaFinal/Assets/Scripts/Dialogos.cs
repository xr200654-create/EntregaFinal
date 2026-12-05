using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Dialogos : MonoBehaviour
{
    [Header("Elementos de Texto")]
    public TextMeshProUGUI textoPantalla;
    public TextMeshProUGUI textoNombre;

    [Header("Personajes en Escena (UI Images)")]
    public Image personajeIzquierda;
    public Image personajeDerecha;
    public Image personajeCentro; 

    [Header("Configuración de cada Diálogo")]
    public string[] nombres;
    [TextArea(3, 5)]
    public string[] frases;
    public Sprite[] expresionIzquierda;
    public Sprite[] expresionDerecha;
    public Sprite[] expresionCentro; 
    public int[] quienHabla;

    [Header("Cambio de Nivel")]
    public string siguienteEscena = "Niveldos";

    private int indiceActual = 0;

    private Vector3 escalaBaseIzq;
    private Vector3 escalaBaseDer;
    private Vector3 escalaBaseCen;


    void Start()
    {
        if (personajeIzquierda != null) escalaBaseIzq = personajeIzquierda.transform.localScale;
        if (personajeDerecha != null) escalaBaseDer = personajeDerecha.transform.localScale;
        if (personajeCentro != null) escalaBaseCen = personajeCentro.transform.localScale;

        ActualizarDialogo();
    }


    public void SiguienteFrase()
    {
        indiceActual++;

        if (indiceActual < frases.Length)
        {
            ActualizarDialogo();
        }
        else
        {
            SceneManager.LoadScene(siguienteEscena);
        }
    }

    void ActualizarDialogo()
    {
        textoPantalla.text = frases[indiceActual];
        if (textoNombre != null && indiceActual < nombres.Length)
        {
            textoNombre.text = nombres[indiceActual];
        }

       
        if (personajeIzquierda != null && indiceActual < expresionIzquierda.Length && expresionIzquierda[indiceActual] != null)
            personajeIzquierda.sprite = expresionIzquierda[indiceActual];

        if (personajeDerecha != null && indiceActual < expresionDerecha.Length && expresionDerecha[indiceActual] != null)
            personajeDerecha.sprite = expresionDerecha[indiceActual];

        if (personajeCentro != null && indiceActual < expresionCentro.Length && expresionCentro[indiceActual] != null)
            personajeCentro.sprite = expresionCentro[indiceActual];

       
        if (indiceActual < quienHabla.Length)
        {
            int hablante = quienHabla[indiceActual];

            if (personajeCentro != null)
            {
               
                personajeCentro.gameObject.SetActive(hablante == 3);
            }

            ResaltarPersonaje(personajeIzquierda, escalaBaseIzq, hablante == 1);
            ResaltarPersonaje(personajeDerecha, escalaBaseDer, hablante == 2);
            ResaltarPersonaje(personajeCentro, escalaBaseCen, hablante == 3);
        }


    }

    void ResaltarPersonaje(Image personaje, Vector3 escalaOriginal, bool estaHablando)
    {
        if (personaje == null) return;

        if (estaHablando)
        {
            personaje.transform.localScale = escalaOriginal * 1.1f; 
            personaje.color = Color.white;
        }
        else
        {
            personaje.transform.localScale = escalaOriginal * 0.95f; 
            personaje.color = new Color(0.75f, 0.75f, 0.75f, 1f);
        }
    }

}
