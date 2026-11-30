
using System;
using UnityEngine;

public class GestorMisiones : MonoBehaviour
{
    [Header("PREFAB DEL PAQUETE")]
    [SerializeField] private GameObject prefabPaquete;
    [SerializeField] private Vector3 desplazamientoPaquete = Vector3.zero;

    [Header("PUNTOS DE RECOGIDA")]
    [SerializeField] private PuntoEntrega puntoPolicia;
    [SerializeField] private PuntoEntrega puntoCasa;
    [SerializeField] private PuntoEntrega puntoConstruccion;

    [Header("PUNTO DE DEVOLUCION")]
    [SerializeField] private PuntoEntrega puntoShellExpress;

    [Header("CONFIGURACION")]
    [Range(0, 100)]
    [SerializeField] private int porcentajeDevolucion = 30;

    [SerializeField] private float esperaEntreMisiones = 2f;

    [Header("PROGRESO DEL JUEGO")]
    [Min(1)]
    [SerializeField] private int maximoEntregas = 6;

    [Header("SISTEMA DE GUARDADO")]
    [SerializeField] private SistemaGuardado sistemaGuardado;

    private PuntoEntrega[] puntosRecogida;

    private GameObject instanciaPaqueteActual;
    private Paquete paqueteActual;

    private PuntoEntrega recogidaActual;
    private PuntoEntrega destinoActual;

    private bool misionActiva;
    private bool paqueteRecogido;
    private bool juegoFinalizado;

    private int entregasCompletadas;

    public event Action<string> NuevaMision;
    public event Action<string> MisionCompletada;
    public event Action<string> PaqueteRecogido;

    public PuntoEntrega DestinoActual => destinoActual;
    public PuntoEntrega RecogidaActual => recogidaActual;
    public Paquete PaqueteActual => paqueteActual;

    public bool MisionActiva => misionActiva;
    public bool PedidoRecogido => paqueteRecogido;

    public int EntregasCompletadas => entregasCompletadas;
    public int MaximoEntregas => maximoEntregas;
    public bool JuegoFinalizado => juegoFinalizado;

    private void Start()
    {
        puntosRecogida = new PuntoEntrega[]
        {
            puntoPolicia,
            puntoCasa,
            puntoConstruccion
        };

        if (sistemaGuardado == null)
            sistemaGuardado = FindAnyObjectByType<SistemaGuardado>();

        if (!ReferenciasValidas())
            return;

        DatosPartida datos = SistemaGuardado.CargarPartida();

        if (datos != null && datos.existePartida)
        {
            RestaurarPartida(datos);
            return;
        }

        GenerarMision();
    }

    private bool ReferenciasValidas()
    {
        if (prefabPaquete == null || puntoShellExpress == null)
        {
            Debug.LogError(
                "GestorMisiones: falta asignar el Prefab o ShellExpress."
            );

            return false;
        }

        foreach (PuntoEntrega punto in puntosRecogida)
        {
            if (punto == null)
            {
                Debug.LogError(
                    "GestorMisiones: falta asignar un punto de recogida."
                );

                return false;
            }
        }

        if (prefabPaquete.GetComponentInChildren<Paquete>(true) == null)
        {
            Debug.LogError(
                "GestorMisiones: el Prefab no contiene Paquete.cs."
            );

            return false;
        }

        return true;
    }

    private void RestaurarPartida(DatosPartida datos)
    {
        entregasCompletadas = datos.entregasCompletadas;
        maximoEntregas = datos.maximoEntregas;
        juegoFinalizado = datos.juegoFinalizado;

        if (juegoFinalizado)
        {
            Debug.Log("Partida cargada: jornada completada.");
            return;
        }

        if (!datos.misionActiva)
        {
            Debug.Log(
                "Partida cargada. Generando la siguiente misión."
            );

            GenerarMision();
            return;
        }

        recogidaActual = BuscarPunto(datos.nombreRecogida);
        destinoActual = BuscarPunto(datos.nombreDestino);

        if (recogidaActual == null || destinoActual == null)
        {
            Debug.LogWarning(
                "No se pudieron recuperar los puntos de la misión. " +
                "Se generará una misión nueva."
            );

            GenerarMision();
            return;
        }

        recogidaActual.Restablecer();
        destinoActual.Restablecer();

        instanciaPaqueteActual = Instantiate(
            prefabPaquete,
            recogidaActual.transform.position + desplazamientoPaquete,
            recogidaActual.transform.rotation
        );

        paqueteActual =
            instanciaPaqueteActual.GetComponentInChildren<Paquete>(true);

        if (paqueteActual == null)
        {
            Debug.LogError(
                "No se encontró Paquete.cs al restaurar la misión."
            );

            Destroy(instanciaPaqueteActual);
            instanciaPaqueteActual = null;
            return;
        }

        misionActiva = true;
        paqueteRecogido = datos.paqueteRecogido;

        if (paqueteRecogido)
            paqueteActual.Recoger();

        string tipo = destinoActual == puntoShellExpress
            ? "DEVOLUCION"
            : "ENTREGA";

        string descripcion =
            tipo + ": recoge el paquete en " +
            recogidaActual.nombreDestino +
            " y llévalo a " +
            destinoActual.nombreDestino + ".";

        Debug.Log("Misión restaurada: " + descripcion);

        NuevaMision?.Invoke(descripcion);

        if (paqueteRecogido)
            PaqueteRecogido?.Invoke(destinoActual.nombreDestino);
    }

