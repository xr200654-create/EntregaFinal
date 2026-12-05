using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverAJugar : MonoBehaviour
{
    public void IniciarJuego()
    {
        SceneManager.LoadScene("Juego");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void SalirDelJuego()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego..."); 
    }

    public void Historia()
    {
        SceneManager.LoadScene("Visual Novel");
    }

    public void SiguienteNivel()
    {
        SceneManager.LoadScene("Niveldos");
    }
}
