// Un recurso que se agota con el tiempo (Temporizador, Oxigeno...).
// Permite tratarlos a todos igual sin saber cuál es cuál.
public interface IRecursoLimitado
{
    // 0 = agotado, 1 = lleno
    float Porcentaje { get; }

    void Iniciar();
    void Detener();

    // Gasta una cantidad del recurso (penalización por errores)
    void Consumir(float cantidad);
}
