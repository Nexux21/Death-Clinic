using UnityEngine;

public class ZonaOperacion : ObjetoInteractuable
{
    [Header("Cambio de escena")]
    [Tooltip("Nombre exacto de la escena a la que te lleva")]
    [SerializeField] private string escenaDestino = "";
    [Tooltip("Identificador único (si lo dejas vacío usa el nombre del objeto)")]
    [SerializeField] private string idZona = "";

    private string IdFinal => idZona != "" ? idZona : gameObject.name;

    protected override void Awake()
    {
        base.Awake();

        // Si ya la completé antes, no debe aparecer al volver
        if (Escenas.EstaCompletada(IdFinal))
            gameObject.SetActive(false);
    }

    // Implementación propia de Interactuar: viajar al minijuego
    public override void Interactuar()
    {
        if (escenaDestino == "")
        {
            Debug.LogError("A " + gameObject.name +
                           " le falta el nombre de la Escena Destino en el Inspector.");
            return;
        }

        Escenas.IrAEscena(escenaDestino, IdFinal);
    }
}
