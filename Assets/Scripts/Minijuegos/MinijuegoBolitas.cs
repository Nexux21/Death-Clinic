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

    private readonly List<Notas> notas = new List<Notas>();
    private SpriteRenderer[] receptoresSr;
    private float[] flash;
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
        for (int i = 0; i < carriles.Length; i++)
            receptoresSr[i] = carriles[i].receptor.GetComponent<SpriteRenderer>();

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
                if (!activo) break;
            }
        }

        RevisarPerdidas();
        ActualizarReceptores();
    }

    void CrearNota()
    {
        int carril = Random.Range(0, carriles.Length);
        Vector3 pos = new Vector3(
            carriles[carril].receptor.position.x,
            YLinea + distanciaAparicion,
            0f);

        GameObject obj = Instantiate(notaPrefab, pos, Quaternion.identity);

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = carriles[carril].color;

        Notas nota = obj.GetComponent<Notas>();
        nota.Iniciar(carril, velocidadNota);
        notas.Add(nota);
    }

    void IntentarGolpe(int carril)
    {
        // Busca la nota de ese carril más cercana a la línea de golpe
        Notas mejor = null;
        float mejorDistancia = tolerancia;

        foreach (Notas n in notas)
        {
            if (n.Carril != carril) continue;

            float d = Mathf.Abs(n.transform.position.y - YLinea);
            if (d <= mejorDistancia)
            {
                mejor = n;
                mejorDistancia = d;
            }
        }

        if (mejor == null) return;

        notas.Remove(mejor);
        Destroy(mejor.gameObject);
        SumarPunto();
    }

    void RevisarPerdidas()
    {
        // Las notas que pasaron la línea sin golpearse desaparecen (sin castigo)
        for (int i = notas.Count - 1; i >= 0; i--)
        {
            if (notas[i].transform.position.y < YLinea - tolerancia)
            {
                Destroy(notas[i].gameObject);
                notas.RemoveAt(i);
            }
        }
    }

    // El receptor se ilumina al presionar su tecla
    void ActualizarReceptores()
    {
        for (int i = 0; i < carriles.Length; i++)
        {
            if (flash[i] > 0f) flash[i] -= Time.deltaTime;
            if (receptoresSr[i] == null) continue;

            Color c = carriles[i].color;
            c.a = flash[i] > 0f ? 1f : 0.45f;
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
