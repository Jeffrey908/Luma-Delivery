
using System;
using UnityEngine;

[Serializable]
public class DatosPartida
{
    [Header("PROGRESO")]
    public int entregasCompletadas;
    public int maximoEntregas = 6;
    public bool juegoFinalizado;

    [Header("MISION ACTUAL")]
    public bool misionActiva;
    public bool paqueteRecogido;

    public string nombreRecogida;
    public string nombreDestino;

    [Header("JUGADOR")]
    public Vector3 posicionJugador;
    public Quaternion rotacionJugador;

    [Header("ESTADO DEL GUARDADO")]
    public bool existePartida;
}
