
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

    private Transform objetivoRecogida;
    private Transform objetivoEntrega;

    private RectTransform canvasRect;

    private void Awake()
    {
        if (camara == null)
            camara = Camera.main;

        if (canvas == null)
            canvas = GetComponent<Canvas>();

        if (canvas != null)
            canvasRect = canvas.GetComponent<RectTransform>();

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

        if (camara == null)
            Debug.LogError("InterfazPedidos: falta asignar la cámara.");

        if (canvasRect == null)
            Debug.LogError("InterfazPedidos: falta asignar el Canvas principal.");

        if (indicadorRecogida == null)
            Debug.LogError("InterfazPedidos: falta asignar el indicador de recogida.");

        if (indicadorEntrega == null)
            Debug.LogError("InterfazPedidos: falta asignar el indicador de entrega.");

        if (textoIndicadorRecogida == null)
            Debug.LogError("InterfazPedidos: falta el texto del indicador de recogida.");

        if (textoIndicadorEntrega == null)
            Debug.LogError("InterfazPedidos: falta el texto del indicador de entrega.");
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

    private void ActivarIndicador(
        RectTransform indicador,
        TMP_Text texto,
        bool activo
    )
    {
        if (indicador == null)
            return;

        indicador.gameObject.SetActive(activo);

        if (texto != null)
            texto.gameObject.SetActive(activo);
    }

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

    private void ActualizarPosicionIndicador(
        RectTransform indicador,
        TMP_Text texto,
        Transform objetivo
    )
    {
        if (indicador == null || objetivo == null ||
            camara == null || canvasRect == null)
            return;

        Vector3 posicionMundo =
            objetivo.position + desplazamientoIndicador;

        Vector3 posicionPantalla =
            camara.WorldToScreenPoint(posicionMundo);

        if (posicionPantalla.z <= 0f)
        {
            ActivarIndicador(indicador, texto, false);
            return;
        }

        Camera camaraCanvas = null;

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            camaraCanvas = canvas.worldCamera != null
                ? canvas.worldCamera
                : camara;
        }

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

        indicador.anchoredPosition = posicionLocal;

        ActivarIndicador(indicador, texto, true);
    }
}
