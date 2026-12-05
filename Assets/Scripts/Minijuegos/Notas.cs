using UnityEngine;

public enum TipoNota
{
    Normal,   // se golpea con un toque
    Larga,    // hay que MANTENER la tecla hasta que termine
    Mala      // NO se debe golpear: castiga si la presionas
}

public class Notas : MonoBehaviour
{
    public int Carril { get; private set; }
    public TipoNota Tipo { get; private set; }
    public bool Sostenida { get; private set; }
    public bool Perdida { get; private set; }

    private float velocidad;
    private SpriteRenderer sr;
    private float escalaYInicial;
    private float alturaInicial;

    // Solo se usan mientras una nota larga está siendo sostenida
    private float lineaSostenida;
    private float colaSostenida;

    // Altura real de la nota en el mundo (se asume el pivot del sprite en el centro)
    private float AlturaActual => sr.sprite.bounds.size.y * transform.lossyScale.y;

    // Y del extremo que se golpea: el centro (normal/mala) o el borde inferior (larga)
    public float YGolpe => Tipo == TipoNota.Larga
        ? transform.position.y - AlturaActual / 2f
        : transform.position.y;

    // Y del extremo superior (la "cola" de la nota)
    public float YCola => transform.position.y + AlturaActual / 2f;

    // true cuando la cola de una nota sostenida ya llegó a la línea
    public bool Terminada => Sostenida && colaSostenida <= lineaSostenida;

    // Sobrecarga: nota normal
    public void Iniciar(int carril, float vel)
    {
        Iniciar(carril, vel, TipoNota.Normal, 1f);
    }

    // Sobrecarga: nota de cualquier tipo
    public void Iniciar(int carril, float vel, TipoNota tipo, float multiplicadorLargo)
    {
        Carril = carril;
        velocidad = vel;
        Tipo = tipo;
        sr = GetComponent<SpriteRenderer>();

        if (tipo == TipoNota.Larga && multiplicadorLargo > 1f)
        {
            Vector3 e = transform.localScale;
            e.y *= multiplicadorLargo;
            transform.localScale = e;
        }

        escalaYInicial = transform.localScale.y;
        alturaInicial = AlturaActual;

        // El borde inferior de la nota larga aparece donde aparecería una normal
        if (tipo == TipoNota.Larga)
            transform.position += Vector3.up * (alturaInicial / 2f);
    }

    void Update()
    {
        if (!Sostenida)
        {
            transform.position += Vector3.down * velocidad * Time.deltaTime;
            return;
        }

        // Sostenida: la cabeza se queda en la línea y la cola sigue bajando
        colaSostenida -= velocidad * Time.deltaTime;
        float altura = Mathf.Max(0.001f, colaSostenida - lineaSostenida);

        transform.position = new Vector3(
            transform.position.x,
            lineaSostenida + altura / 2f,
            transform.position.z);

        Vector3 e = transform.localScale;
        e.y = escalaYInicial * (altura / alturaInicial);
        transform.localScale = e;
    }

    // El jugador acertó la cabeza de una nota larga: empieza a sostenerla
    public void Sostener(float yLinea)
    {
        Sostenida = true;
        lineaSostenida = yLinea;
        colaSostenida = YCola;
    }

    // La nota pasó sin golpearse: se ve apagada y ya no se puede acertar
    public void MarcarPerdida()
    {
        Perdida = true;

        if (sr != null)
        {
            Color c = Color.gray;
            c.a = 0.35f;
            sr.color = c;
        }
    }
}
