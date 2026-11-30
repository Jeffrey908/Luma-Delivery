
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorMenu : MonoBehaviour
{
    [Header("ESCENA DEL JUEGO")]
    [SerializeField] private string nombreEscenaJuego = "LumaDelivery";

    [Header("BOTON CONTINUAR")]
    [SerializeField] private Button botonContinuar;

    private void Start()
    {
        ActualizarBotonContinuar();
    }

    private void ActualizarBotonContinuar()
    {
        if (botonContinuar != null)
        {
            botonContinuar.interactable =
                SistemaGuardado.ExistePartida();
        }
    }

    public void NuevaPartida()
    {
        SistemaGuardado.EliminarPartida();

        // Indicar que se inicia una nueva partida
        PlayerPrefs.SetInt("LumaDelivery_NuevaPartida", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void ContinuarPartida()
    {
        if (!SistemaGuardado.ExistePartida())
        {
            Debug.LogWarning("No existe una partida guardada.");
            ActualizarBotonContinuar();
            return;
        }

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void SalirDelJuego()
    {
        Debug.Log("Cerrando Luma Delivery...");

        Application.Quit();
    }
}
