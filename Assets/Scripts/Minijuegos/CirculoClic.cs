using UnityEngine;

public class CirculoClic : MonoBehaviour
{
    private MinijuegoCorazon minijuego;
    private float duracion = 2f;
    private float tiempo;
    private Vector3 escalaBase;

    void Awake()
    {
        escalaBase = transform.localScale;
    }

    public void Iniciar(MinijuegoCorazon mj, float vida)
    {
        minijuego = mj;
        duracion = vida;
    }

    void Update()
    {
        tiempo += Time.deltaTime;

        // Se va encogiendo para dar sensación de urgencia
        float p = Mathf.Clamp01(tiempo / duracion);
        transform.localScale = escalaBase * (1f - p * 0.6f);

        // Si no lo clickeas a tiempo, desaparece (sin penalización)
        if (tiempo >= duracion)
        {
            minijuego.CirculoPerdido();
            Destroy(gameObject);
        }
    }
}