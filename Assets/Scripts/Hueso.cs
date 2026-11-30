using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Hueso : MonoBehaviour
{
    // Lista de huesos que siguen en la escena
    public static readonly List<Hueso> Todos = new List<Hueso>();
    public static bool QuedanHuesos => Todos.Count > 0;

    [Header("Uso")]
    [SerializeField] private string herramientaRequerida = "Jeringa";
    [SerializeField] private KeyCode tecla = KeyCode.E;
    [Tooltip("Señal tipo 'Presiona E' (opcional, hijo del hueso)")]
    [SerializeField] private GameObject senal;

    [Header("Desintegración")]
    [SerializeField] private float duracion = 1f;
    [Tooltip("Cuánto tiembla mientras se desintegra")]
    [SerializeField] private float temblor = 0.05f;
    [SerializeField] private UnityEvent alDesintegrarse;

    [Header("Identificación")]
<<<<<<< HEAD
    [Tooltip("Opcional. Si lo dejas vacío se usa nombre + posición")]
    [SerializeField] private string idHueso = "";

    [Header("Depuración")]
    [SerializeField] private bool mostrarMensajes = true;

=======
    [Tooltip("Único por hueso (si lo dejas vacío usa el nombre del objeto)")]
    [SerializeField] private string idHueso = "";

>>>>>>> 999221cd7680b189f601ee5884516ab9d134c559
    private Collider2D col;
    private SpriteRenderer sr;
    private bool desintegrando;
    private bool yaDestruido;
<<<<<<< HEAD
    private string idFinal;
=======

    private string IdFinal => idHueso != "" ? idHueso : gameObject.name;
>>>>>>> 999221cd7680b189f601ee5884516ab9d134c559

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        Todos.Clear();
    }

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        if (senal != null) senal.SetActive(false);

<<<<<<< HEAD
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
=======
        // Si ya lo destruí antes de salir de esta escena, no debe volver a aparecer
        if (Escenas.HuesoYaDestruido(IdFinal))
        {
            yaDestruido = true;
            Destroy(gameObject);
        }
>>>>>>> 999221cd7680b189f601ee5884516ab9d134c559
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

    void Update()
    {
        if (desintegrando || yaDestruido) return;

        bool herramientaCerca = HayHerramientaCorrecta();

        if (senal != null && senal.activeSelf != herramientaCerca)
            senal.SetActive(herramientaCerca);

        if (herramientaCerca && Input.GetKeyDown(tecla))
            StartCoroutine(Desintegrar());
    }

    bool HayHerramientaCorrecta()
    {
        Herramienta herramienta = Herramienta.HerramientaActual;
        if (herramienta == null) return false;

        if (herramientaRequerida != "" &&
            herramienta.nombreHerramienta != herramientaRequerida)
            return false;

        Collider2D herramientaCol = herramienta.GetComponent<Collider2D>();
        return herramientaCol != null && col.Distance(herramientaCol).isOverlapped;
    }

    IEnumerator Desintegrar()
    {
        desintegrando = true;
        if (senal != null) senal.SetActive(false);
        col.enabled = false;

<<<<<<< HEAD
        // Se registra de inmediato, aunque cambies de escena a mitad del efecto
        Escenas.RegistrarHuesoDestruido(idFinal);
        if (mostrarMensajes)
            Debug.Log("[Hueso] Registrado como destruido: " + idFinal);
=======
        // Se registra ya, para que cuente como destruido aunque cambies de escena a mitad
        Escenas.RegistrarHuesoDestruido(IdFinal);
>>>>>>> 999221cd7680b189f601ee5884516ab9d134c559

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