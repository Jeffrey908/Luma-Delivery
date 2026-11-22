
using UnityEngine;

public class LucesNocturnas : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public CicloDiaNoche ciclo;
    public GameObject mapaBase;

    [Header("ILUMINACIÓN")]
    [Range(0f, 5f)]
    public float intensidadNocturna = 1f;

    private Light[] luces;
    private bool estadoAnterior;

    void Start()
    {
        if (ciclo == null || mapaBase == null)
        {
            Debug.LogError("LucesNocturnas: faltan referencias.");
            enabled = false;
            return;
        }

        luces = mapaBase.GetComponentsInChildren<Light>(true);

        Debug.Log("Luces encontradas: " + luces.Length);

        ActualizarLuces();
    }

    void Update()
    {
        if (ciclo.EsNoche != estadoAnterior)
        {
            ActualizarLuces();
        }
    }

    void ActualizarLuces()
    {
        estadoAnterior = ciclo.EsNoche;

        foreach (Light luz in luces)
        {
            if (luz != null)
            {
                luz.enabled = estadoAnterior;

                if (estadoAnterior)
                {
                    luz.intensity = intensidadNocturna;
                }
            }
        }
    }
}
