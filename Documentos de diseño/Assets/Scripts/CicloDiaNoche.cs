
using UnityEngine;

public class CicloDiaNoche : MonoBehaviour
{
    [Header("SOL")]
    public Light luzSolar;
    public Transform solVisual;
    public Transform centroTrayectoria;

    [Header("DURACION DEL CICLO EN MINUTOS")]
    [Min(0.1f)] public float duracionDia = 72f;
    [Min(0.1f)] public float duracionNoche = 24f;

    [Header("HORA INICIAL")]
    [Range(0f, 24f)] public float horaInicial = 8f;

    [Header("TRAYECTORIA")]
    [Min(10f)] public float radioTrayectoria = 150f;

    [Header("ILUMINACION SOLAR")]
    public float intensidadDia = 1.2f;
    public float intensidadNoche = 0f;

    [Header("ILUMINACION AMBIENTAL")]
    public float ambienteDia = 1f;
    public float ambienteNoche = 0.2f;
    public float ambienteNublado = 0.55f;

    [Header("LLUVIA")]
    [Range(0f, 1f)]
    public float factorSolConLluvia = 0.3f;

    [Range(0f, 1f)]
    public float factorAmbienteConLluvia = 0.7f;

    [Header("TRANSICIONES")]
    public float velocidadTransicion = 2f;

    private float tiempoTranscurrido;
    private float duracionTotal;
    private float horaActual;
    private float alturaSolar;

    public bool EsNoche { get; private set; }

    public float HoraActual => horaActual;

    public float AlturaSolar => alturaSolar;

    void Start()
    {
        duracionDia = Mathf.Max(0.1f, duracionDia);
        duracionNoche = Mathf.Max(0.1f, duracionNoche);

        duracionTotal = duracionDia + duracionNoche;

        float hora = Mathf.Repeat(horaInicial, 24f);

        if (hora >= 6f && hora < 18f)
        {
            float progreso = (hora - 6f) / 12f;
            tiempoTranscurrido = progreso * duracionDia;
        }
        else
        {
            float progreso = hora >= 18f
                ? (hora - 18f) / 12f
                : (hora + 6f) / 12f;

            tiempoTranscurrido =
                duracionDia + progreso * duracionNoche;
        }

        ActualizarCiclo();
        ActualizarIluminacion(true);
    }

    void Update()
    {
        duracionDia = Mathf.Max(0.1f, duracionDia);
        duracionNoche = Mathf.Max(0.1f, duracionNoche);

        duracionTotal = duracionDia + duracionNoche;

        tiempoTranscurrido += Time.deltaTime / 60f;

        if (tiempoTranscurrido >= duracionTotal)
            tiempoTranscurrido %= duracionTotal;

        ActualizarCiclo();
        ActualizarIluminacion(false);
    }

    void ActualizarCiclo()
    {
        float progreso;
        float angulo;

        if (tiempoTranscurrido < duracionDia)
        {
            progreso = tiempoTranscurrido / duracionDia;

            horaActual = 6f + progreso * 12f;
            EsNoche = false;

            angulo = progreso * 180f;
        }
        else
        {
            progreso =
                (tiempoTranscurrido - duracionDia) / duracionNoche;

            horaActual = 18f + progreso * 12f;

            if (horaActual >= 24f)
                horaActual -= 24f;

            EsNoche = true;

            angulo = 180f + progreso * 180f;
        }

        float radianes = angulo * Mathf.Deg2Rad;

        Vector3 direccionSolar = new Vector3(
            Mathf.Cos(radianes),
            Mathf.Sin(radianes),
            0f
        ).normalized;

        alturaSolar = Mathf.Max(0f, direccionSolar.y);

        Vector3 centro = centroTrayectoria != null
            ? centroTrayectoria.position
            : Vector3.zero;

        // La esfera atraviesa el horizonte y baja por debajo del mapa.
        if (solVisual != null)
        {
            solVisual.position =
                centro + direccionSolar * radioTrayectoria;
        }

        // La luz direccional apunta desde el sol hacia el escenario.
        if (luzSolar != null)
        {
            luzSolar.transform.rotation =
                Quaternion.LookRotation(
                    -direccionSolar,
                    Vector3.forward
                );
        }
    }

    void ActualizarIluminacion(bool inmediata)
    {
        if (luzSolar == null)
            return;

        float alturaSuavizada = Mathf.SmoothStep(
            0f,
            1f,
            alturaSolar
        );

        float intensidadObjetivo = Mathf.Lerp(
            intensidadNoche,
            intensidadDia,
            alturaSuavizada
        );

        bool llueve =
            climaLluviaActivo();

        float ambienteObjetivo = Mathf.Lerp(
            ambienteNoche,
            ambienteDia,
            alturaSuavizada
        );

        if (llueve)
        {
            intensidadObjetivo *= factorSolConLluvia;

            ambienteObjetivo = Mathf.Lerp(
                ambienteObjetivo,
                ambienteNublado,
                factorAmbienteConLluvia
            );
        }

        if (inmediata)
        {
            luzSolar.intensity = intensidadObjetivo;
            RenderSettings.ambientIntensity = ambienteObjetivo;
        }
        else
        {
            luzSolar.intensity = Mathf.Lerp(
                luzSolar.intensity,
                intensidadObjetivo,
                Time.deltaTime * velocidadTransicion
            );

            RenderSettings.ambientIntensity = Mathf.Lerp(
                RenderSettings.ambientIntensity,
                ambienteObjetivo,
                Time.deltaTime * velocidadTransicion
            );
        }
    }

    bool climaLluviaActivo()
    {
        return climaLluvia != null && climaLluvia.LluviaActiva;
    }

    [Header("REFERENCIA CLIMATICA")]
    public ClimaLluvia climaLluvia;
}
