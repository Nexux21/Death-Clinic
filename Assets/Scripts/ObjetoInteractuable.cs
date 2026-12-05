using UnityEngine;

// Clase abstracta: reúne lo que comparten Hueso y ZonaOperacion
// (detectar la herramienta correcta, mostrar la señal y esperar la tecla).
// Cada hijo solo decide QUÉ pasa al interactuar.
public abstract class ObjetoInteractuable : MonoBehaviour, IInteractuable
{
    [Header("Interacción")]
    [Tooltip("Señal tipo 'Presiona E' (opcional, hijo del objeto)")]
    [SerializeField] protected GameObject senal;
    [SerializeField] protected KeyCode tecla = KeyCode.E;
    [Tooltip("Déjalo vacío para aceptar cualquier herramienta")]
    [SerializeField] protected string herramientaRequerida = "";

    protected Collider2D col;

    // Un hijo puede deshabilitar la interacción temporalmente
    protected virtual bool Habilitado => true;

    // virtual: un hijo puede añadir condiciones extra (ej. huesos pendientes)
    public virtual bool PuedeInteractuar => HayHerramientaCorrecta();

    // Método abstracto: cada hijo lo implementa a su manera (polimorfismo)
    public abstract void Interactuar();

    protected virtual void Awake()
    {
        col = GetComponent<Collider2D>();
        if (senal != null) senal.SetActive(false);
    }

    protected virtual void Update()
    {
        if (!Habilitado) return;

        bool herramientaCerca = PuedeInteractuar;

        if (senal != null && senal.activeSelf != herramientaCerca)
            senal.SetActive(herramientaCerca);

        if (herramientaCerca && Input.GetKeyDown(tecla))
            Interactuar();
    }

    protected bool HayHerramientaCorrecta()
    {
        Herramienta herramienta = Herramienta.HerramientaActual;
        if (herramienta == null || col == null) return false;

        if (herramientaRequerida != "" &&
            herramienta.nombreHerramienta != herramientaRequerida)
            return false;

        Collider2D herramientaCol = herramienta.GetComponent<Collider2D>();
        return herramientaCol != null && col.Distance(herramientaCol).isOverlapped;
    }

    protected void OcultarSenal()
    {
        if (senal != null) senal.SetActive(false);
    }
}
