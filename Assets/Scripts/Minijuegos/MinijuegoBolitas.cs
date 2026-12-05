using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CarrilRitmo
{
    public KeyCode tecla = KeyCode.LeftArrow;
    [Tooltip("Objeto donde se golpea la nota (define la columna y la línea de golpe)")]
    public Transform receptor;
    public Color color = Color.white;
}

public class MinijuegoBolitas : MinijuegoBase
{
    [Header("Carriles (uno por tecla)")]
    [SerializeField]
    private CarrilRitmo[] carriles = new CarrilRitmo[]
    {
        new CarrilRitmo { tecla = KeyCode.LeftArrow,  color = new Color(0.8f, 0.3f, 1f) },
        new CarrilRitmo { tecla = KeyCode.DownArrow,  color = new Color(0.2f, 0.7f, 1f) },
        new CarrilRitmo { tecla = KeyCode.UpArrow,    color = new Color(0.3f, 1f, 0.4f) },
        new CarrilRitmo { tecla = KeyCode.RightArrow, color = new Color(1f, 0.3f, 0.3f) }
    };

    [Header("Notas")]
    [SerializeField] private GameObject notaPrefab;
    [SerializeField] private float velocidadNota = 5f;
    [Tooltip("Tiempo mínimo y máximo entre una nota y la siguiente")]
    [SerializeField] private float intervaloMin = 0.5f;
    [SerializeField] private float intervaloMax = 1.1f;
    [Tooltip("Qué tan arriba de la línea de golpe aparecen las notas")]
    [SerializeField] private float distanciaAparicion = 7f;
    [Tooltip("Margen de error para acertar (más alto = más fácil)")]
    [SerializeField] private float tolerancia = 0.7f;

    [Header("Notas largas (mantener la tecla)")]
    [Range(0f, 1f)]
    [SerializeField] private float probabilidadLarga = 0.2f;
    [Tooltip("Altura de la nota larga respecto a una normal")]
    [SerializeField] private float multiplicadorLargo = 3f;
    [Tooltip("Puntos que da una nota larga al sostenerla completa")]
    [SerializeField] private int puntosNotaLarga = 2;

    [Header("Notas malas (NO presionar)")]
    [Range(0f, 1f)]
    [SerializeField] private float probabilidadMala = 0.2f;
    [SerializeField] private Color colorNotaMala = new Color(0.2f, 0.05f, 0.25f);
    [Tooltip("Sprite distinto para las notas malas (opcional)")]
    [SerializeField] private Sprite spriteNotaMala;
    [Tooltip("Puntos que pierdes al golpear una nota mala")]
    [SerializeField] private int puntosPerdidosNotaMala = 1;
    [Tooltip("Se resta al Temporizador/Oxigeno si hay uno en la escena (0 = sin castigo)")]
    [SerializeField] private float penalizacionNotaMala = 3f;

    private readonly List<Notas> notas = new List<Notas>();
    private SpriteRenderer[] receptoresSr;
    private float[] flash;
    private float[] flashError;
    private float[] carrilOcupadoHasta;
    private float alturaNota = 1f;
    private float tiempoSiguiente = 1f;

    private float YLinea => carriles[0].receptor.position.y;

    // Valores por defecto al añadir el componente en el editor
    void Reset()
    {
        puntajeObjetivo = 15;
        retrasoVolver = 2.5f;
    }

