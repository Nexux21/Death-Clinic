// Todo lo que el jugador puede activar con una herramienta y una tecla
// (huesos, zonas de operación...).
public interface IInteractuable
{
    // true si hay una herramienta válida tocando el objeto
    bool PuedeInteractuar { get; }

    // Lo que ocurre al interactuar (cada objeto lo hace a su manera)
    void Interactuar();
}
