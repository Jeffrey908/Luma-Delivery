
using UnityEngine;

public class InteraccionLuma : MonoBehaviour
{
    [Header("DETECCION")]
    public float radioDeteccion = 2f;

    [Header("INTERFAZ")]
    public InterfazPedidos interfaz;
    public UIInventario inventario;

    private Paquete paqueteCercano;
    private PuntoEntrega puntoEntregaCercano;

    private Paquete ultimoPaqueteDetectado;
    private PuntoEntrega ultimoPuntoDetectado;

    private bool tienePaquete;

    void Update()
    {
        DetectarObjetos();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (tienePaquete && puntoEntregaCercano != null)
            {
                EntregarPaquete();
            }
            else if (!tienePaquete && paqueteCercano != null)
            {
                RecogerPaquete();
            }
        }
    }

    // ==========================================
    // DETECCION DE OBJETOS CERCANOS
    // ==========================================

    void DetectarObjetos()
    {
        paqueteCercano = null;
        puntoEntregaCercano = null;

        Collider[] objetosCercanos = Physics.OverlapSphere(
            transform.position,
            radioDeteccion,
            ~0,
            QueryTriggerInteraction.Collide
        );

        float distanciaMinima = float.MaxValue;

        foreach (Collider objeto in objetosCercanos)
        {
            Vector3 puntoMasCercano =
                objeto.ClosestPoint(transform.position);

            float distancia = Vector3.Distance(
                transform.position,
                puntoMasCercano
            );

            if (!tienePaquete)
            {
                Paquete paquete =
                    objeto.GetComponentInParent<Paquete>();

                if (paquete != null &&
                    !paquete.EstaRecogido &&
                    distancia < distanciaMinima)
                {
                    distanciaMinima = distancia;
                    paqueteCercano = paquete;
                }
            }
            else
            {
                PuntoEntrega punto =
                    objeto.GetComponentInParent<PuntoEntrega>();

                if (punto != null &&
                    !punto.EntregaCompletada &&
                    distancia < distanciaMinima)
                {
                    distanciaMinima = distancia;
                    puntoEntregaCercano = punto;
                }
            }
        }

        // Actualizar interfaz cuando cambia el objetivo.
        if (paqueteCercano != ultimoPaqueteDetectado ||
            puntoEntregaCercano != ultimoPuntoDetectado)
        {
            if (interfaz != null)
            {
                interfaz.OcultarIndicadores();

                if (paqueteCercano != null)
                {
                    interfaz.MostrarIndicadorRecogida(
                        paqueteCercano.transform
                    );

                    Debug.Log("Pulsa E para recoger el paquete.");
                }
                else if (puntoEntregaCercano != null)
                {
                    interfaz.MostrarIndicadorEntrega(
                        puntoEntregaCercano.transform
                    );

                    Debug.Log("Pulsa E para entregar el paquete.");
                }
            }

            ultimoPaqueteDetectado = paqueteCercano;
            ultimoPuntoDetectado = puntoEntregaCercano;
        }
    }

    // ==========================================
    // RECOGER PAQUETE
    // ==========================================

    void RecogerPaquete()
    {
        if (paqueteCercano == null)
            return;

        paqueteCercano.Recoger();

        tienePaquete = true;

        // Actualizar inventario.
        if (inventario != null)
        {
            inventario.ActualizarInventario(1);
        }

        if (interfaz != null)
        {
            interfaz.OcultarIndicadores();

            interfaz.MostrarNotificacion(
                "PAQUETE RECOGIDO\nAñadido al inventario."
            );
        }

        Debug.Log("Luma ha recogido el paquete.");

        paqueteCercano = null;
        ultimoPaqueteDetectado = null;

        puntoEntregaCercano = null;
        ultimoPuntoDetectado = null;
    }

    // ==========================================
    // ENTREGAR PAQUETE
    // ==========================================

    void EntregarPaquete()
    {
        if (puntoEntregaCercano == null || !tienePaquete)
            return;

        puntoEntregaCercano.CompletarEntrega();

        tienePaquete = false;

        // Vaciar inventario.
        if (inventario != null)
        {
            inventario.ActualizarInventario(0);
        }

        if (interfaz != null)
        {
            interfaz.OcultarIndicadores();

            interfaz.MostrarNotificacion(
                "ENTREGA COMPLETADA\nPaquete entregado correctamente."
            );
        }

        Debug.Log("Luma ha completado la entrega.");

        puntoEntregaCercano = null;
        ultimoPuntoDetectado = null;

        paqueteCercano = null;
        ultimoPaqueteDetectado = null;
    }

    // ==========================================
    // VISUALIZACION DEL RADIO DE DETECCION
    // ==========================================

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            radioDeteccion
        );
    }
}
