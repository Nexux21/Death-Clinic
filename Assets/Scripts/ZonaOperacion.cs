using UnityEngine;

public class ZonaOperacion : ObjetoInteractuable
{
    [Header("Cambio de escena")]
    [Tooltip("Nombre exacto de la escena a la que te lleva")]
    [SerializeField] private string escenaDestino = "";
    [Tooltip("Identificador único (si lo dejas vacío usa el nombre del objeto)")]
    [SerializeField] private string idZona = "";

    [Header("Requisitos")]
    [Tooltip("Si está activo, no se puede entrar mientras queden huesos sin disolver")]
    [SerializeField] private bool requiereHuesosDisueltos = true;
    [Tooltip("Aviso tipo 'Disuelve los huesos primero' (opcional, hijo de la zona)")]
    [SerializeField] private GameObject senalBloqueada;

    private string IdFinal => idZona != "" ? idZona : gameObject.name;

    // Otros scripts (ej. Organo) lo usan para saber si esta zona ya se completó
    public string Id => IdFinal;

    // La zona está bloqueada mientras quede algún hueso en la escena
    private bool Bloqueada => requiereHuesosDisueltos && Hueso.QuedanHuesos;

    // Solo se puede interactuar si no está bloqueada
    public override bool PuedeInteractuar => base.PuedeInteractuar && !Bloqueada;

    protected override void Awake()
    {
        base.Awake();

        if (senalBloqueada != null) senalBloqueada.SetActive(false);

        // Si ya la completé antes, no debe aparecer al volver
        if (Escenas.EstaCompletada(IdFinal))
            gameObject.SetActive(false);
    }

    protected override void Update()
    {
        base.Update();

        // Si traigo la herramienta pero aún quedan huesos, aviso por qué no puedo entrar
        if (senalBloqueada == null) return;

        bool mostrar = Bloqueada && HayHerramientaCorrecta();
        if (senalBloqueada.activeSelf != mostrar)
            senalBloqueada.SetActive(mostrar);
    }

    // Implementación propia de Interactuar: viajar al minijuego
    public override void Interactuar()
    {
        // Seguridad extra: nunca entrar con huesos pendientes
        if (Bloqueada) return;

        if (escenaDestino == "")
        {
            Debug.LogError("A " + gameObject.name +
                           " le falta el nombre de la Escena Destino en el Inspector.");
            return;
        }

        Escenas.IrAEscena(escenaDestino, IdFinal);
    }
}
