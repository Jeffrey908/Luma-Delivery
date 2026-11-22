
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIInventario : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public Image iconoPedido;
    public TextMeshProUGUI textoInventario;
    public TextMeshProUGUI textoPedido;

    [Header("ESTADO")]
    public int cantidadPaquetes = 0;

    private void Start()
    {
        ActualizarInventario(0);
    }

    public void ActualizarInventario(int cantidad)
    {
        cantidadPaquetes = Mathf.Max(0, cantidad);

        // El título permanece visible.
        if (textoInventario != null)
        {
            textoInventario.text = "INVENTARIO";
            textoInventario.gameObject.SetActive(true);
        }

        // Mostrar u ocultar el icono y su contador.
        if (iconoPedido != null)
        {
            iconoPedido.gameObject.SetActive(cantidadPaquetes > 0);
        }

        // Actualizar la cantidad.
        if (textoPedido != null)
        {
            textoPedido.text = "x" + cantidadPaquetes;
        }
    }
}
