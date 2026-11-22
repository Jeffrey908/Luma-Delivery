
using UnityEngine;

public class CamaraLuma : MonoBehaviour
{
    [Header("OBJETIVO")]
    public Transform objetivo;

    [Header("MOVIMIENTO LUMA")]
    public MovimientoLuma movimientoLuma;

    [Header("POSICION")]
    [Tooltip("Altura del punto al que apunta la camara sobre Luma.")]
    public float alturaObjetivo = 1.5f;

    [Header("ROTACION INICIAL")]
    [Tooltip("Inclinacion vertical de la camara.")]
    public float inclinacionInicial = 30f;

    [Tooltip("Angulo horizontal inicial.")]
    public float anguloInicialY = -5.81f;

    [Header("SEGUIMIENTO")]
    public float velocidadSeguimiento = 10f;

    [Header("ZOOM")]
    public float sensibilidadZoom = 5f;
    public float distanciaInicial = 9f;
    public float distanciaMinima = 4f;
    public float distanciaMaxima = 20f;

    [Header("ROTACION MANUAL")]
    public float sensibilidadMouse = 3f;
    public float anguloMinimo = 10f;
    public float anguloMaximo = 75f;

    [Header("CONTROLES")]
    public KeyCode teclaRestablecer = KeyCode.R;

    private float anguloAutomatico;
    private float anguloManual;
    private float anguloVertical;
    private float distanciaActual;

    private float velocidadAngulo;
    private Vector3 velocidadPosicion;

    private bool inicializado;

    void Start()
    {
        if (objetivo == null)
        {
            Debug.LogError("CamaraLuma: Falta asignar el objetivo.");
            enabled = false;
            return;
        }

        if (movimientoLuma == null)
        {
            Debug.LogError("CamaraLuma: Falta asignar MovimientoLuma.");
            enabled = false;
            return;
        }

        Vector3 posicionInicial = transform.position;

        anguloAutomatico = anguloInicialY;
        anguloManual = 0f;

        anguloVertical = Mathf.Clamp(
            inclinacionInicial,
            anguloMinimo,
            anguloMaximo
        );

        Vector3 puntoObjetivo = objetivo.position +
                                Vector3.up * alturaObjetivo;

        distanciaActual = Vector3.Distance(
            posicionInicial,
            puntoObjetivo
        );

        distanciaActual = Mathf.Clamp(
            distanciaActual,
            distanciaMinima,
            distanciaMaxima
        );

        transform.rotation = Quaternion.LookRotation(
            puntoObjetivo - transform.position,
            Vector3.up
        );

        inicializado = true;
    }

    void LateUpdate()
    {
        if (!inicializado || objetivo == null)
            return;

        ControlarZoom();
        ControlarRotacionManual();

        if (Input.GetKeyDown(teclaRestablecer))
        {
            anguloManual = 0f;
            anguloVertical = inclinacionInicial;
        }

        ActualizarPosicion(false);
    }

    // ==========================================
    // ZOOM
    // ==========================================

    void ControlarZoom()
    {
        float zoom = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(zoom) > 0.001f)
        {
            distanciaActual -= zoom * sensibilidadZoom;

            distanciaActual = Mathf.Clamp(
                distanciaActual,
                distanciaMinima,
                distanciaMaxima
            );
        }
    }

    // ==========================================
    // ROTACION MANUAL CON EL MOUSE
    // ==========================================

    void ControlarRotacionManual()
    {
        float movimientoX = Input.GetAxis("Mouse X");
        float movimientoY = Input.GetAxis("Mouse Y");

        anguloManual += movimientoX * sensibilidadMouse;

        anguloVertical -= movimientoY * sensibilidadMouse;

        anguloVertical = Mathf.Clamp(
            anguloVertical,
            anguloMinimo,
            anguloMaximo
        );
    }

    // ==========================================
    // POSICION Y ROTACION DE LA CAMARA
    // ==========================================

    void ActualizarPosicion(bool inmediata)
    {
        Vector3 puntoObjetivo = objetivo.position +
                                Vector3.up * alturaObjetivo;

        float anguloFinal = anguloAutomatico + anguloManual;

        Quaternion rotacion = Quaternion.Euler(
            anguloVertical,
            anguloFinal,
            0f
        );

        Vector3 desplazamiento = rotacion * new Vector3(
            0f,
            0f,
            -distanciaActual
        );

        Vector3 posicionDeseada = puntoObjetivo + desplazamiento;

        if (inmediata)
        {
            transform.position = posicionDeseada;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                posicionDeseada,
                ref velocidadPosicion,
                1f / Mathf.Max(0.01f, velocidadSeguimiento)
            );
        }

        transform.rotation = Quaternion.LookRotation(
            puntoObjetivo - transform.position,
            Vector3.up
        );
    }

    // ==========================================
    // ANGULO PARA MOVIMIENTO LUMA
    // ==========================================

    public float ObtenerAnguloYActual()
    {
        return anguloAutomatico + anguloManual;
    }

    // ==========================================
    // RESTABLECER CAMARA
    // ==========================================

    public void RestablecerCamara()
    {
        anguloManual = 0f;
        anguloVertical = inclinacionInicial;
    }
}
