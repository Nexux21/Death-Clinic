using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Escenas
{
    private static string escenaAnterior;
    private static string zonaPendiente;
    private static string ultimoNivel;
    private static HashSet<string> zonasCompletadas = new HashSet<string>();
    private static HashSet<string> huesosDestruidos = new HashSet<string>();
    private static Dictionary<string, DepositoOrgano> organosDepositados =
        new Dictionary<string, DepositoOrgano>();

    // Dónde quedó un órgano depositado
    public struct DepositoOrgano
    {
        public string idBandeja;
        public Vector3 posicion;
    }

    // Recursos que persisten entre escenas (-1 = sin guardar)
    private static float tiempoGuardado = -1f;
    private static float oxigenoGuardado = -1f;
    private static int recargasGuardadas = -1;

    // Se ejecuta SIEMPRE al darle Play, aunque Reload Domain esté desactivado
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        ReiniciarProgreso();
        ultimoNivel = null;
    }

    // Borra todo el progreso del nivel (zonas, huesos, tiempo y oxígeno)
    public static void ReiniciarProgreso()
    {
        escenaAnterior = null;
        zonaPendiente = null;
        zonasCompletadas.Clear();
        huesosDestruidos.Clear();
        organosDepositados.Clear();

        tiempoGuardado = -1f;
        oxigenoGuardado = -1f;
        recargasGuardadas = -1;

        RelojDeFondo.Parar();
    }

    // --- Carga segura de escenas ---

    // Carga una escena y avisa (sin romper el juego) si no se puede.
    // Devuelve true si la carga empezó bien.
    public static bool CargarEscena(string nombre)
    {
        try
        {
            if (string.IsNullOrEmpty(nombre))
                throw new ArgumentException("El nombre de la escena está vacío.");

            if (!Application.CanStreamedLevelBeLoaded(nombre))
                throw new ArgumentException("La escena '" + nombre +
                    "' no está en Build Profiles (Scenes In Build) o el nombre no coincide.");

            SceneManager.LoadScene(nombre);
            return true;
        }
        catch (ArgumentException ex)
        {
            Debug.LogError("[Escenas] No se pudo cargar la escena: " + ex.Message);
            return false;
        }
    }

    // Ir a otra escena recordando de dónde vengo y qué zona la activó
    public static void IrAEscena(string escenaDestino, string idZona)
    {
        escenaAnterior = SceneManager.GetActiveScene().name;
        zonaPendiente = idZona;

        // Si la escena no existe, nos quedamos donde estamos sin dejar datos a medias
        if (!CargarEscena(escenaDestino))
        {
            escenaAnterior = null;
            zonaPendiente = null;
        }
    }

    // Volver a la escena anterior, marcando la zona como completada
    public static void Volver()
    {
        if (string.IsNullOrEmpty(escenaAnterior))
        {
            Debug.LogWarning("No hay escena anterior a la que volver.");
            return;
        }

        string zonaCompletada = zonaPendiente;
        if (!string.IsNullOrEmpty(zonaCompletada))
        {
            zonasCompletadas.Add(zonaCompletada);
            EventosJuego.LanzarCompletarMinijuego(zonaCompletada);
        }

        string destino = escenaAnterior;
        escenaAnterior = null;
        zonaPendiente = null;
        CargarEscena(destino);
    }

    public static bool EstaCompletada(string idZona)
    {
        return zonasCompletadas.Contains(idZona);
    }

    // Cuántos minijuegos (zonas) se han completado en esta partida
    public static int MinijuegosCompletados => zonasCompletadas.Count;

    // --- Huesos ---
    // La clave incluye el nombre de la escena para que no se mezclen entre niveles

    public static void RegistrarHuesoDestruido(string idHueso)
    {
        huesosDestruidos.Add(SceneManager.GetActiveScene().name + "/" + idHueso);
    }

    public static bool HuesoYaDestruido(string idHueso)
    {
        return huesosDestruidos.Contains(SceneManager.GetActiveScene().name + "/" + idHueso);
    }

    // --- Órganos depositados ---
    // Se guarda en qué bandeja y en qué posición quedó cada órgano

    public static void RegistrarOrganoDepositado(string idOrgano, string idBandeja, Vector3 posicion)
    {
        organosDepositados[SceneManager.GetActiveScene().name + "/" + idOrgano] =
            new DepositoOrgano { idBandeja = idBandeja, posicion = posicion };
    }

    public static bool TryObtenerDeposito(string idOrgano, out DepositoOrgano deposito)
    {
        return organosDepositados.TryGetValue(
            SceneManager.GetActiveScene().name + "/" + idOrgano, out deposito);
    }

    // --- Tiempo ---

    public static bool TieneTiempoGuardado => tiempoGuardado > 0f;
    public static float TiempoGuardado => tiempoGuardado;
    public static void GuardarTiempo(float valor) { tiempoGuardado = valor; }

    // --- Oxígeno ---

    public static bool TieneOxigenoGuardado => oxigenoGuardado > 0f;
    public static float OxigenoGuardado => oxigenoGuardado;
    public static int RecargasGuardadas => recargasGuardadas;

    public static void GuardarOxigeno(float oxigeno, int recargas)
    {
        oxigenoGuardado = oxigeno;
        recargasGuardadas = recargas;
    }

    // --- Victoria, Game Over, Retry y Menú ---

    // Empieza una partida NUEVA: borra todo el progreso y carga el nivel.
    // Úsalo en el botón Play del menú.
    public static void IniciarPartida(string escenaNivel)
    {
        ReiniciarProgreso();
        ultimoNivel = null;
        CargarEscena(escenaNivel);
    }

    // Úsalo en vez de SceneManager.LoadScene("Victory")
    public static void IrAVictoria(string escenaVictoria)
    {
        // Lo que sobraba en el temporizador (0 si no hay temporizador en el nivel)
        float tiempoRestante = tiempoGuardado > 0f ? tiempoGuardado : 0f;

        // Recordar el nivel para poder reintentarlo desde la pantalla de Victory
        ultimoNivel = SceneManager.GetActiveScene().name;

        RelojDeFondo.Parar();
        EventosJuego.LanzarGanar(tiempoRestante);
        CargarEscena(escenaVictoria);
    }

    // Úsalo en vez de SceneManager.LoadScene("GameOver")
    public static void IrAGameOver(string escenaGameOver)
    {
        // Si perdiste dentro de un minijuego, el nivel al que volver es el de origen
        ultimoNivel = !string.IsNullOrEmpty(escenaAnterior)
            ? escenaAnterior
            : SceneManager.GetActiveScene().name;

        RelojDeFondo.Parar();
        EventosJuego.LanzarPerder();
        CargarEscena(escenaGameOver);
    }

    public static void Reintentar()
    {
        if (string.IsNullOrEmpty(ultimoNivel))
        {
            Debug.LogWarning("No hay un nivel al que reintentar. " +
                             "Llegaste a GameOver sin pasar por un nivel.");
            return;
        }

        ReiniciarProgreso();
        CargarEscena(ultimoNivel);
    }

    public static void IrAlMenu(string escenaMenu)
    {
        ReiniciarProgreso();
        ultimoNivel = null;
        CargarEscena(escenaMenu);
    }
}
