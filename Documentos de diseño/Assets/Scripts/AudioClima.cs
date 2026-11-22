
using UnityEngine;

public class AudioClima : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public CicloDiaNoche ciclo;
    public ClimaLluvia clima;

    [Header("AUDIO SOURCES")]
    public AudioSource musica;
    public AudioSource ambienteDia;
    public AudioSource ambienteNoche;
    public AudioSource sonidoLluvia;

    [Header("VOLUMENES")]
    [Range(0f, 1f)] public float volumenMusica = 0.2f;
    [Range(0f, 1f)] public float volumenDia = 0.35f;
    [Range(0f, 1f)] public float volumenNoche = 0.35f;
    [Range(0f, 1f)] public float volumenLluvia = 0.5f;

    [Header("TRANSICION")]
    public float velocidadTransicion = 1f;

    void Start()
    {
        IniciarAudio(musica);
        IniciarAudio(ambienteDia);
        IniciarAudio(ambienteNoche);
        IniciarAudio(sonidoLluvia);
    }

    void Update()
    {
        if (ciclo == null || clima == null)
            return;

        bool esNoche = ciclo.EsNoche;
        bool estaLloviendo = clima.LluviaActiva;

        AjustarVolumen(musica, volumenMusica);

        AjustarVolumen(
            ambienteDia,
            !esNoche && !estaLloviendo ? volumenDia : 0f
        );

        AjustarVolumen(
            ambienteNoche,
            esNoche && !estaLloviendo ? volumenNoche : 0f
        );

        AjustarVolumen(
            sonidoLluvia,
            estaLloviendo ? volumenLluvia : 0f
        );
    }

    void IniciarAudio(AudioSource fuente)
    {
        if (fuente == null || fuente.clip == null)
            return;

        fuente.volume = 0f;
        fuente.loop = true;

        if (!fuente.isPlaying)
            fuente.Play();
    }

    void AjustarVolumen(AudioSource fuente, float objetivo)
    {
        if (fuente == null || fuente.clip == null)
            return;

        fuente.volume = Mathf.MoveTowards(
            fuente.volume,
            objetivo,
            velocidadTransicion * Time.deltaTime
        );
    }
}
