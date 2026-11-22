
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

        // Desactivar las colisiones.
        foreach (Collider colision in colisiones)
        {
            if (colision != null)
                colision.enabled = false;
        }

        // Ocultar el modelo completo.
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
