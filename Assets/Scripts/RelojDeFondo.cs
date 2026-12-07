using UnityEngine;

// Mantiene corriendo el tiempo y el oxígeno cuando el Temporizador / Oxigeno
// no están en la escena actual (por ejemplo, dentro de un minijuego).
// Se crea solo al arrancar el juego y sobrevive a los cambios de escena.
// Si la escena sí tiene su Temporizador u Oxigeno, ellos mandan y este no hace nada.
public class RelojDeFondo : MonoBehaviour
{
    // Solo corre mientras hay una partida en marcha
    private static bool corriendo;

    // Configuración que registra el Temporizador al iniciar
    private static bool hayTiempo;
    private static float aceleracionTiempo;
    private static float velocidadMaximaTiempo = 1f;
    private static string gameOverTiempo = "GameOver";

    // Configuración que registra el Oxigeno al iniciar
    private static bool hayOxigeno;
    private static float consumoOxigeno;
    private static string gameOverOxigeno = "GameOver";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        corriendo = false;
        hayTiempo = false;
        hayOxigeno = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Crear()
    {
        GameObject go = new GameObject("RelojDeFondo");
        DontDestroyOnLoad(go);
        go.AddComponent<RelojDeFondo>();
    }

    // --- Lo llaman el Temporizador y el Oxigeno al arrancar ---

    public static void RegistrarTiempo(float aceleracionPorMinijuego, float velocidadMaxima, string escenaGameOver)
    {
        hayTiempo = true;
        aceleracionTiempo = aceleracionPorMinijuego;
        velocidadMaximaTiempo = velocidadMaxima;
        gameOverTiempo = escenaGameOver;
        corriendo = true;
    }

    public static void RegistrarOxigeno(float consumoPorSegundo, string escenaGameOver)
    {
        hayOxigeno = true;
        consumoOxigeno = consumoPorSegundo;
        gameOverOxigeno = escenaGameOver;
        corriendo = true;
    }

    // Lo llama Escenas al ganar, perder, ir al menú o empezar de nuevo
    public static void Parar()
    {
        corriendo = false;
    }

    void Update()
    {
        if (!corriendo) return;

        AvanzarTiempo();
        if (!corriendo) return; // si el tiempo terminó la partida, no seguimos

        AvanzarOxigeno();
    }

    void AvanzarTiempo()
    {
        // Si la escena tiene su propio Temporizador, él se encarga
        if (!hayTiempo || Temporizador.Instancia != null) return;
        if (!Escenas.TieneTiempoGuardado) return;

        float velocidad = Mathf.Min(velocidadMaximaTiempo,
                                    1f + aceleracionTiempo * Escenas.MinijuegosCompletados);
        float restante = Escenas.TiempoGuardado - Time.deltaTime * velocidad;

        if (restante <= 0f)
        {
            Escenas.GuardarTiempo(0f);
            Escenas.IrAGameOver(gameOverTiempo);
            return;
        }

        Escenas.GuardarTiempo(restante);
    }

    void AvanzarOxigeno()
    {
        // Si la escena tiene su propio Oxigeno, él se encarga
        if (!hayOxigeno || Oxigeno.Instancia != null) return;
        if (!Escenas.TieneOxigenoGuardado) return;

        float restante = Escenas.OxigenoGuardado - consumoOxigeno * Time.deltaTime;

        if (restante <= 0f)
        {
            Escenas.GuardarOxigeno(0f, Escenas.RecargasGuardadas);
            Escenas.IrAGameOver(gameOverOxigeno);
            return;
        }

        Escenas.GuardarOxigeno(restante, Escenas.RecargasGuardadas);
    }
}
