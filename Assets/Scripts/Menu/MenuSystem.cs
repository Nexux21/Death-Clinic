using UnityEngine;

public class MenuSystem : MonoBehaviour
{
    [SerializeField] private string escenaNivel = "Nivel";

    // Conéctalo al botón Play: siempre empieza una partida desde cero
    public void Jugar()
    {
        Escenas.IniciarPartida("Nivel");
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
