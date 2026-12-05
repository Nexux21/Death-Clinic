using UnityEngine;

public class Organo : MonoBehaviour
{
    [SerializeField] private string herramientaRequerida = "Pinzas";
    [SerializeField] private string tipoOrgano = "Corazon";
    [SerializeField] private bool volverAlInicioSiSeSuelta = true;
    [Tooltip("Opcional. Si lo dejas vacío se usa nombre + posición inicial")]
    [SerializeField] private string idOrgano = "";

    [Header("Requisitos para agarrarlo")]
    [Tooltip("Minijuego (ZonaOperacion) que hay que completar antes. Vacío = ninguno")]
    [SerializeField] private ZonaOperacion zonaRequerida;
    [Tooltip("Aviso tipo 'Aún no puedes tomarlo' (opcional, hijo del órgano)")]
    [SerializeField] private GameObject avisoBloqueado;

    // Solo un órgano en la mano a la vez
    private static Organo organoActual;

    private Collider2D col;
    private Herramienta herramientaQueLoLleva;
    private Vector3 offset;
    private Vector3 posicionInicial;
    private string idFinal;

    public string TipoOrgano => tipoOrgano;
    public string IdOrgano => idFinal;
    public bool EstaAgarrado => herramientaQueLoLleva != null;
    public bool Depositado { get; private set; }

    // Bloqueado mientras queden huesos o falte completar su minijuego
    public bool Bloqueado =>
        Hueso.QuedanHuesos ||
        (zonaRequerida != null && !Escenas.EstaCompletada(zonaRequerida.Id));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        organoActual = null;
    }

    void Awake()
    {
        col = GetComponent<Collider2D>();
        posicionInicial = transform.position;

        // El id se calcula una sola vez, antes de que el órgano se mueva
        idFinal = idOrgano != ""
            ? idOrgano
            : gameObject.name + "@" +
              posicionInicial.x.ToString("F1") + "," +
              posicionInicial.y.ToString("F1");

        if (avisoBloqueado != null) avisoBloqueado.SetActive(false);
    }

    void Start()
    {
        // Si ya estaba depositado antes de salir de la escena (por ir a un minijuego),
        // vuelve a la bandeja, en el mismo sitio donde lo dejaste
        if (Escenas.TryObtenerDeposito(idFinal, out Escenas.DepositoOrgano deposito))
        {
            foreach (ZonaOrganos zona in ZonaOrganos.Todas)
            {
                if (zona.Id == deposito.idBandeja)
                {
                    zona.RestaurarOrgano();
                    break;
                }
            }

            Depositar(deposito.posicion);
        }
    }

    void Update()
    {
        if (Depositado) return;

        if (!EstaAgarrado)
        {
            ActualizarAviso();
            IntentarAgarrar();
            return;
        }

        // Si ya no tengo la herramienta en la mano, el órgano se suelta
        if (Herramienta.HerramientaActual != herramientaQueLoLleva)
        {
            Soltar();
            return;
        }

        // Clic izquierdo: intentar depositar
        if (Input.GetMouseButtonDown(0))
            IntentarDepositar();
    }

    void LateUpdate()
    {
        // Seguir a la herramienta (en LateUpdate para que no vaya un frame atrasado)
        if (EstaAgarrado && !Depositado)
            transform.position = herramientaQueLoLleva.transform.position + offset;
    }

    // true si la herramienta correcta, en la mano, está tocando al órgano
    bool HerramientaTocando()
    {
        Herramienta h = Herramienta.HerramientaActual;
        if (h == null) return false;

        if (herramientaRequerida != "" && h.nombreHerramienta != herramientaRequerida)
            return false;

        Collider2D hCol = h.GetComponent<Collider2D>();
        return hCol != null && col.Distance(hCol).isOverlapped;
    }

    // Muestra el aviso si traigo la herramienta pero el órgano sigue bloqueado
    void ActualizarAviso()
    {
        if (avisoBloqueado == null) return;

        bool mostrar = Bloqueado && HerramientaTocando();
        if (avisoBloqueado.activeSelf != mostrar)
            avisoBloqueado.SetActive(mostrar);
    }

    void IntentarAgarrar()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (organoActual != null) return;

        // No se puede agarrar mientras queden huesos o falte su minijuego
        if (Bloqueado) return;

        Herramienta h = Herramienta.HerramientaActual;
        if (h == null) return;
        if (h.FrameAgarrada == Time.frameCount) return;

        if (!HerramientaTocando()) return;

        herramientaQueLoLleva = h;
        organoActual = this;
        offset = transform.position - h.transform.position;
    }

    bool IntentarDepositar()
    {
        foreach (ZonaOrganos zona in ZonaOrganos.Todas)
        {
            if (zona.EstaSobre(col) && zona.Recibir(this))
                return true;
        }
        return false;
    }

    void Soltar()
    {
        // Antes de caerse, intenta depositarse si está sobre la bandeja
        if (IntentarDepositar()) return;

        herramientaQueLoLleva = null;
        organoActual = null;

        if (volverAlInicioSiSeSuelta)
            transform.position = posicionInicial;
    }

    // Lo llama la zona de depósito: el órgano se queda donde está
    public void Depositar()
    {
        Depositado = true;
        herramientaQueLoLleva = null;
        organoActual = null;

        if (avisoBloqueado != null) avisoBloqueado.SetActive(false);
    }

    // Versión que además lo mueve a un punto concreto
    public void Depositar(Vector3 destino)
    {
        Depositar();
        transform.position = destino;
    }
}
