using UnityEngine;

public class MenuSystem : MonoBehaviour
{
    public void Jugar()
    {
        Escenas.CargarEscena("Nivel");
    }
    public void Retry()
    {
        Escenas.CargarEscena("Nivel");
    }
    public void Menu()
    {
        Escenas.CargarEscena("Menu");
    }
    public void SalirJuego()
    {
        Application.Quit();
    }
}
