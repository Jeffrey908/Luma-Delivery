
using UnityEngine;

public class Paquete : MonoBehaviour
{
    private Collider[] colisiones;
    private Renderer[] renderizadores;

    public bool EstaRecogido { get; private set; }

    private void Awake()
    {
        colisiones = GetComponentsInChildren<Collider>(true);
        renderizadores = GetComponentsInChildren<Renderer>(true);
    }

    public void Recoger()
    {
        if (EstaRecogido)
            return;

        EstaRecogido = true;

        foreach (Collider colision in colisiones)
        {
            if (colision != null)
                colision.enabled = false;
        }

        foreach (Renderer renderizador in renderizadores)
        {
            if (renderizador != null)
                renderizador.enabled = false;
        }

        Debug.Log("Paquete añadido al inventario de Luma.");
    }

    public void Restablecer()
    {
        EstaRecogido = false;

        foreach (Collider colision in colisiones)
        {
            if (colision != null)
                colision.enabled = true;
        }

        foreach (Renderer renderizador in renderizadores)
        {
            if (renderizador != null)
                renderizador.enabled = true;
        }
    }
}
