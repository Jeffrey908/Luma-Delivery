
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(100)]
public class ControladorMinimapa : MonoBehaviour
{
    [Header("CAMARA Y AREA DEL MINIMAPA")]
    public Camera camaraMinimapa;
    public RectTransform areaMinimapa;

    [Header("MARCADORES")]
    public RectTransform marcadorRecogida;
    public RectTransform marcadorEntrega;

    [Header("REFERENCIAS DEL JUEGO")]
    public Transform jugador;
    public GestorMisiones gestorMisiones;

    [Header("RUTA NAVMESH")]
    public LineRenderer lineaRuta;
    public float alturaRuta = 0.25f;
    public float distanciaMuestreo = 5f;
    public float intervaloActualizacion = 0.25f;

    private NavMeshPath camino;
    private float proximaActualizacion;

    private Transform ultimoObjetivoRuta;

    private void Awake()
    {
        camino = new NavMeshPath();

        if (lineaRuta != null)
        {
            lineaRuta.useWorldSpace = true;
            lineaRuta.positionCount = 0;
        }
    }

    private void LateUpdate()
    {
        if (gestorMisiones == null ||
            !gestorMisiones.MisionActiva)
        {
            OcultarMarcadores();
            LimpiarRuta();
            ultimoObjetivoRuta = null;
            return;
        }

        bool paqueteRecogido = gestorMisiones.PedidoRecogido;

        Paquete paqueteActual = gestorMisiones.PaqueteActual;
        PuntoEntrega destinoActual = gestorMisiones.DestinoActual;

        Transform objetivoRecogida =
            paqueteActual != null ? paqueteActual.transform : null;

        Transform objetivoEntrega =
            destinoActual != null ? destinoActual.transform : null;

        // Mostrar el marcador del paquete antes de recogerlo.
        ActualizarMarcador(
            marcadorRecogida,
            !paqueteRecogido,
            objetivoRecogida
        );

        // Mostrar el marcador del destino después de recogerlo.
        ActualizarMarcador(
            marcadorEntrega,
            paqueteRecogido,
            objetivoEntrega
        );

        // Determinar el objetivo actual de navegación.
        Transform objetivoActual = paqueteRecogido
            ? objetivoEntrega
            : objetivoRecogida;

        if (objetivoActual == null || jugador == null)
        {
            LimpiarRuta();
            ultimoObjetivoRuta = null;
            return;
        }

        if (lineaRuta == null)
            return;

        // Recalcular inmediatamente cuando cambia el objetivo.
        bool cambioObjetivo = objetivoActual != ultimoObjetivoRuta;

        if (cambioObjetivo || Time.time >= proximaActualizacion)
        {
            proximaActualizacion =
                Time.time + intervaloActualizacion;

            ultimoObjetivoRuta = objetivoActual;

            CalcularRuta(objetivoActual);
        }
    }

    // ==========================================
    // ACTUALIZAR MARCADORES
    // ==========================================

    private void ActualizarMarcador(
        RectTransform marcador,
        bool mostrar,
        Transform objetivo)
    {
        if (marcador == null)
            return;

        if (!mostrar || objetivo == null ||
            camaraMinimapa == null || areaMinimapa == null)
        {
            marcador.gameObject.SetActive(false);
            return;
        }

        Vector3 posicionViewport =
            camaraMinimapa.WorldToViewportPoint(objetivo.position);

        // Ocultar si el objetivo está detrás de la cámara
        // o fuera del área visible del minimapa.
        if (posicionViewport.z <= 0f ||
            posicionViewport.x < 0f ||
            posicionViewport.x > 1f ||
            posicionViewport.y < 0f ||
            posicionViewport.y > 1f)
        {
            marcador.gameObject.SetActive(false);
            return;
        }

        marcador.gameObject.SetActive(true);

        Rect area = areaMinimapa.rect;

        float posicionX =
            (posicionViewport.x - 0.5f) * area.width;

        float posicionY =
            (posicionViewport.y - 0.5f) * area.height;

        marcador.anchoredPosition =
            new Vector2(posicionX, posicionY);
    }

    // ==========================================
    // CALCULAR RUTA CON NAVMESH
    // ==========================================

    private void CalcularRuta(Transform objetivo)
    {
        lineaRuta.positionCount = 0;

        NavMeshHit inicio;

        bool inicioEncontrado = NavMesh.SamplePosition(
            jugador.position,
            out inicio,
            distanciaMuestreo,
            NavMesh.AllAreas
        );

        if (!inicioEncontrado)
        {
            Debug.LogWarning(
                "Minimapa: no se encontró NavMesh cerca de Luma."
            );

            return;
        }

        NavMeshHit destino;

        bool destinoEncontrado = NavMesh.SamplePosition(
            objetivo.position,
            out destino,
            distanciaMuestreo,
            NavMesh.AllAreas
        );

        if (!destinoEncontrado)
        {
            Debug.LogWarning(
                "Minimapa: no se encontró NavMesh cerca del objetivo."
            );

            return;
        }

        bool rutaCalculada = NavMesh.CalculatePath(
            inicio.position,
            destino.position,
            NavMesh.AllAreas,
            camino
        );

        if (!rutaCalculada ||
            camino.status != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning(
                "Minimapa: no se pudo calcular una ruta completa."
            );

            return;
        }

        Vector3[] esquinas = camino.corners;

        if (esquinas.Length < 2)
            return;

        lineaRuta.positionCount = esquinas.Length;

        for (int i = 0; i < esquinas.Length; i++)
        {
            Vector3 posicion = esquinas[i];
            posicion.y += alturaRuta;

            lineaRuta.SetPosition(i, posicion);
        }
    }

    // ==========================================
    // LIMPIAR ELEMENTOS DEL MINIMAPA
    // ==========================================

    private void OcultarMarcadores()
    {
        if (marcadorRecogida != null)
            marcadorRecogida.gameObject.SetActive(false);

        if (marcadorEntrega != null)
            marcadorEntrega.gameObject.SetActive(false);
    }

    private void LimpiarRuta()
    {
        if (lineaRuta != null)
            lineaRuta.positionCount = 0;
    }
}
