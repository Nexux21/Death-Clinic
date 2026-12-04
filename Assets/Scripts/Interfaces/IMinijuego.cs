// Contrato común de todos los minijuegos.
public interface IMinijuego
{
    int Puntaje { get; }
    int PuntajeObjetivo { get; }
    bool EnCurso { get; }

    // Termina el minijuego y vuelve al nivel
    void Continuar();
}
