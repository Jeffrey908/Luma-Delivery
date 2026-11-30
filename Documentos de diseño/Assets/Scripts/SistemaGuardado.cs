
using System;
using System.IO;
using UnityEngine;

public class SistemaGuardado : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [SerializeField] private GestorMisiones gestorMisiones;
    [SerializeField] private Transform jugador;

    [Header("GUARDADO AUTOMATICO")]
    [SerializeField] private float intervaloGuardado = 5f;

    private float temporizador;

    private static string RutaArchivo =>
        Path.Combine(
            Application.persistentDataPath,
            "partida.json"
        );

    public static DatosPartida DatosCargados { get; private set; }

    private void Start()
    {
        if (gestorMisiones == null)
            gestorMisiones = FindAnyObjectByType<GestorMisiones>();

        if (jugador == null)
        {
            Debug.LogError("SistemaGuardado: asigna el jugador.");
            return;
        }

        if (gestorMisiones == null)
        {
            Debug.LogError("SistemaGuardado: no se encontró GestorMisiones.");
            return;
        }

        DatosPartida datos = CargarPartida();

        if (datos != null && datos.existePartida)
        {
            CharacterController characterController =
                jugador.GetComponent<CharacterController>();

            if (characterController != null)
                characterController.enabled = false;

            jugador.SetPositionAndRotation(
                datos.posicionJugador,
                datos.rotacionJugador
            );

            if (characterController != null)
                characterController.enabled = true;

            Debug.Log("Posición del jugador restaurada.");
        }
    }

    private void Update()
    {
        if (gestorMisiones == null || jugador == null)
            return;

        temporizador += Time.deltaTime;

        if (temporizador >= intervaloGuardado)
        {
            temporizador = 0f;
            GuardarEstadoActual();
        }
    }

    public void GuardarEstadoActual()
    {
        if (gestorMisiones == null || jugador == null)
            return;

        DatosPartida datos = new DatosPartida();

        datos.entregasCompletadas =
            gestorMisiones.EntregasCompletadas;

        datos.maximoEntregas =
            gestorMisiones.MaximoEntregas;

        datos.juegoFinalizado =
            gestorMisiones.JuegoFinalizado;

        datos.misionActiva =
            gestorMisiones.MisionActiva;

        datos.paqueteRecogido =
            gestorMisiones.PedidoRecogido;

        if (gestorMisiones.RecogidaActual != null)
        {
            datos.nombreRecogida =
                gestorMisiones.RecogidaActual.nombreDestino;
        }

        if (gestorMisiones.DestinoActual != null)
        {
            datos.nombreDestino =
                gestorMisiones.DestinoActual.nombreDestino;
        }

        datos.posicionJugador = jugador.position;
        datos.rotacionJugador = jugador.rotation;
        datos.existePartida = true;

        GuardarPartida(datos);
    }

    public static bool ExistePartida()
    {
        return File.Exists(RutaArchivo);
    }

    public static DatosPartida CargarPartida()
    {
        if (!ExistePartida())
        {
            DatosCargados = null;
            return null;
        }

        try
        {
            string json = File.ReadAllText(RutaArchivo);

            DatosCargados =
                JsonUtility.FromJson<DatosPartida>(json);

            return DatosCargados;
        }
        catch (Exception excepcion)
        {
            Debug.LogError(
                "No se pudo cargar la partida: " +
                excepcion.Message
            );

            DatosCargados = null;
            return null;
        }
    }

    public static void GuardarPartida(DatosPartida datos)
    {
        if (datos == null)
            return;

        try
        {
            datos.existePartida = true;

            string json =
                JsonUtility.ToJson(datos, true);

            File.WriteAllText(RutaArchivo, json);

            DatosCargados = datos;

            Debug.Log("Partida guardada correctamente.");
        }
        catch (Exception excepcion)
        {
            Debug.LogError(
                "No se pudo guardar la partida: " +
                excepcion.Message
            );
        }
    }

    public static void EliminarPartida()
    {
        if (ExistePartida())
            File.Delete(RutaArchivo);

        DatosCargados = null;

        Debug.Log("Datos de partida eliminados.");
    }

    private void OnApplicationPause(bool pausado)
    {
        if (pausado)
            GuardarEstadoActual();
    }

    private void OnApplicationQuit()
    {
        GuardarEstadoActual();
    }
}
