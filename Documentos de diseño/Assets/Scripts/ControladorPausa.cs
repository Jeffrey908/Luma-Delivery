
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorPausa : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private SistemaGuardado sistemaGuardado;
    [SerializeField] private GestorMisiones gestorMisiones;

    [Header("BOTONES")]
    [SerializeField] private Button botonContinuar;
    [SerializeField] private Button botonVolverMenu;

    [Header("ESCENA")]
    [SerializeField] private string nombreEscenaMenu = "MenuPrincipal";

    private bool juegoPausado;
    private CursorLockMode bloqueoCursorAnterior;
    private bool cursorVisibleAnterior;

    private void Start()
    {
        if (sistemaGuardado == null)
            sistemaGuardado = FindAnyObjectByType<SistemaGuardado>();

        if (gestorMisiones == null)
            gestorMisiones = FindAnyObjectByType<GestorMisiones>();

        if (panelPausa == null)
        {
            Debug.LogError("ControladorPausa: falta asignar PanelPausa.");
            enabled = false;
            return;
        }

        panelPausa.SetActive(false);

        if (botonContinuar != null)
            botonContinuar.onClick.AddListener(ReanudarJuego);

        if (botonVolverMenu != null)
            botonVolverMenu.onClick.AddListener(VolverAlMenu);
    }

    private void Update()
    {
        if (gestorMisiones != null && gestorMisiones.JuegoFinalizado)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
                ReanudarJuego();
            else
                PausarJuego();
        }
    }

    public void PausarJuego()
    {
        if (juegoPausado)
            return;

        juegoPausado = true;

        bloqueoCursorAnterior = Cursor.lockState;
        cursorVisibleAnterior = Cursor.visible;

        panelPausa.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log("Juego pausado.");
    }

    public void ReanudarJuego()
    {
        if (!juegoPausado)
            return;

        juegoPausado = false;

        panelPausa.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = bloqueoCursorAnterior;
        Cursor.visible = cursorVisibleAnterior;

        Debug.Log("Juego reanudado.");
    }

    public void VolverAlMenu()
    {
        if (sistemaGuardado == null)
        {
            Debug.LogError(
                "ControladorPausa: no se encontró SistemaGuardado. " +
                "No se puede guardar la partida."
            );

            return;
        }

        // Guardar antes de cambiar de escena.
        sistemaGuardado.GuardarEstadoActual();

        Time.timeScale = 1f;

        SceneManager.LoadScene(nombreEscenaMenu);
    }

    private void OnDestroy()
    {
        if (botonContinuar != null)
            botonContinuar.onClick.RemoveListener(ReanudarJuego);

        if (botonVolverMenu != null)
            botonVolverMenu.onClick.RemoveListener(VolverAlMenu);

        Time.timeScale = 1f;
    }
}
