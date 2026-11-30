
using UnityEngine;

public class CamaraCinematicaMenu : MonoBehaviour
{
    [Header("PUNTOS DEL RECORRIDO")]
    [SerializeField] private Transform[] puntosRecorrido;

    [Header("VELOCIDAD")]
    [SerializeField] private float velocidadMovimiento = 2.5f;
    [SerializeField] private float velocidadRotacion = 2f;

    [Header("LLEGADA")]
    [SerializeField] private float distanciaLlegada = 0.2f;

    private int indiceActual;

    private void Start()
    {
        if (puntosRecorrido == null || puntosRecorrido.Length < 2)
        {
            Debug.LogError(
                "CamaraCinematicaMenu: se necesitan al menos dos puntos."
            );

            enabled = false;
            return;
        }

        for (int i = 0; i < puntosRecorrido.Length; i++)
        {
            if (puntosRecorrido[i] == null)
            {
                Debug.LogError(
                    "CamaraCinematicaMenu: hay un punto sin asignar."
                );

                enabled = false;
                return;
            }
        }

        // Iniciar exactamente en el primer punto.
        transform.SetPositionAndRotation(
            puntosRecorrido[0].position,
            puntosRecorrido[0].rotation
        );

        indiceActual = 1;
    }

    private void Update()
    {
        Transform destino = puntosRecorrido[indiceActual];

        transform.position = Vector3.MoveTowards(transform.position,destino.position, velocidadMovimiento * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            destino.rotation,
            velocidadRotacion * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            destino.position
        ) <= distanciaLlegada)
        {
            indiceActual++;

            if (indiceActual >= puntosRecorrido.Length)
                indiceActual = 0;
        }
    }
}
