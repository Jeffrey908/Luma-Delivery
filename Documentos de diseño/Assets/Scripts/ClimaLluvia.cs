
using UnityEngine;
using System.Collections;

public class ClimaLluvia : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public CicloDiaNoche cicloDiaNoche;

    [Header("PARTICULAS")]
    public ParticleSystem lluvia;

    [Header("PROBABILIDAD DE LLUVIA")]
    [Range(0f, 100f)]
    public float probabilidadLluviaDia = 30f;

    [Range(0f, 100f)]
    public float probabilidadLluviaNoche = 60f;

    [Header("EVALUACION CLIMATICA")]
    [Min(1f)]
    public float tiempoEntreEvaluaciones = 60f;

    [Header("DURACION DE LLUVIA")]
    public float duracionMinimaLluvia = 20f;
    public float duracionMaximaLluvia = 60f;

    [Header("PROBABILIDAD DE TORMENTA")]
    [Range(0f, 100f)]
    public float probabilidadTruenosDia = 30f;

    [Range(0f, 100f)]
    public float probabilidadTruenosNoche = 55f;

    public bool LluviaActiva { get; private set; }
    public bool LluviaConTruenos { get; private set; }

    private Coroutine cicloClimatico;

    void Start()
    {
        DetenerLluvia();
        cicloClimatico = StartCoroutine(CicloClimatico());
    }

    IEnumerator CicloClimatico()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                tiempoEntreEvaluaciones
            );

            if (LluviaActiva)
                continue;

            bool esNoche =
                cicloDiaNoche != null &&
                cicloDiaNoche.EsNoche;

            float probabilidad = esNoche
                ? probabilidadLluviaNoche
                : probabilidadLluviaDia;

            float resultado = Random.Range(0f, 100f);

            if (resultado <= probabilidad)
            {
                IniciarLluvia();

                float duracion = Random.Range(
                    duracionMinimaLluvia,
                    duracionMaximaLluvia
                );

                yield return new WaitForSeconds(duracion);

                DetenerLluvia();
            }
        }
    }

    void IniciarLluvia()
    {
        if (LluviaActiva)
            return;

        LluviaActiva = true;

        bool esNoche =
            cicloDiaNoche != null &&
            cicloDiaNoche.EsNoche;

        float probabilidadTruenos = esNoche
            ? probabilidadTruenosNoche
            : probabilidadTruenosDia;

        LluviaConTruenos =
            Random.Range(0f, 100f) <= probabilidadTruenos;

        if (lluvia != null)
        {
            if (!lluvia.isPlaying)
                lluvia.Play();
        }

        Debug.Log(
            LluviaConTruenos
                ? "Comienza un episodio de lluvia con tormenta."
                : "Comienza un episodio de lluvia."
        );
    }

    public void DetenerLluvia()
    {
        LluviaActiva = false;
        LluviaConTruenos = false;

        if (lluvia != null)
        {
            lluvia.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }
    }

    void OnDisable()
    {
        if (cicloClimatico != null)
            StopCoroutine(cicloClimatico);

        DetenerLluvia();
    }
}
