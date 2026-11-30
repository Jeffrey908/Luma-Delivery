
using UnityEngine;

public class InteraccionLuma : MonoBehaviour
{
    [Header("DETECCION")]
    public float radioDeteccion = 2f;

    [Header("GESTION DE MISIONES")]
    public GestorMisiones gestorMisiones;

    [Header("INTERFAZ")]
    public InterfazPedidos interfaz;
    public UIInventario inventario;

    private Paquete paqueteCercano;
    private PuntoEntrega puntoEntregaCercano;

    private Paquete ultimoPaqueteDetectado;
    private PuntoEntrega ultimoPuntoDetectado;

    private bool tienePaquete;
    private bool estadoInventarioInicializado;
    private bool ultimoEstadoInventario;

    private void Update()
    {
        SincronizarInventario();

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

    private void SincronizarInventario()
    {
        if (gestorMisiones == null)
            return;

        bool estadoActual = gestorMisiones.PedidoRecogido;

        tienePaquete = estadoActual;

        if (!estadoInventarioInicializado ||
            estadoActual != ultimoEstadoInventario)
        {
            if (inventario != null)
                inventario.ActualizarInventario(estadoActual ? 1 : 0);

            ultimoEstadoInventario = estadoActual;
            estadoInventarioInicializado = true;

            Debug.Log(
                estadoActual
                    ? "Inventario sincronizado: paquete x1."
                    : "Inventario sincronizado: paquete x0."
            );
        }
    }

    private void DetectarObjetos()
    {
        paqueteCercano = null;
        puntoEntregaCercano = null;

        if (gestorMisiones == null ||
            !gestorMisiones.MisionActiva)
        {
            ActualizarIndicadores();
            return;
        }

        if (!tienePaquete)
        {
            Collider[] objetosCercanos = Physics.OverlapSphere(
                transform.position,
                radioDeteccion,
                ~0,
                QueryTriggerInteraction.Collide
            );

            float distanciaMinima = float.MaxValue;

            foreach (Collider objeto in objetosCercanos)
            {
                Paquete paquete =
                    objeto.GetComponentInParent<Paquete>();

                if (paquete == null ||
                    !gestorMisiones.EsPaqueteActual(paquete))
                {
                    continue;
                }

                Vector3 puntoMasCercano =
                    objeto.ClosestPoint(transform.position);

                float distancia = Vector3.Distance(
                    transform.position,
                    puntoMasCercano
                );

                if (distancia < distanciaMinima)
                {
                    distanciaMinima = distancia;
                    paqueteCercano = paquete;
                }
            }
        }
        else
        {
            PuntoEntrega destino = gestorMisiones.DestinoActual;

            if (destino != null)
            {
                float distancia = Vector3.Distance(
                    transform.position,
                    destino.transform.position
                );

                if (distancia <= radioDeteccion)
                    puntoEntregaCercano = destino;
            }
        }

        ActualizarIndicadores();
    }

    private void ActualizarIndicadores()
    {
        if (paqueteCercano == ultimoPaqueteDetectado &&
            puntoEntregaCercano == ultimoPuntoDetectado)
        {
            return;
        }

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

    private void RecogerPaquete()
    {
        if (paqueteCercano == null ||
            gestorMisiones == null)
        {
            return;
        }

        if (!gestorMisiones.RegistrarRecogida(paqueteCercano))
            return;

        tienePaquete = true;

        if (inventario != null)
            inventario.ActualizarInventario(1);

        ultimoEstadoInventario = true;
        estadoInventarioInicializado = true;

        if (interfaz != null)
            interfaz.OcultarIndicadores();

        Debug.Log("Luma ha recogido el paquete.");

        paqueteCercano = null;
        puntoEntregaCercano = null;

        ultimoPaqueteDetectado = null;
        ultimoPuntoDetectado = null;
    }

    private void EntregarPaquete()
    {
        if (gestorMisiones == null || !tienePaquete)
            return;

        if (!gestorMisiones.CompletarEntrega())
            return;

        tienePaquete = false;

        if (inventario != null)
            inventario.ActualizarInventario(0);

        ultimoEstadoInventario = false;
        estadoInventarioInicializado = true;

        if (interfaz != null)
            interfaz.OcultarIndicadores();

        Debug.Log("Luma ha completado la entrega.");

        paqueteCercano = null;
        puntoEntregaCercano = null;

        ultimoPaqueteDetectado = null;
        ultimoPuntoDetectado = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            radioDeteccion
        );
    }
}
