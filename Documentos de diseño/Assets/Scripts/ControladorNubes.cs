
using UnityEngine;
using System.Collections;
using System.Reflection;

public class ControladorNubes : MonoBehaviour
{
    public enum EstadoNubes
    {
        Dia,
        Atardecer,
        Lluvia,
        Tormenta
    }

    [Header("CLOUDSTOY")]
    public Component cloudsToy;

    [Header("TRANSICIONES")]
    public float duracionDesaparicion = 1.5f;
    public float duracionAparicion = 2f;

    private Renderer[] renderersNubes;
    private Coroutine transicionActual;

    private EstadoNubes estadoActual;
    private bool inicializado;

    void Start()
    {
        if (cloudsToy == null)
        {
            Debug.LogError(
                "ControladorNubes: Asigne el componente CloudsToy."
            );
            enabled = false;
            return;
        }

        renderersNubes =
            cloudsToy.GetComponentsInChildren<Renderer>(true);

        if (renderersNubes.Length == 0)
        {
            Debug.LogWarning(
                "CloudsToy no contiene Renderers en sus hijos."
            );
        }

        estadoActual = EstadoNubes.Dia;
        AplicarPreset(estadoActual);

        inicializado = true;
    }

    public void CambiarEstado(EstadoNubes nuevoEstado)
    {
        if (!inicializado || nuevoEstado == estadoActual)
            return;

        estadoActual = nuevoEstado;

        if (transicionActual != null)
            StopCoroutine(transicionActual);

        transicionActual = StartCoroutine(
            TransicionNubes(nuevoEstado)
        );
    }

    IEnumerator TransicionNubes(EstadoNubes nuevoEstado)
    {
        yield return StartCoroutine(
            ModificarOpacidad(1f, 0f, duracionDesaparicion)
        );

        AplicarPreset(nuevoEstado);

        yield return StartCoroutine(
            ModificarOpacidad(0f, 1f, duracionAparicion)
        );

        transicionActual = null;
    }

    void AplicarPreset(EstadoNubes estado)
    {
        string nombreMetodo = estado switch
        {
            EstadoNubes.Dia => "SetPresetFantasy",
            EstadoNubes.Atardecer => "SetPresetSunrise",
            EstadoNubes.Lluvia => "SetPresetStormy",
            EstadoNubes.Tormenta => "SetPresetStormy",
            _ => "SetPresetFantasy"
        };

        MethodInfo metodo = cloudsToy.GetType().GetMethod(
            nombreMetodo,
            BindingFlags.Instance | BindingFlags.Public
        );

        if (metodo == null)
        {
            Debug.LogError(
                "CloudsToy no contiene el método " + nombreMetodo
            );
            return;
        }

        metodo.Invoke(cloudsToy, null);
    }

    IEnumerator ModificarOpacidad(
        float desde,
        float hasta,
        float duracion
    )
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(tiempo / duracion);

            float opacidad = Mathf.Lerp(
                desde,
                hasta,
                progreso
            );

            AplicarOpacidad(opacidad);

            yield return null;
        }

        AplicarOpacidad(hasta);
    }

    void AplicarOpacidad(float opacidad)
    {
        if (renderersNubes == null)
            return;

        foreach (Renderer rendererNube in renderersNubes)
        {
            if (rendererNube == null)
                continue;

            MaterialPropertyBlock bloque =
                new MaterialPropertyBlock();

            rendererNube.GetPropertyBlock(bloque);

            foreach (Material material in rendererNube.sharedMaterials)
            {
                if (material == null)
                    continue;

                if (material.HasProperty("_BaseColor"))
                {
                    Color color = material.GetColor("_BaseColor");
                    color.a = opacidad;
                    bloque.SetColor("_BaseColor", color);
                }

                if (material.HasProperty("_Color"))
                {
                    Color color = material.GetColor("_Color");
                    color.a = opacidad;
                    bloque.SetColor("_Color", color);
                }
            }

            rendererNube.SetPropertyBlock(bloque);
        }
    }
}
