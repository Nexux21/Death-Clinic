using System;
using UnityEngine;

// Eventos globales del juego (System.Action).
// Quien quiera enterarse de algo se suscribe con +=, sin que los scripts se conozcan entre sí.
//   EventosJuego.AlGanar += MiMetodo;   // MiMetodo(float tiempoRestante)
public static class EventosJuego
{
    // Se lanza al ganar. Parámetro: segundos que sobraban en el temporizador
    public static event Action<float> AlGanar;

    // Se lanza al perder (game over)
    public static event Action AlPerder;

    // Se lanza al volver de un minijuego completado. Parámetro: id de la zona
    public static event Action<string> AlCompletarMinijuego;

    // Con "Reload Domain" desactivado las suscripciones sobrevivirían entre partidas
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Limpiar()
    {
        AlGanar = null;
        AlPerder = null;
        AlCompletarMinijuego = null;
    }

    // Si un suscriptor falla, el juego no debe quedarse trabado en el cambio de escena

    public static void LanzarGanar(float tiempoRestante)
    {
        try { AlGanar?.Invoke(tiempoRestante); }
        catch (Exception ex)
        {
            Debug.LogError("[EventosJuego] Falló un suscriptor de AlGanar: " + ex.Message);
        }
    }

    public static void LanzarPerder()
    {
        try { AlPerder?.Invoke(); }
        catch (Exception ex)
        {
            Debug.LogError("[EventosJuego] Falló un suscriptor de AlPerder: " + ex.Message);
        }
    }

    public static void LanzarCompletarMinijuego(string idZona)
    {
        try { AlCompletarMinijuego?.Invoke(idZona); }
        catch (Exception ex)
        {
            Debug.LogError("[EventosJuego] Falló un suscriptor de AlCompletarMinijuego: " + ex.Message);
        }
    }
}
