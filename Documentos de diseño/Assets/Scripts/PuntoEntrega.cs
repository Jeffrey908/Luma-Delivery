
using UnityEngine;

public class PuntoEntrega : MonoBehaviour
{
    [Header("IDENTIFICACION")]
    public string nombreDestino = "Destino 01";

    private bool entregaCompletada;

    public bool EntregaCompletada => entregaCompletada;

    public void CompletarEntrega()
    {
        if (entregaCompletada)
            return;

        entregaCompletada = true;

        Debug.Log(
            "Entrega completada en: " + nombreDestino
        );
    }
}
