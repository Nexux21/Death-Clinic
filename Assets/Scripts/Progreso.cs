using System;
using UnityEngine;

// Lo que se guarda en disco entre sesiones (se convierte a JSON y va a PlayerPrefs)
[Serializable]
public class DatosPartida
{
    public float mejorTiempoRestante;   // 0 = todavía sin récord
    public int victorias;
    public int derrotas;
}

// Guarda y carga el progreso con PlayerPrefs.
// Se entera de las victorias y derrotas suscribiéndose a EventosJuego.
public static class Progreso
{
    private const string Clave = "DatosPartida";
    private static DatosPartida datos;

    // Resultado de la última partida (para mostrarlo en la pantalla de Victory)
    public static float UltimoTiempo { get; private set; }
    public static bool UltimoFueRecord { get; private set; }

    public static DatosPartida Datos
    {
        get
        {
            if (datos == null) datos = Cargar();
            return datos;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Iniciar()
    {
        datos = null;
        UltimoTiempo = 0f;
        UltimoFueRecord = false;

        // Quitar antes de poner evita suscripciones duplicadas
        EventosJuego.AlGanar -= RegistrarVictoria;
        EventosJuego.AlGanar += RegistrarVictoria;
        EventosJuego.AlPerder -= RegistrarDerrota;
        EventosJuego.AlPerder += RegistrarDerrota;
    }

    // --- Reaccionan a los eventos ---

    private static void RegistrarVictoria(float tiempoRestante)
    {
        Datos.victorias++;

        UltimoTiempo = tiempoRestante;
        UltimoFueRecord = tiempoRestante > Datos.mejorTiempoRestante;

        if (UltimoFueRecord)
            Datos.mejorTiempoRestante = tiempoRestante;

        Guardar();
    }

    private static void RegistrarDerrota()
    {
        Datos.derrotas++;
        Guardar();
    }

    // --- Guardar y cargar ---

    private static DatosPartida Cargar()
    {
        try
        {
            string json = PlayerPrefs.GetString(Clave, "");
            if (string.IsNullOrEmpty(json))
                return new DatosPartida();

            // Lanza una excepción si el texto guardado está dañado
            DatosPartida cargados = JsonUtility.FromJson<DatosPartida>(json);
            return cargados ?? new DatosPartida();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Progreso] Los datos guardados estaban dañados " +
                             "y se reiniciaron: " + ex.Message);
            return new DatosPartida();
        }
    }

    private static void Guardar()
    {
        try
        {
            PlayerPrefs.SetString(Clave, JsonUtility.ToJson(Datos));
            PlayerPrefs.Save();
        }
        catch (PlayerPrefsException ex)
        {
            Debug.LogError("[Progreso] No se pudo guardar el progreso: " + ex.Message);
        }
    }

    public static void BorrarTodo()
    {
        datos = new DatosPartida();
        UltimoTiempo = 0f;
        UltimoFueRecord = false;

        try
        {
            PlayerPrefs.DeleteKey(Clave);
            PlayerPrefs.Save();
        }
        catch (PlayerPrefsException ex)
        {
            Debug.LogError("[Progreso] No se pudo borrar el progreso: " + ex.Message);
        }
    }

    // Convierte segundos a "mm:ss" ("--:--" si no hay valor)
    public static string FormatearTiempo(float segundos)
    {
        if (segundos <= 0f) return "--:--";

        int total = Mathf.CeilToInt(segundos);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}
