using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ZonaOrganos : MonoBehaviour
{
    public static readonly List<ZonaOrganos> Todas = new List<ZonaOrganos>();

    [Tooltip("Déjalo vacío para aceptar cualquier órgano")]
    [SerializeField] private string tipoAceptado = "";
    [SerializeField] private int organosNecesarios = 1;

    [Tooltip("Si está activo, el órgano se acomoda en el punto de depósito")]
    [SerializeField] private bool centrarOrgano = false;
    [Tooltip("Dónde se coloca el órgano si Centrar Organo está activo (opcional)")]
    [SerializeField] private Transform puntoDeposito;

    [Header("Al completar")]
    [Tooltip("Escena a cargar cuando se llene (vacío = no cambia de escena)")]
    [SerializeField] private string escenaAlCompletar = "Victory";
    [Tooltip("Segundos de espera para ver el último órgano antes de cambiar")]
    [SerializeField] private float retraso = 1f;
    [SerializeField] private UnityEvent alCompletar;

    [Header("Identificación")]
    [Tooltip("Único por bandeja (si lo dejas vacío usa el nombre del objeto)")]
    [SerializeField] private string idBandeja = "";

    private Collider2D zonaCol;
    private int depositados;

    public string Id => idBandeja != "" ? idBandeja : gameObject.name;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        Todas.Clear();
    }

    void Awake()
    {
        zonaCol = GetComponent<Collider2D>();
    }

    void OnEnable()
    {
        Todas.Add(this);
    }

    void OnDisable()
    {
        Todas.Remove(this);
    }

    public bool EstaSobre(Collider2D otro)
    {
        return zonaCol.Distance(otro).isOverlapped;
    }

    public bool Recibir(Organo organo)
    {
        if (depositados >= organosNecesarios) return false;

        if (tipoAceptado != "" && organo.TipoOrgano != tipoAceptado)
            return false;

        depositados++;

        if (centrarOrgano)
        {
            Vector3 destino = puntoDeposito != null
                ? puntoDeposito.position
                : transform.position;
            organo.Depositar(destino);
        }
        else
        {
            organo.Depositar();
        }

        // Se recuerda para que siga en la bandeja al volver de un minijuego
        Escenas.RegistrarOrganoDepositado(organo.IdOrgano, Id, organo.transform.position);

        Debug.Log("Depositado: " + organo.TipoOrgano +
                  " (" + depositados + "/" + organosNecesarios + ")");

        if (depositados >= organosNecesarios)
            Completar();

        return true;
    }

    // Lo llama un órgano que ya estaba depositado cuando se recarga la escena:
    // cuenta como entregado, sin disparar la victoria ni mover nada
    public void RestaurarOrgano()
    {
        depositados++;
    }

    void Completar()
    {
        // Al ganar, congela tiempo y oxígeno para no perder durante el retraso
        DetenerRecursos();

        alCompletar.Invoke();

        if (escenaAlCompletar != "")
            Invoke(nameof(CargarEscena), retraso);
    }

    // Polimorfismo por interfaz: no importa si es el Temporizador o el Oxigeno,
    // todos los IRecursoLimitado se detienen igual
    void DetenerRecursos()
    {
        foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (mb is IRecursoLimitado recurso)
                recurso.Detener();
        }
    }

    void CargarEscena()
    {
        // Registra la victoria (récord, estadísticas) y carga la escena
        Escenas.IrAVictoria(escenaAlCompletar);
    }
}