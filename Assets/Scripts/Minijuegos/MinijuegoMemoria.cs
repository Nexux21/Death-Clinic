using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Minijuego de memoria (estilo reactor de Among Us):
// se enciende una secuencia de celdas y el jugador debe repetirla con el mouse.
// Cada ronda superada añade una celda más. Si te equivocas, la secuencia se repite.
public class MinijuegoMemoria : MinijuegoBase
{
    [Header("Celdas (cada una con Collider2D)")]
    [SerializeField] private SpriteRenderer[] celdas;
    [SerializeField] private Color colorApagado = new Color(0.25f, 0.27f, 0.35f);
    [SerializeField] private Color colorEncendido = new Color(0.3f, 0.9f, 1f);
    [SerializeField] private Color colorAcierto = new Color(0.3f, 1f, 0.4f);
    [SerializeField] private Color colorError = new Color(1f, 0.3f, 0.3f);

    [Header("Secuencia")]
    [Tooltip("Cuántas celdas tiene la primera ronda")]
    [SerializeField] private int largoInicial = 2;
    [SerializeField] private float tiempoEncendido = 0.5f;
    [SerializeField] private float pausaEntreLuces = 0.25f;
    [Tooltip("Espera antes de mostrar la secuencia")]
    [SerializeField] private float pausaInicial = 1f;

    [Header("Progreso (opcional)")]
    [Tooltip("Luces que se van encendiendo al superar cada ronda")]
    [SerializeField] private SpriteRenderer[] luces;
    [SerializeField] private Color luzApagada = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color luzEncendida = new Color(0.3f, 1f, 0.4f);

    [Header("Penalización por error")]
    [Tooltip("Se resta al Temporizador/Oxigeno si hay uno en la escena (0 = sin castigo)")]
    [SerializeField] private float penalizacionError = 0f;

    private readonly List<int> secuencia = new List<int>();
    private Camera cam;
    private int indiceJugador;
    private bool esperandoJugador;

    // Valores por defecto al añadir el componente en el editor
    void Reset()
    {
        puntajeObjetivo = 5;   // número de rondas a superar
        retrasoVolver = 2.5f;
    }

    protected override bool Preparar()
    {
        cam = Camera.main;

        if (celdas == null || celdas.Length < 2)
        {
            Debug.LogError("MinijuegoMemoria necesita al menos 2 celdas asignadas.");
            return false;
        }

        foreach (SpriteRenderer c in celdas)
        {
            if (c == null || c.GetComponent<Collider2D>() == null)
            {
                Debug.LogError("Todas las celdas deben existir y tener un Collider2D.");
                return false;
            }
        }

        PintarTodas(colorApagado);
        ActualizarLuces();

        // Primera secuencia
        secuencia.Clear();
        for (int i = 0; i < Mathf.Max(1, largoInicial); i++)
            AgregarASecuencia();

        StartCoroutine(MostrarSecuencia());
        return true;
    }

    protected override void ActualizarMinijuego()
    {
        if (!esperandoJugador) return;
        if (!Input.GetMouseButtonDown(0)) return;

        Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(mouse);
        if (hit == null) return;

        int indice = IndiceDeCelda(hit.gameObject);
        if (indice < 0) return;

        ProcesarClic(indice);
    }

    int IndiceDeCelda(GameObject objeto)
    {
        for (int i = 0; i < celdas.Length; i++)
            if (celdas[i].gameObject == objeto) return i;
        return -1;
    }

    void ProcesarClic(int indice)
    {
        if (indice == secuencia[indiceJugador])
        {
            StartCoroutine(Destello(indice, colorAcierto, 0.2f));
            indiceJugador++;

            if (indiceJugador >= secuencia.Count)
                RondaCompletada();
        }
        else
        {
            Error();
        }
    }

    void RondaCompletada()
    {
        esperandoJugador = false;

        SumarPunto();        // cada ronda superada = 1 punto (puede terminar el minijuego)
        ActualizarLuces();
        if (!activo) return;

        AgregarASecuencia(); // la siguiente ronda tiene una celda más
        StartCoroutine(MostrarSecuencia());
    }

    void Error()
    {
        esperandoJugador = false;
        Penalizar();
        StartCoroutine(RutinaError());
    }

    void AgregarASecuencia()
    {
        secuencia.Add(Random.Range(0, celdas.Length));
    }

    // --- Corrutinas ---

    IEnumerator MostrarSecuencia()
    {
        esperandoJugador = false;
        indiceJugador = 0;

        yield return new WaitForSeconds(pausaInicial);

        foreach (int i in secuencia)
        {
            celdas[i].color = colorEncendido;
            yield return new WaitForSeconds(tiempoEncendido);
            celdas[i].color = colorApagado;
            yield return new WaitForSeconds(pausaEntreLuces);
        }

        esperandoJugador = true;
    }

    IEnumerator RutinaError()
    {
        PintarTodas(colorError);
        yield return new WaitForSeconds(0.5f);
        PintarTodas(colorApagado);

        // Se vuelve a mostrar la misma secuencia desde el principio
        yield return StartCoroutine(MostrarSecuencia());
    }

    IEnumerator Destello(int indice, Color color, float duracion)
    {
        celdas[indice].color = color;
        yield return new WaitForSeconds(duracion);
        celdas[indice].color = colorApagado;
    }

    // --- Utilidades ---

    void PintarTodas(Color color)
    {
        foreach (SpriteRenderer c in celdas)
            c.color = color;
    }

    void ActualizarLuces()
    {
        if (luces == null) return;

        for (int i = 0; i < luces.Length; i++)
        {
            if (luces[i] != null)
                luces[i].color = i < puntaje ? luzEncendida : luzApagada;
        }
    }

    // Polimorfismo por interfaz: castiga a cualquier IRecursoLimitado de la escena
    void Penalizar()
    {
        if (penalizacionError <= 0f) return;

        foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (mb is IRecursoLimitado recurso)
                recurso.Consumir(penalizacionError);
        }
    }

    protected override void LimpiarAlTerminar()
    {
        StopAllCoroutines();
        esperandoJugador = false;
        PintarTodas(colorAcierto); // todas las celdas en verde al ganar
    }
}
