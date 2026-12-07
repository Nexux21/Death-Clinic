using UnityEngine;

public class MenuSystem : MonoBehaviour
{
    [SerializeField] private string escenaNivel = "Nivel";

    // Conéctalo al botón Play: siempre empieza una partida desde cero
    public void Continuar()
    {
        Escenas.IniciarPartida("Nivel");
    }
    public void Jugar()
    {
        Escenas.IniciarPartida("Indicaciones");
    }
    public void Retry()
    {
        Escenas.IniciarPartida("Nivel");
    }
    public void Menu()
    {
        Escenas.IniciarPartida("Menu");
    }
    public void SalirJuego()
    {
        Application.Quit();
    }
}
