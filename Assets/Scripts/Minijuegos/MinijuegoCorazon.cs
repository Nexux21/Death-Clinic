using TMPro;
using UnityEngine;

public class MinijuegoCorazon : MonoBehaviour
{
    [Header("Círculos")]
    [SerializeField] private GameObject circuloPrefab;
    [SerializeField] private float intervaloAparicion = 0.7f;
    [SerializeField] private int maximoEnPantalla = 4;
    [Tooltip("Segundos que dura cada círculo antes de desaparecer")]
    [SerializeField] private float duracionCirculo = 2f;

    [Header("Área de aparición")]
    [SerializeField] private Vector2 centroArea = Vector2.zero;
    [SerializeField] private Vector2 tamanoArea = new Vector2(10f, 6f);

    [Header("Puntaje")]
    [SerializeField] private int puntajeObjetivo = 10;
    [SerializeField] private TextMeshProUGUI textoPuntaje;

    [Header("Al terminar")]
    [Tooltip("Panel a pantalla completa (debe estar desactivado en la Hierarchy)")]
    [SerializeField] private GameObject panelFinal;
    [Tooltip("Si está activo, esperas a que un botón del panel llame a Continuar()")]
    [SerializeField] private bool esperarBoton = false;
    [Tooltip("Segundos que se ve el panel antes de volver al nivel")]
    [SerializeField] private float retrasoVolver = 2f;

    private Camera cam;
    private int puntaje;
    private int circulosActivos;
    private float temporizadorAparicion;
    private bool activo = true;

    void Start()
    {
        cam = Camera.main;
        if (panelFinal != null) panelFinal.SetActive(false);
        ActualizarTexto();
    }

    void Update()
    {
        if (!activo) return;

        // Aparición de círculos
        temporizadorAparicion += Time.deltaTime;
        if (temporizadorAparicion >= intervaloAparicion && circulosActivos < maximoEnPantalla)
        {
            temporizadorAparicion = 0f;
            CrearCirculo();
        }

        // Clic sobre un círculo
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(mouse);

            if (hit != null)
            {
                CirculoClic circulo = hit.GetComponent<CirculoClic>();
                if (circulo != null)
                {
                    Destroy(circulo.gameObject);
                    circulosActivos--;
                    SumarPunto();
                }
            }
        }
    }

    void CrearCirculo()
    {
        Vector2 pos = centroArea + new Vector2(
            Random.Range(-tamanoArea.x / 2f, tamanoArea.x / 2f),
            Random.Range(-tamanoArea.y / 2f, tamanoArea.y / 2f));

        GameObject nuevo = Instantiate(circuloPrefab, pos, Quaternion.identity);
        nuevo.GetComponent<CirculoClic>().Iniciar(this, duracionCirculo);
        circulosActivos++;
    }

    // Lo llama el círculo cuando se acaba su tiempo
    public void CirculoPerdido()
    {
        circulosActivos--;
    }

    void SumarPunto()
    {
        puntaje++;
        ActualizarTexto();

        if (puntaje >= puntajeObjetivo)
            Terminar();
    }

    void ActualizarTexto()
    {
        if (textoPuntaje != null)
            textoPuntaje.text = puntaje + " / " + puntajeObjetivo;
    }

    void Terminar()
    {
        activo = false;

        // Quitar los círculos que sigan en pantalla
        foreach (CirculoClic c in FindObjectsByType<CirculoClic>(FindObjectsSortMode.None))
            Destroy(c.gameObject);

        if (panelFinal != null) panelFinal.SetActive(true);

        if (!esperarBoton)
            Invoke(nameof(Continuar), retrasoVolver);
    }

    // Úsalo también desde un botón del panel (evento On Click)
    public void Continuar()
    {
        CancelInvoke(nameof(Continuar));
        Escenas.Volver();
    }

    // Dibuja el área de aparición en la ventana Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(centroArea, tamanoArea);
    }
}