    protected override bool Preparar()
    {
        // Comprobar que todo está configurado
        if (carriles == null || carriles.Length == 0 || notaPrefab == null)
        {
            Debug.LogError("Falta configurar los carriles o el prefab de la nota.");
            return false;
        }

        foreach (CarrilRitmo c in carriles)
        {
            if (c.receptor == null)
            {
                Debug.LogError("A un carril le falta el Receptor.");
                return false;
            }
        }

        receptoresSr = new SpriteRenderer[carriles.Length];
        flash = new float[carriles.Length];
        flashError = new float[carriles.Length];
        carrilOcupadoHasta = new float[carriles.Length];

        for (int i = 0; i < carriles.Length; i++)
            receptoresSr[i] = carriles[i].receptor.GetComponent<SpriteRenderer>();

        // Altura de una nota normal (para calcular cuánto dura una larga)
        SpriteRenderer prefabSr = notaPrefab.GetComponent<SpriteRenderer>();
        if (prefabSr != null && prefabSr.sprite != null)
            alturaNota = prefabSr.sprite.bounds.size.y * notaPrefab.transform.localScale.y;

        ActualizarReceptores();
        return true;
    }

    protected override void ActualizarMinijuego()
    {
        // Aparición de notas
        tiempoSiguiente -= Time.deltaTime;
        if (tiempoSiguiente <= 0f)
        {
            CrearNota();
            tiempoSiguiente = Random.Range(intervaloMin, intervaloMax);
        }

        // Teclas
        for (int i = 0; i < carriles.Length; i++)
        {
            if (Input.GetKeyDown(carriles[i].tecla))
            {
                flash[i] = 0.15f;
                IntentarGolpe(i);
                if (!activo) return;
            }
        }

        ActualizarSostenidas();
        if (!activo) return;

        RevisarPerdidas();
        ActualizarReceptores();
    }

    // --- Aparición ---

    void CrearNota()
    {
        int carril = ElegirCarrilLibre();
        if (carril < 0) return;

        TipoNota tipo = ElegirTipo();

        Vector3 pos = new Vector3(
            carriles[carril].receptor.position.x,
            YLinea + distanciaAparicion,
            0f);

        GameObject obj = Instantiate(notaPrefab, pos, Quaternion.identity);

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (tipo == TipoNota.Mala)
            {
                sr.color = colorNotaMala;
                if (spriteNotaMala != null) sr.sprite = spriteNotaMala;
            }
            else
            {
                sr.color = carriles[carril].color;
            }
        }

        Notas nota = obj.GetComponent<Notas>();
        nota.Iniciar(carril, velocidadNota, tipo, multiplicadorLargo);
        notas.Add(nota);

