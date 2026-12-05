using UnityEngine;

public class MenuSystem : MonoBehaviour
{
    public void Jugar()
    {
        Escenas.CargarEscena("Nivel");
    }

    public void SalirJuego()
    {
        Application.Quit();
    }
}
