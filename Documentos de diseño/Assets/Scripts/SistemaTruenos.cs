
using UnityEngine;
using System.Collections;

public class ThunderSystem : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public ClimaLluvia clima;
    public Light lightningLight;
    public AudioSource thunderAudio;

    [Header("INTERVALOS")]
    public float minTime = 5f;
    public float maxTime = 15f;

    [Header("DESTELLOS")]
    public int minimoDestellos = 1;
    public int maximoDestellos = 3;
    public float duracionDestello = 0.1f;
    public float intensidadMinima = 2f;
    public float intensidadMaxima = 5f;

    [Header("SONIDO")]
    public float retrasoMinimoTrueno = 0.5f;
    public float retrasoMaximoTrueno = 2f;

    private Coroutine bucleTruenos;

    void Start()
    {
        if (clima == null)
        {
            Debug.LogError("ThunderSystem: Falta ClimaLluvia.");
            enabled = false;
            return;
        }

        if (lightningLight != null)
            lightningLight.enabled = false;

        bucleTruenos = StartCoroutine(ThunderLoop());
    }

    IEnumerator ThunderLoop()
    {
        while (true)
        {
            if (!clima.LluviaActiva || !clima.LluviaConTruenos)
            {
                ApagarRelampago();
                yield return null;
                continue;
            }

            yield return new WaitForSeconds(
                Random.Range(minTime, maxTime)
            );

            if (clima.LluviaActiva && clima.LluviaConTruenos)
                yield return StartCoroutine(DoThunder());
        }
    }

    IEnumerator DoThunder()
    {
        if (lightningLight == null)
            yield break;

        int cantidad = Random.Range(
            minimoDestellos,
            maximoDestellos + 1
        );

        for (int i = 0; i < cantidad; i++)
        {
            if (!clima.LluviaActiva || !clima.LluviaConTruenos)
                break;

            lightningLight.intensity = Random.Range(
                intensidadMinima,
                intensidadMaxima
            );

            lightningLight.enabled = true;

            yield return new WaitForSeconds(duracionDestello);

            ApagarRelampago();

            yield return new WaitForSeconds(
                Random.Range(0.08f, 0.2f)
            );
        }

        ApagarRelampago();

        if (clima.LluviaActiva &&
            clima.LluviaConTruenos &&
            thunderAudio != null)
        {
            yield return new WaitForSeconds(
                Random.Range(
                    retrasoMinimoTrueno,
                    retrasoMaximoTrueno
                )
            );

            if (clima.LluviaActiva && clima.LluviaConTruenos)
                thunderAudio.Play();
        }
    }

    void ApagarRelampago()
    {
        if (lightningLight != null)
            lightningLight.enabled = false;
    }

    void OnDisable()
    {
        if (bucleTruenos != null)
            StopCoroutine(bucleTruenos);

        ApagarRelampago();
    }
}
