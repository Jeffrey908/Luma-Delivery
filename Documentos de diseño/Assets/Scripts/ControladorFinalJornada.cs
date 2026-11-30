using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorFinalJornada : MonoBehaviour
{
    [Header("GESTION DE MISIONES")]
    [SerializeField] private GestorMisiones gestorMisiones;

    [Header("PANTALLA FINAL")]
    [SerializeField] private GameObject panelFinalJornada;
    [SerializeField] private TMP_Text textoEntregasFinal;
    [SerializeField] private Button botonVolverMenu;

    [Header("CONTROLES DEL JUGADOR")]
    [SerializeField] private MovimientoLuma movimientoLuma;
    [SerializeField] private InteraccionLuma interaccionLuma;
    [SerializeField] private CamaraLuma camaraLuma;

    [Header("CONFIGURACION")]
    [SerializeField] private string nombreEscenaMenu = "MenuPrincipal";

    private bool pantallaMostrada;

    private void Start()
    {
        Time.timeScale = 1f;

        if (gestorMisiones == null)
            gestorMisiones = FindAnyObjectByType<GestorMisiones>();

        if (panelFinalJornada != null)
            panelFinalJornada.SetActive(false);

        if (gestorMisiones == null)
        {
            Debug.LogError("ControladorFinalJornada: no se encontró GestorMisiones.");

            return;
        }

        if (panelFinalJornada == null)
        {
            Debug.LogError("ControladorFinalJornada: falta asignar PanelFinalJornada.");

            return;
        }

        if (botonVolverMenu != null)
        {
            botonVolverMenu.onClick.AddListener(VolverAlMenu);
        }
    }

    private void Update()
    {
        if (pantallaMostrada || gestorMisiones == null)
            return;

        if (gestorMisiones.JuegoFinalizado)
            MostrarPantallaFinal();
    }

    private void MostrarPantallaFinal()
    {
        pantallaMostrada = true;

        panelFinalJornada.SetActive(true);

        if (textoEntregasFinal != null)
        {
            textoEntregasFinal.text =
                gestorMisiones.EntregasCompletadas +
                " DE " +
                gestorMisiones.MaximoEntregas +
                " ENTREGAS COMPLETADAS";
        }

        if (movimientoLuma != null)
            movimientoLuma.enabled = false;

        if (interaccionLuma != null)
            interaccionLuma.enabled = false;

        if (camaraLuma != null)
            camaraLuma.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log("Pantalla de jornada completada mostrada.");
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;

        SistemaGuardado sistemaGuardado =
            FindAnyObjectByType<SistemaGuardado>();

        if (sistemaGuardado != null)
        {
            sistemaGuardado.GuardarEstadoActual();
        }

        SceneManager.LoadScene(nombreEscenaMenu);
    }

    private void OnDestroy()
    {
        if (botonVolverMenu != null)
            botonVolverMenu.onClick.RemoveListener(VolverAlMenu);

        Time.timeScale = 1f;
    }
}