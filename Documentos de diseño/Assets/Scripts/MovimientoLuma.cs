using UnityEngine;

public class MovimientoLuma : MonoBehaviour
{
    [Header("MOVIMIENTO")]
    public float velocidadCaminar = 5f;
    public float velocidadCorrer = 9f;
    public float velocidadRotacion = 8f;

    [Header("CAMARA")]
    public CamaraLuma camara;

    [Header("SALTO")]
    public float gravedad = -20f;
    public float alturaSalto = 0.1f;
    public KeyCode teclaSalto = KeyCode.Space;

    [Header("CORRER")]
    public KeyCode teclaCorrer = KeyCode.LeftShift;

    [Header("CLIMA")]
    public ClimaLluvia clima;

    [Header("PARTICULAS")]
    public ParticleSystem Dust;
    public ParticleSystem MudSplash;

    private CharacterController controller;
    private Vector3 velocidadY;
    private Animator animator;

    private bool estaCorriendo;
    private float orientacionControlesY;
    private bool controlesBloqueados;
    private Vector3 direccionMovimientoMundo;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (camara == null)
            Debug.LogError("MovimientoLuma: Asigna la CamaraLuma.");

        if (clima == null)
            Debug.LogWarning("MovimientoLuma: No se ha asignado ClimaLluvia.");

        DetenerParticula(Dust);
        DetenerParticula(MudSplash);
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(x, 0f, z);

        if (input.sqrMagnitude > 1f)
            input.Normalize();

        bool hayMovimiento = input.sqrMagnitude > 0.0001f;

        if (hayMovimiento && !controlesBloqueados)
        {
            orientacionControlesY = camara != null
                ? camara.ObtenerAnguloYActual()
                : transform.eulerAngles.y;

            controlesBloqueados = true;
        }

        if (hayMovimiento)
        {
            Quaternion rotacionControles =
                Quaternion.Euler(0f, orientacionControlesY, 0f);

            direccionMovimientoMundo = rotacionControles * input;
        }
        else
        {
            direccionMovimientoMundo = Vector3.zero;
            controlesBloqueados = false;
        }

        estaCorriendo =
            Input.GetKey(teclaCorrer) &&
            hayMovimiento &&
            controller.isGrounded;

        float velocidadActual = estaCorriendo
            ? velocidadCorrer
            : velocidadCaminar;

        // ROTACION
        if (direccionMovimientoMundo.sqrMagnitude > 0.0001f)
        {
            Quaternion objetivo =
                Quaternion.LookRotation(direccionMovimientoMundo);

            objetivo *= Quaternion.Euler(0f, 90f, 0f);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                objetivo,
                velocidadRotacion * 100f * Time.deltaTime
            );
        }

        // SUELO
        if (controller.isGrounded && velocidadY.y < 0)
        {
            velocidadY.y = -2f;

            if (animator != null)
                animator.SetBool("isJumping", false);
        }

        // SALTO
        if (controller.isGrounded && Input.GetKeyDown(teclaSalto))
        {
            velocidadY.y = Mathf.Sqrt(
                alturaSalto * -2f * gravedad
            ) * 0.6f;

            if (animator != null)
                animator.SetBool("isJumping", true);
        }

        // GRAVEDAD
        velocidadY.y += gravedad * Time.deltaTime;

        // MOVIMIENTO
        Vector3 move = direccionMovimientoMundo * velocidadActual;
        move.y = velocidadY.y;

        controller.Move(move * Time.deltaTime);

        // ANIMACIONES
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                direccionMovimientoMundo.magnitude
            );

            animator.SetBool("isRunning", estaCorriendo);
        }

        ControlarParticulas();
    }

    public Vector3 ObtenerDireccionMovimiento()
    {
        return direccionMovimientoMundo;
    }

    public bool EstaMoviendose()
    {
        return direccionMovimientoMundo.sqrMagnitude > 0.0001f;
    }

    void ControlarParticulas()
    {
        bool debeMostrarParticula =
            estaCorriendo &&
            controller.isGrounded &&
            direccionMovimientoMundo.sqrMagnitude > 0.01f;

        bool estaLloviendo =
            clima != null && clima.LluviaActiva;

        if (!debeMostrarParticula)
        {
            DetenerParticula(Dust);
            DetenerParticula(MudSplash);
            return;
        }

        if (estaLloviendo)
        {
            DetenerParticula(Dust);
            ActivarParticula(MudSplash);
        }
        else
        {
            DetenerParticula(MudSplash);
            ActivarParticula(Dust);
        }
    }

    void ActivarParticula(ParticleSystem particula)
    {
        if (particula != null && !particula.isPlaying)
            particula.Play();
    }

    void DetenerParticula(ParticleSystem particula)
    {
        if (particula != null && particula.isPlaying)
        {
            particula.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }
}