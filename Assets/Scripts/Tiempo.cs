using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Temporizador : MonoBehaviour, IRecursoLimitado
{
    [Header("Tiempo")]
    [SerializeField] private float tiempoTotal = 60f;
    [SerializeField] private bool iniciarAutomaticamente = true;

    [Header("Dificultad progresiva")]
    [Tooltip("Cuánto se acelera el tiempo por cada minijuego completado (0.25 = +25%)")]
    [SerializeField] private float aceleracionPorMinijuego = 0.25f;
    [Tooltip("Velocidad máxima permitida (3 = tres veces más rápido)")]
    [SerializeField] private float velocidadMaxima = 3f;

    [Header("Barra")]
    [Tooltip("Imagen con Image Type = Filled")]
    [SerializeField] private Image barra;
    [Tooltip("Color según el tiempo: izquierda = sin tiempo, derecha = lleno")]
    [SerializeField] private Gradient colorBarra;

    [Header("Texto (opcional)")]
    [SerializeField] private TextMeshProUGUI textoTiempo;

    [Header("Al terminar")]
    [SerializeField] private string escenaGameOver = "GameOver";

    private float tiempoRestante;
    private bool corriendo;

    // --- IRecursoLimitado ---
    // 1 = velocidad normal. Sube con cada minijuego completado
    public float Velocidad =>
        Mathf.Min(velocidadMaxima, 1f + aceleracionPorMinijuego * Escenas.MinijuegosCompletados);

    public float Porcentaje => tiempoTotal > 0f ? tiempoRestante / tiempoTotal : 0f;

    public void Consumir(float cantidad) => RestarTiempo(cantidad);

    void Reset()
    {
        // Gradiente por defecto: rojo (vacío) -> amarillo -> verde (lleno)
        colorBarra = new Gradient();
        colorBarra.SetKeys(
            new[]
            {
                new GradientColorKey(Color.red, 0f),
                new GradientColorKey(Color.yellow, 0.5f),
                new GradientColorKey(Color.green, 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
            });
    }

    // El Temporizador de la escena actual (null si esta escena no tiene uno)
    public static Temporizador Instancia { get; private set; }

    void OnEnable()
    {
        Instancia = this;
    }

    void OnDisable()
    {
        if (Instancia == this) Instancia = null;
    }

    void Start()
    {
        // Si ya había tiempo guardado (vengo de otra escena), continúo desde ahí
        tiempoRestante = Escenas.TieneTiempoGuardado
            ? Mathf.Min(Escenas.TiempoGuardado, tiempoTotal)
            : tiempoTotal;

        Escenas.GuardarTiempo(tiempoRestante);
        corriendo = iniciarAutomaticamente;
        if (corriendo) RegistrarEnReloj();
        ActualizarVisual();
    }

    void Update()
    {
        if (!corriendo) return;

        tiempoRestante -= Time.deltaTime * Velocidad;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            corriendo = false;
            Escenas.GuardarTiempo(0f);
            ActualizarVisual();
            Escenas.IrAGameOver(escenaGameOver);
            return;
        }

        Escenas.GuardarTiempo(tiempoRestante);
        ActualizarVisual();
    }

    void ActualizarVisual()
    {
        float porcentaje = tiempoRestante / tiempoTotal;

        if (barra != null)
        {
            barra.fillAmount = porcentaje;
            if (colorBarra != null)
                barra.color = colorBarra.Evaluate(porcentaje);
        }

        if (textoTiempo != null)
        {
            int segundos = Mathf.CeilToInt(tiempoRestante);
            textoTiempo.text = (segundos / 60).ToString("00") + ":" +
                               (segundos % 60).ToString("00");
        }
    }

    // --- Métodos públicos (puedes llamarlos desde otros scripts o eventos) ---

    public void Iniciar()
    {
        corriendo = true;
        RegistrarEnReloj();
    }

    // Avisa al RelojDeFondo cómo seguir contando cuando esta escena ya no tenga Temporizador
    void RegistrarEnReloj()
    {
        RelojDeFondo.RegistrarTiempo(aceleracionPorMinijuego, velocidadMaxima, escenaGameOver);
    }
    public void Detener() => corriendo = false;

    public void RestarTiempo(float segundos)
    {
        tiempoRestante = Mathf.Max(0f, tiempoRestante - segundos);
        Escenas.GuardarTiempo(tiempoRestante);
    }

    public void SumarTiempo(float segundos)
    {
        tiempoRestante = Mathf.Min(tiempoTotal, tiempoRestante + segundos);
        Escenas.GuardarTiempo(tiempoRestante);
    }
}