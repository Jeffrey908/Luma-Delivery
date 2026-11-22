
using System.Collections;
using TMPro;
using UnityEngine;

public class InterfazPedidos : MonoBehaviour
{
    [Header("CAMARA")]
    public Camera camara;

    [Header("CANVAS PRINCIPAL")]
    public Canvas canvas;

    [Header("INDICADORES - OBJETOS PADRE")]
    public RectTransform indicadorRecogida;
    public RectTransform indicadorEntrega;

    [Header("TEXTOS HIJOS")]
    public TMP_Text textoIndicadorRecogida;
    public TMP_Text textoIndicadorEntrega;

    [Header("POSICIONAMIENTO")]
    public Vector3 desplazamientoIndicador =
        new Vector3(0f, 1.5f, 0f);

    [Header("NOTIFICACIONES")]
    public GameObject panelNotificacion;
    public TMP_Text textoNotificacion;
    public float duracionNotificacion = 3f;

    private Transform objetivoRecogida;
    private Transform objetivoEntrega;

    private RectTransform canvasRect;
    private Coroutine rutinaNotificacion;

    private void Awake()
    {
        if (camara == null)
            camara = Camera.main;

        if (canvas == null)
            canvas = GetComponent<Canvas>();

        if (canvas != null)
        {
            canvasRect = canvas.GetComponent<RectTransform>();
        }

        // Buscar automáticamente los textos hijos.
        if (indicadorRecogida != null &&
            textoIndicadorRecogida == null)
        {
            textoIndicadorRecogida =
                indicadorRecogida.GetComponentInChildren<TMP_Text>(true);
        }

        if (indicadorEntrega != null &&
            textoIndicadorEntrega == null)
        {
            textoIndicadorEntrega =
                indicadorEntrega.GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void Start()
    {
        OcultarIndicadores();

        if (panelNotificacion != null)
            panelNotificacion.SetActive(false);

        if (camara == null)
            Debug.LogError("InterfazPedidos: falta asignar la cámara.");

        if (canvasRect == null)
            Debug.LogError("InterfazPedidos: falta asignar el Canvas principal.");

        if (indicadorRecogida == null)
            Debug.LogError("InterfazPedidos: falta asignar el objeto padre de recogida.");

        if (indicadorEntrega == null)
            Debug.LogError("InterfazPedidos: falta asignar el objeto padre de entrega.");

        if (textoIndicadorRecogida == null)
            Debug.LogError("InterfazPedidos: no se encontró el texto hijo de recogida.");

        if (textoIndicadorEntrega == null)
            Debug.LogError("InterfazPedidos: no se encontró el texto hijo de entrega.");
    }

    private void LateUpdate()
    {
        ActualizarPosicionIndicador(
            indicadorRecogida,
            textoIndicadorRecogida,
            objetivoRecogida
        );

        ActualizarPosicionIndicador(
            indicadorEntrega,
            textoIndicadorEntrega,
            objetivoEntrega
        );
    }

    // ==========================================
    // MOSTRAR INDICADORES
    // ==========================================

    public void MostrarIndicadorRecogida(Transform objetivo)
    {
        if (objetivo == null || indicadorRecogida == null)
            return;

        objetivoRecogida = objetivo;
        objetivoEntrega = null;

        ActivarIndicador(
            indicadorEntrega,
            textoIndicadorEntrega,
            false
        );

        ActualizarPosicionIndicador(
            indicadorRecogida,
            textoIndicadorRecogida,
            objetivoRecogida
        );
    }

    public void MostrarIndicadorEntrega(Transform objetivo)
    {
        if (objetivo == null || indicadorEntrega == null)
            return;

        objetivoEntrega = objetivo;
        objetivoRecogida = null;

        ActivarIndicador(
            indicadorRecogida,
            textoIndicadorRecogida,
            false
        );

        ActualizarPosicionIndicador(
            indicadorEntrega,
            textoIndicadorEntrega,
            objetivoEntrega
        );
    }

    // ==========================================
    // ACTIVAR / DESACTIVAR PADRE E HIJO
    // ==========================================

    private void ActivarIndicador(
        RectTransform indicador,
        TMP_Text texto,
        bool activo
    )
    {
        if (indicador == null)
            return;

        // Primero se activa o desactiva el objeto padre.
        indicador.gameObject.SetActive(activo);

        // Después se controla explícitamente el texto hijo.
        if (texto != null)
        {
            texto.gameObject.SetActive(activo);
        }
    }

    // ==========================================
    // OCULTAR INDICADORES
    // ==========================================

    public void OcultarIndicadores()
    {
        objetivoRecogida = null;
        objetivoEntrega = null;

        ActivarIndicador(
            indicadorRecogida,
            textoIndicadorRecogida,
            false
        );

        ActivarIndicador(
            indicadorEntrega,
            textoIndicadorEntrega,
            false
        );
    }

    // ==========================================
    // ACTUALIZAR POSICION EN PANTALLA
    // ==========================================

    private void ActualizarPosicionIndicador(
        RectTransform indicador,
        TMP_Text texto,
        Transform objetivo
    )
    {
        if (indicador == null || objetivo == null ||
            camara == null || canvasRect == null)
        {
            return;
        }

        // Posición del objetivo en el mundo 3D.
        Vector3 posicionMundo =
            objetivo.position + desplazamientoIndicador;

        // Convertir coordenadas del mundo a pantalla.
        Vector3 posicionPantalla =
            camara.WorldToScreenPoint(posicionMundo);

        // Si el objetivo está detrás de la cámara, ocultar.
        if (posicionPantalla.z <= 0f)
        {
            ActivarIndicador(indicador, texto, false);
            return;
        }

        // Obtener la cámara correcta según el Canvas.
        Camera camaraCanvas = null;

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            camaraCanvas = canvas.worldCamera != null
                ? canvas.worldCamera
                : camara;
        }

        // Convertir coordenadas de pantalla a coordenadas locales
        // del Canvas principal.
        bool conversionCorrecta =
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                posicionPantalla,
                camaraCanvas,
                out Vector2 posicionLocal
            );

        if (!conversionCorrecta)
        {
            ActivarIndicador(indicador, texto, false);
            return;
        }

        // Posicionar el OBJETO PADRE.
        indicador.anchoredPosition = posicionLocal;

        // Activar padre e hijo.
        // El texto conserva su posición local dentro del padre.
        ActivarIndicador(indicador, texto, true);
    }

    // ==========================================
    // NOTIFICACIONES
    // ==========================================

    public void MostrarNotificacion(string mensaje)
    {
        if (panelNotificacion == null ||
            textoNotificacion == null)
            return;

        textoNotificacion.text = mensaje;

        panelNotificacion.SetActive(true);

        if (rutinaNotificacion != null)
            StopCoroutine(rutinaNotificacion);

        rutinaNotificacion =
            StartCoroutine(OcultarNotificacionDespues());
    }

    private IEnumerator OcultarNotificacionDespues()
    {
        yield return new WaitForSeconds(duracionNotificacion);

        if (panelNotificacion != null)
            panelNotificacion.SetActive(false);

        rutinaNotificacion = null;
    }
}
