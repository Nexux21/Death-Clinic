using TMPro;
using UnityEngine;

// Clase abstracta: define el "esqueleto" de todos los minijuegos
// (puntaje, panel final, volver al nivel). Cada minijuego solo implementa
// lo propio: cómo se juega, y qué limpiar al terminar.
public abstract class MinijuegoBase : MonoBehaviour, IMinijuego
{
    [Header("Puntaje")]
    [SerializeField] protected int puntajeObjetivo = 10;
    [SerializeField] protected TextMeshProUGUI textoPuntaje;

    [Header("Al terminar")]
    [Tooltip("Panel a pantalla completa (debe estar desactivado en la Hierarchy)")]
    [SerializeField] protected GameObject panelFinal;
    [Tooltip("Si está activo, esperas a que un botón del panel llame a Continuar()")]
    [SerializeField] protected bool esperarBoton = false;
    [Tooltip("Segundos que se ve el panel antes de volver al nivel")]
    [SerializeField] protected float retrasoVolver = 2f;

    protected int puntaje;
    protected bool activo;

    // --- IMinijuego ---
    public int Puntaje => puntaje;
    public int PuntajeObjetivo => puntajeObjetivo;
    public bool EnCurso => activo;

    // --- Métodos abstractos: cada minijuego los implementa a su manera ---

    // Prepara el minijuego. Devuelve false si falta algo por configurar.
    protected abstract bool Preparar();

    // Lógica de juego de cada frame (solo se llama mientras está en curso)
    protected abstract void ActualizarMinijuego();

    // Quita lo que quede en pantalla (círculos, notas...)
    protected abstract void LimpiarAlTerminar();

    // --- Flujo común ---

    protected virtual void Start()
    {
        if (panelFinal != null) panelFinal.SetActive(false);
        ActualizarTexto();
        activo = Preparar();
    }

    void Update()
    {
        if (!activo) return;
        ActualizarMinijuego();
    }

    protected void SumarPunto()
    {
        puntaje++;
        ActualizarTexto();

        if (puntaje >= puntajeObjetivo)
            Terminar();
    }

    protected void ActualizarTexto()
    {
        if (textoPuntaje != null)
            textoPuntaje.text = puntaje + " / " + puntajeObjetivo;
    }

    protected virtual void Terminar()
    {
        activo = false;

        LimpiarAlTerminar();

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
}