    private PuntoEntrega BuscarPunto(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
            return null;

        foreach (PuntoEntrega punto in puntosRecogida)
        {
            if (punto != null && punto.nombreDestino == nombre)
                return punto;
        }

        if (puntoShellExpress != null &&
            puntoShellExpress.nombreDestino == nombre)
        {
            return puntoShellExpress;
        }

        return null;
    }

    public void GenerarMision()
    {
        if (misionActiva || juegoFinalizado)
            return;

        int indice = UnityEngine.Random.Range(
            0,
            puntosRecogida.Length
        );

        recogidaActual = puntosRecogida[indice];

        bool esDevolucion = UnityEngine.Random.Range(0, 100)
                            < porcentajeDevolucion;

        if (esDevolucion)
        {
            destinoActual = puntoShellExpress;
        }
        else
        {
            PuntoEntrega[] destinosDisponibles = new PuntoEntrega[2];
            int posicion = 0;

            foreach (PuntoEntrega punto in puntosRecogida)
            {
                if (punto != recogidaActual)
                {
                    destinosDisponibles[posicion] = punto;
                    posicion++;
                }
            }

            destinoActual = destinosDisponibles[
                UnityEngine.Random.Range(
                    0,
                    destinosDisponibles.Length
                )
            ];
        }

        recogidaActual.Restablecer();
        destinoActual.Restablecer();

        instanciaPaqueteActual = Instantiate(
            prefabPaquete,
            recogidaActual.transform.position + desplazamientoPaquete,
            recogidaActual.transform.rotation
        );

        paqueteActual =
            instanciaPaqueteActual.GetComponentInChildren<Paquete>(true);

        if (paqueteActual == null)
        {
            Debug.LogError(
                "No se encontró Paquete.cs en el paquete generado."
            );

            Destroy(instanciaPaqueteActual);
            instanciaPaqueteActual = null;
            return;
        }

        paqueteRecogido = false;
        misionActiva = true;

        string tipo = esDevolucion ? "DEVOLUCION" : "ENTREGA";

        string descripcion =
            tipo + ": recoge el paquete en " +
            recogidaActual.nombreDestino +
            " y llévalo a " +
            destinoActual.nombreDestino + ".";

        Debug.Log("Nueva misión: " + descripcion);

        NuevaMision?.Invoke(descripcion);
    }

    public bool EsPaqueteActual(Paquete paquete)
    {
        return misionActiva &&
               !paqueteRecogido &&
               paquete != null &&
               paquete == paqueteActual;
    }

    public bool RegistrarRecogida(Paquete paquete)
    {
        if (!EsPaqueteActual(paquete))
            return false;

        paqueteActual.Recoger();

        paqueteRecogido = true;

        PaqueteRecogido?.Invoke(destinoActual.nombreDestino);

        Debug.Log(
            "Paquete recogido. Destino: " +
            destinoActual.nombreDestino
        );

        if (sistemaGuardado != null)
            sistemaGuardado.GuardarEstadoActual();

        return true;
    }

    public bool CompletarEntrega()
    {
        if (!misionActiva || !paqueteRecogido || juegoFinalizado)
            return false;

        string nombreDestino = destinoActual.nombreDestino;

        destinoActual.CompletarEntrega();

        if (instanciaPaqueteActual != null)
            Destroy(instanciaPaqueteActual);

        instanciaPaqueteActual = null;
        paqueteActual = null;

        recogidaActual = null;
        destinoActual = null;

        paqueteRecogido = false;
        misionActiva = false;

        entregasCompletadas++;

        Debug.Log(
            "Misión completada: " + nombreDestino +
            ". Progreso: " + entregasCompletadas +
            "/" + maximoEntregas
        );

        if (entregasCompletadas >= maximoEntregas)
        {
            juegoFinalizado = true;

            Debug.Log(
                "¡JUEGO COMPLETADO! Se finalizaron todas las entregas."
            );
        }

        MisionCompletada?.Invoke(nombreDestino);

        if (sistemaGuardado != null)
            sistemaGuardado.GuardarEstadoActual();

        if (!juegoFinalizado)
        {
            Invoke(nameof(GenerarMision), esperaEntreMisiones);
        }

        return true;
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }
}
