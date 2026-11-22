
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

    [Header("OBJETIVOS DEL JUEGO")]
    public Transform jugador;
    public Paquete paquete;
    public PuntoEntrega puntoEntrega;

    [Header("RUTA NAVMESH")]
    public LineRenderer lineaRuta;
    public float alturaRuta = 0.25f;
    public float distanciaMuestreo = 5f;
    public float intervaloActualizacion = 0.25f;

    private NavMeshPath camino;
    private float proximaActualizacion;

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
        if (paquete == null || puntoEntrega == null)
            return;

        bool paqueteRecogido = paquete.EstaRecogido;
        bool entregaCompletada = puntoEntrega.EntregaCompletada;

        // ACTUALIZAR MARCADOR DE RECOGIDA
        if (camaraMinimapa != null &&
            areaMinimapa != null &&
            marcadorRecogida != null)
        {
            ActualizarMarcador(
                marcadorRecogida,
                !paqueteRecogido && !entregaCompletada,
                paquete.transform
            );
        }

        // ACTUALIZAR MARCADOR DE ENTREGA
        if (camaraMinimapa != null &&
            areaMinimapa != null &&
            marcadorEntrega != null)
        {
            ActualizarMarcador(
                marcadorEntrega,
                paqueteRecogido && !entregaCompletada,
                puntoEntrega.transform
            );
        }

        // DETERMINAR OBJETIVO ACTUAL
        Transform objetivoActual = null;

        if (!entregaCompletada)
        {
            objetivoActual = paqueteRecogido
                ? puntoEntrega.transform
                : paquete.transform;
        }

        // ACTUALIZAR RUTA
        if (lineaRuta != null)
        {
            if (objetivoActual == null || jugador == null)
            {
                lineaRuta.positionCount = 0;
                return;
            }

            if (Time.time >= proximaActualizacion)
            {
                proximaActualizacion =
                    Time.time + intervaloActualizacion;

                CalcularRuta(objetivoActual);
            }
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
        if (!mostrar || objetivo == null)
        {
            marcador.gameObject.SetActive(false);
            return;
        }

        Vector3 posicionViewport =
            camaraMinimapa.WorldToViewportPoint(objetivo.position);

        if (posicionViewport.z <= 0f)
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

        // Buscar la posición navegable de Luma.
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

        // Buscar la posición navegable del objetivo.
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

        // Calcular el camino entre ambos puntos.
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

        // Dibujar la ruta sobre el suelo.
        lineaRuta.positionCount = esquinas.Length;

        for (int i = 0; i < esquinas.Length; i++)
        {
            Vector3 posicion = esquinas[i];

            posicion.y += alturaRuta;

            lineaRuta.SetPosition(i, posicion);
        }
    }
}