        // Mientras pasa una nota larga, ese carril no recibe otras notas
        if (tipo == TipoNota.Larga)
        {
            float alturaLarga = alturaNota * multiplicadorLargo;
            carrilOcupadoHasta[carril] =
                Time.time + (alturaLarga + tolerancia * 2f) / velocidadNota + 0.2f;
        }
    }

    int ElegirCarrilLibre()
    {
        List<int> libres = new List<int>();
        for (int i = 0; i < carriles.Length; i++)
            if (Time.time >= carrilOcupadoHasta[i]) libres.Add(i);

        if (libres.Count == 0) return -1;
        return libres[Random.Range(0, libres.Count)];
    }

    TipoNota ElegirTipo()
    {
        float r = Random.value;
        if (r < probabilidadMala) return TipoNota.Mala;
        if (r < probabilidadMala + probabilidadLarga) return TipoNota.Larga;
        return TipoNota.Normal;
    }

    // --- Golpes ---

    void IntentarGolpe(int carril)
    {
        // Busca la nota de ese carril más cercana a la línea de golpe
        Notas objetivo = null;
        float mejorDistancia = tolerancia;

        foreach (Notas n in notas)
        {
            if (n.Carril != carril || n.Perdida || n.Sostenida) continue;

            float d = Mathf.Abs(n.YGolpe - YLinea);
            if (d <= mejorDistancia)
            {
                objetivo = n;
                mejorDistancia = d;
            }
        }

        if (objetivo == null) return;

        switch (objetivo.Tipo)
        {
            case TipoNota.Normal:
                QuitarNota(objetivo);
                SumarPunto();
                break;

            case TipoNota.Larga:
                // Se queda en pantalla: los puntos llegan al sostenerla hasta el final
                objetivo.Sostener(YLinea);
                break;

            case TipoNota.Mala:
                QuitarNota(objetivo);
                GolpearNotaMala(carril);
                break;
        }
    }

    // Revisa las notas largas que se están sosteniendo
    void ActualizarSostenidas()
    {
        for (int i = notas.Count - 1; i >= 0; i--)
        {
            Notas n = notas[i];
            if (!n.Sostenida) continue;

            flash[n.Carril] = 0.1f;

            // Soltó la tecla antes de tiempo: no hay puntos
            if (!Input.GetKey(carriles[n.Carril].tecla))
            {
                QuitarNota(n);
                continue;
            }

            // Llegó hasta el final: puntos completos
            if (n.Terminada)
            {
                QuitarNota(n);

                for (int p = 0; p < puntosNotaLarga && activo; p++)
                    SumarPunto();

                // Si el minijuego terminó, la lista ya se limpió: salimos
                if (!activo) return;
            }
        }
    }

    void GolpearNotaMala(int carril)
    {
        flashError[carril] = 0.3f;

        puntaje = Mathf.Max(0, puntaje - puntosPerdidosNotaMala);
        ActualizarTexto();

        Penalizar();
    }

    // Polimorfismo por interfaz: castiga a cualquier IRecursoLimitado de la escena
    void Penalizar()
    {
        if (penalizacionNotaMala <= 0f) return;

        foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (mb is IRecursoLimitado recurso)
                recurso.Consumir(penalizacionNotaMala);
        }
    }

    void QuitarNota(Notas n)
    {
        notas.Remove(n);
        if (n != null) Destroy(n.gameObject);
    }

    // --- Notas que pasaron la línea ---

    void RevisarPerdidas()
    {
        for (int i = notas.Count - 1; i >= 0; i--)
        {
            Notas n = notas[i];
            if (n.Sostenida) continue;

            // Una larga ya perdida se queda apagada hasta que sale por abajo
            if (n.Perdida)
            {
                if (n.YCola < YLinea - tolerancia)
                {
                    notas.RemoveAt(i);
                    Destroy(n.gameObject);
                }
                continue;
            }

            if (n.YGolpe < YLinea - tolerancia)
            {
                if (n.Tipo == TipoNota.Larga)
                {
                    n.MarcarPerdida(); // sin castigo
                }
                else
                {
                    // Una mala que pasa sin tocarla es lo correcto: desaparece
                    notas.RemoveAt(i);
                    Destroy(n.gameObject);
                }
            }
        }
    }

    // El receptor se ilumina al presionar su tecla (y se pone rojo si fallas)
    void ActualizarReceptores()
    {
        for (int i = 0; i < carriles.Length; i++)
        {
            if (flash[i] > 0f) flash[i] -= Time.deltaTime;
            if (flashError[i] > 0f) flashError[i] -= Time.deltaTime;
            if (receptoresSr[i] == null) continue;

            Color c = flashError[i] > 0f ? Color.red : carriles[i].color;
            c.a = (flash[i] > 0f || flashError[i] > 0f) ? 1f : 0.45f;
            receptoresSr[i].color = c;
        }
    }

    protected override void LimpiarAlTerminar()
    {
        foreach (Notas n in notas)
            if (n != null) Destroy(n.gameObject);
        notas.Clear();
    }

    // Dibuja en la ventana Scene la línea de golpe, la zona de acierto y el punto de aparición
    void OnDrawGizmosSelected()
    {
        if (carriles == null || carriles.Length == 0 || carriles[0].receptor == null) return;

        float y = carriles[0].receptor.position.y;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(-8f, y, 0f), new Vector3(8f, y, 0f));

        Gizmos.color = new Color(0f, 1f, 0f, 0.4f);
        Gizmos.DrawWireCube(new Vector3(0f, y, 0f), new Vector3(16f, tolerancia * 2f, 0f));

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(-8f, y + distanciaAparicion, 0f),
                        new Vector3(8f, y + distanciaAparicion, 0f));
    }
}
