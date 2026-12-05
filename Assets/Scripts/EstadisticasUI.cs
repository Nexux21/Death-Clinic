using TMPro;
using UnityEngine;

// Muestra en pantalla lo guardado con PlayerPrefs.
// Ponlo en el Menú (récord, victorias, derrotas) y/o en Victory (última partida).
public class EstadisticasUI : MonoBehaviour
{
    [Header("Estadísticas guardadas (todo opcional)")]
    [SerializeField] private TextMeshProUGUI textoMejorTiempo;
    [SerializeField] private TextMeshProUGUI textoVictorias;
    [SerializeField] private TextMeshProUGUI textoDerrotas;

    [Header("Solo en Victory (opcional)")]
    [SerializeField] private TextMeshProUGUI textoUltimaPartida;
    [Tooltip("Objeto que se muestra solo si batiste el récord (ej. un texto '¡Nuevo récord!')")]
    [SerializeField] private GameObject avisoRecord;

    void Start()
    {
        Actualizar();
    }

    public void Actualizar()
    {
        DatosPartida d = Progreso.Datos;

        if (textoMejorTiempo != null)
            textoMejorTiempo.text = "Mejor tiempo restante: " +
                                    Progreso.FormatearTiempo(d.mejorTiempoRestante);

        if (textoVictorias != null)
            textoVictorias.text = "Victorias: " + d.victorias;

        if (textoDerrotas != null)
            textoDerrotas.text = "Derrotas: " + d.derrotas;

        if (textoUltimaPartida != null)
            textoUltimaPartida.text = "Tiempo restante: " +
                                      Progreso.FormatearTiempo(Progreso.UltimoTiempo);

        if (avisoRecord != null)
            avisoRecord.SetActive(Progreso.UltimoFueRecord);
    }

    // Conéctalo a un botón "Borrar progreso" (On Click)
    public void BorrarProgreso()
    {
        Progreso.BorrarTodo();
        Actualizar();
    }
}
