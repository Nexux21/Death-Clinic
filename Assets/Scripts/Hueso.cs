using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Hueso : ObjetoInteractuable
{
    // Lista de huesos que siguen en la escena
    public static readonly List<Hueso> Todos = new List<Hueso>();
    public static bool QuedanHuesos => Todos.Count > 0;

    [Header("Desintegración")]
    [SerializeField] private float duracion = 1f;
    [Tooltip("Cuánto tiembla mientras se desintegra")]
    [SerializeField] private float temblor = 0.05f;
    [SerializeField] private UnityEvent alDesintegrarse;

    [Header("Identificación")]
    [Tooltip("Opcional. Si lo dejas vacío se usa nombre + posición")]
    [SerializeField] private string idHueso = "";

    [Header("Depuración")]
    [SerializeField] private bool mostrarMensajes = true;

    private SpriteRenderer sr;
    private bool desintegrando;
    private bool yaDestruido;
    private string idFinal;

    protected override bool Habilitado => !desintegrando && !yaDestruido;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        Todos.Clear();
    }

    // Valor por defecto al añadir el componente en el editor
    void Reset()
    {
        herramientaRequerida = "Jeringa";
    }

    protected override void Awake()
    {
        base.Awake();
        sr = GetComponent<SpriteRenderer>();

        // El id se calcula una sola vez, antes de que el hueso se mueva
        idFinal = idHueso != ""
            ? idHueso
            : gameObject.name + "@" +
              transform.position.x.ToString("F1") + "," +
              transform.position.y.ToString("F1");

        // Si ya lo destruí antes de salir de esta escena, no debe volver a aparecer
        if (Escenas.HuesoYaDestruido(idFinal))
        {
            if (mostrarMensajes)
                Debug.Log("[Hueso] Ya estaba destruido, se elimina: " + idFinal);

            yaDestruido = true;
            Destroy(gameObject);
        }
        else if (mostrarMensajes)
        {
            Debug.Log("[Hueso] Aparece (no estaba destruido): " + idFinal);
        }
    }

    void OnEnable()
    {
        if (yaDestruido) return;
        Todos.Add(this);
    }

    void OnDisable()
    {
        Todos.Remove(this);
    }

    // Implementación propia de Interactuar: el hueso se desintegra
    public override void Interactuar()
    {
        StartCoroutine(Desintegrar());
    }

    IEnumerator Desintegrar()
    {
        desintegrando = true;
        OcultarSenal();
        col.enabled = false;

        // Se registra de inmediato, aunque cambies de escena a mitad del efecto
        Escenas.RegistrarHuesoDestruido(idFinal);
        if (mostrarMensajes)
            Debug.Log("[Hueso] Registrado como destruido: " + idFinal);

        Vector3 posInicial = transform.position;
        Vector3 escalaInicial = transform.localScale;
        Color colorInicial = sr != null ? sr.color : Color.white;

        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracion);

            // Se encoge, se vuelve transparente y tiembla
            transform.localScale = escalaInicial * (1f - p * 0.5f);
            transform.position = posInicial + (Vector3)(Random.insideUnitCircle * temblor);

            if (sr != null)
            {
                Color c = colorInicial;
                c.a = 1f - p;
                sr.color = c;
            }

            yield return null;
        }

        alDesintegrarse.Invoke();
        Destroy(gameObject);
    }
}
