
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TelefonoMensajes : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public GestorMisiones gestorMisiones;
    public GameObject panelMensajes;
    public TMP_Text textoMensajes;

    [Header("CONTADOR DE ENTREGAS")]
    public TMP_Text textoProgreso;

    [Header("CONFIGURACION")]
    public int maximoMensajes = 8;

    private readonly List<string> mensajes = new List<string>();

    private void OnEnable()
    {
        if (gestorMisiones == null)
            return;

        gestorMisiones.NuevaMision += RecibirNuevaMision;
        gestorMisiones.PaqueteRecogido += RecibirConfirmacionRecogida;
        gestorMisiones.MisionCompletada += RecibirConfirmacionEntrega;
    }

    private void OnDisable()
    {
        if (gestorMisiones == null)
            return;

        gestorMisiones.NuevaMision -= RecibirNuevaMision;
        gestorMisiones.PaqueteRecogido -= RecibirConfirmacionRecogida;
        gestorMisiones.MisionCompletada -= RecibirConfirmacionEntrega;
    }

    private void Start()
    {
        if (panelMensajes != null)
            panelMensajes.SetActive(true);

        ActualizarProgreso();

        if (mensajes.Count == 0)
        {
            AgregarMensaje(
                "SHELLEXPRESS: Sistema de mensajería iniciado."
            );
        }
    }

    private void RecibirNuevaMision(string destino)
    {
        ActualizarProgreso();

        AgregarMensaje(
            "NUEVO PEDIDO\nSe ha asignado una entrega. " +
            destino
        );
    }

    private void RecibirConfirmacionRecogida(string destino)
    {
        AgregarMensaje(
            "PAQUETE RECOGIDO\nPedido añadido al inventario. " +
            "Dirígete a: " + destino
        );
    }

    private void RecibirConfirmacionEntrega(string destino)
    {
        ActualizarProgreso();

        if (gestorMisiones.JuegoFinalizado)
        {
            AgregarMensaje(
                "¡FELICITACIONES!\n" +
                "Has completado las seis entregas de ShellExpress. " +
                "Tu jornada de reparto ha finalizado."
            );

            return;
        }

        AgregarMensaje(
            "ENTREGA COMPLETADA\n" +
            "El pedido ha sido entregado correctamente en: " +
            destino +
            "\nProgreso: " +
            gestorMisiones.EntregasCompletadas +
            "/" +
            gestorMisiones.MaximoEntregas
        );
    }

    private void ActualizarProgreso()
    {
        if (textoProgreso == null || gestorMisiones == null)
            return;

        textoProgreso.text =
            "ENTREGAS: " +
            gestorMisiones.EntregasCompletadas +
            "/" +
            gestorMisiones.MaximoEntregas;
    }

    public void AgregarMensaje(string mensaje)
    {
        mensajes.Clear();
        mensajes.Add(mensaje);

        ActualizarPanel();
    }

    private void ActualizarPanel()
    {
        if (textoMensajes == null)
            return;

        textoMensajes.text = string.Join("\n\n", mensajes);
    }
}
