
using UnityEngine;

public class AyudaControles : MonoBehaviour
{
    [Header("Panel de ayuda")]
    [SerializeField] private GameObject panelAyuda;

    private const string CLAVE_AYUDA =
        "LumaDelivery_AyudaControlesVisto";

    private void Start()
    {
        // Mostrar la ayuda si se indicó que es una nueva partida
        bool mostrarAyuda =
            PlayerPrefs.GetInt("LumaDelivery_NuevaPartida", 0) == 1;

        panelAyuda.SetActive(mostrarAyuda);

        // Consumir la indicación para que no se repita
        PlayerPrefs.SetInt("LumaDelivery_NuevaPartida", 0);
        PlayerPrefs.Save();
    }

    public void AlternarAyuda()
    {
        panelAyuda.SetActive(!panelAyuda.activeSelf);
    }

    public void CerrarAyuda()
    {
        panelAyuda.SetActive(false);

        // Guardar que el jugador ya vio la ayuda
        PlayerPrefs.SetInt(CLAVE_AYUDA, 1);
        PlayerPrefs.Save();
    }
}
