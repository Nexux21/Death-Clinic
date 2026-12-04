using UnityEngine;

public class MinijuegoCorazon : MinijuegoBase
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

    private Camera cam;
    private int circulosActivos;
    private float temporizadorAparicion;

    // Valores por defecto al añadir el componente en el editor
    void Reset()
    {
        puntajeObjetivo = 10;
        retrasoVolver = 2f;
    }

    protected override bool Preparar()
    {
        cam = Camera.main;

        if (circuloPrefab == null)
        {
            Debug.LogError("Falta asignar el Circulo Prefab en MinijuegoCorazon.");
            return false;
        }

        return true;
    }

    protected override void ActualizarMinijuego()
    {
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

    protected override void LimpiarAlTerminar()
    {
        // Quitar los círculos que sigan en pantalla
        foreach (CirculoClic c in FindObjectsByType<CirculoClic>(FindObjectsSortMode.None))
            Destroy(c.gameObject);
    }

    // Dibuja el área de aparición en la ventana Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(centroArea, tamanoArea);
    }
}
