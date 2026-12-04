using UnityEngine;

public class Notas : MonoBehaviour
{
    public int Carril { get; private set; }

    private float velocidad;

    public void Iniciar(int carril, float vel)
    {
        Carril = carril;
        velocidad = vel;
    }

    void Update()
    {
        transform.position += Vector3.down * velocidad * Time.deltaTime;
    }
}