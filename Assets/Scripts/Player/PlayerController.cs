using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controla a Neko: movimiento, cuerdas, ataque, muerte y sus sonidos.
/// </summary>
public class PlayerController : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb;
    Vector2 moveInput;
    PlayerInput playerInput;

    [Header("Movimiento")]
    [Tooltip("Velocidad al andar y trepar.")]
    [SerializeField] float speed = 3f;
    [Tooltip("Longitud de los raycasts de suelo.")]
    [SerializeField] float groundCheckDistance = 0.03f;
    [Tooltip("Capas que cuentan como suelo.")]
    [SerializeField] LayerMask groundLayer;

    [Header("Combate")]
    [Tooltip("Tamaño de la zona que golpea.")]
    [SerializeField] Vector2 attackBoxSize = new Vector2(0.4f, 0.6f);
    [Tooltip("Capas de los pilares.")]
    [SerializeField] LayerMask pillarLayer;
    [Tooltip("Capas de los vasos.")]
    [SerializeField] LayerMask breakableLayer;

    [Header("Ajustes de Alineación")]
    [Tooltip("Distancia máxima al borde para corregir la altura.")]
    [SerializeField] private float maxHorizontalDistance = 0.5f;
    [Tooltip("Diferencia de altura máxima para subirse a una plataforma.")]
    [SerializeField] private float maxHeightDifference = 0.25f;
    [Tooltip("Ajuste vertical al colocarse sobre la plataforma.")]
    [SerializeField] private float alturaExtra = -0.05f;
    [Tooltip("Cuánto baja tras chocar por arriba.")]
    [SerializeField] private float ajusteHaciaAbajo = 0.1f;

    [Header("Audio")]
    [Tooltip("Fuente de los sonidos de movimiento.")]
    [SerializeField] AudioSource audioSource;
    [Tooltip("Bucle de pasos.")]
    [SerializeField] AudioClip footstepsSound;
    [Tooltip("Bucle de la cuerda.")]
    [SerializeField] AudioClip ropeSlideSound;
    [Tooltip("Sonido de caída.")]
    [SerializeField] AudioClip fallingSound;

    bool isAttacking = false;
    bool isClimbing = false;
    bool isDead = false;
    bool isTouchingRope = false;
    bool isGrounded = false;
    /// <summary>
    /// Indica si Neko ha muerto.
    /// </summary>
    public bool IsDead => isDead;

    private bool isPlayingFootsteps = false;
    private bool isPlayingRopeSlideSound = false;
    private bool isFalling = false;
    private float fallDuration = 0f;
    bool hasBeenHit = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
    }

    void Start()
    {
        playerInput.enabled = false; // Desactivar el PlayerInput al inicio
        StartCoroutine(WaitForIntro());
    }

    /// <summary>
    /// Mantiene el juego detenido tres segundos antes de dar el control.
    /// </summary>
    private IEnumerator WaitForIntro()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;
        playerInput.enabled = true; // Activar el PlayerInput después de la intro
    }

    void OnEnable()
    {
        playerInput.actions["Move"].performed += OnMove;
        playerInput.actions["Move"].canceled += OnMove;
        playerInput.actions["Attack"].performed += OnAttack;
        playerInput.actions["Pause"].performed += OnPause;
    }

    void OnDisable()
    {
        playerInput.actions["Move"].performed -= OnMove;
        playerInput.actions["Move"].canceled -= OnMove;
        playerInput.actions["Attack"].performed -= OnAttack;
        playerInput.actions["Pause"].performed -= OnPause;
    }

    /// <summary>
    /// Actualiza el estado de suelo y cuerda y mueve al jugador.
    /// </summary>
    void FixedUpdate()
    {
        if (isDead || isAttacking) return;
        
        isGrounded = IsGrounded();

        // Revisar constantemente si está tocando la cuerda
        isTouchingRope = Physics2D.OverlapCircle(transform.position, 0.2f, LayerMask.GetMask("Rope"));

        if (isTouchingRope && !isGrounded && !isClimbing)
        {
            StartClimbing();
        }

        Move();

        if (!isGrounded && !isClimbing)
        {
            ApplyGridSnap();
        }
    }

    /// <summary>
    /// Se agarra a la cuerda y anula la gravedad.
    /// </summary>
    void StartClimbing()
    {
        isClimbing = true;
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
        AlignToNearestRope();
        animator.SetBool("isClimbing", true);
    }

    /// <summary>
    /// Aplica el movimiento según esté en la cuerda, en el suelo o en el aire.
    /// </summary>
    void Move()
    {
        // Movimiento en la cuerda
        if (isClimbing)
        {
            gameObject.layer = LayerMask.NameToLayer("PlayerClimbing");
            rb.gravityScale = 0; // Desactivar gravedad

            if (moveInput.y != 0)
            {
                if (moveInput.y < 0)
                {
                    Vector2 abajo = new Vector2(transform.position.x, transform.position.y - 0.7f);
                    Collider2D cuerdaDebajo = Physics2D.OverlapCircle(abajo, 0.2f, LayerMask.GetMask("Rope"));

                    if (cuerdaDebajo == null)
                    {
                        // No hay cuerda debajo, no permitimos bajar más
                        rb.linearVelocity = Vector2.zero;
                        animator.SetBool("isClimbingIdle", true);
                        animator.SetBool("isClimbing", false);
                        animator.SetBool("isRunning", false);
                        return;
                    }
                }

                // Reproducir sonido de deslizamiento por la cuerda si no está ya reproduciéndose
                StartRopeSlideSound();
                
                gameObject.layer = LayerMask.NameToLayer("PlayerClimbing");
                rb.linearVelocity = new Vector2(0, moveInput.y * speed);
                animator.SetBool("isClimbing", true);
                animator.SetBool("isRunning", false);
                animator.SetBool("isClimbingIdle", false);
                AlignToNearestRope();
            }
            else if (moveInput.x != 0)
            {
                // Reproducir sonido de deslizamiento por la cuerda si no está ya reproduciéndose
                StartRopeSlideSound();
                
                gameObject.layer = LayerMask.NameToLayer("Player");
                rb.linearVelocity = new Vector2(moveInput.x * speed, 0);
                animator.SetBool("isRunning", true);
                animator.SetBool("isClimbing", false);
                animator.SetBool("isClimbingIdle", false);
            }
            else
            {
                // Detener el sonido de deslizamiento por la cuerda si el jugador no se está moviendo
                StopRopeSlideSound();

                rb.linearVelocity = Vector2.zero;
                animator.SetBool("isClimbingIdle", true);
                animator.SetBool("isClimbing", false);
                animator.SetBool("isRunning", false);
            }

            // Si ya no está tocando la cuerda, salir de escalada
            if (!isTouchingRope)
            {
                isClimbing = false;
                gameObject.layer = LayerMask.NameToLayer("Player");

                // Detenemos completamente la velocidad vertical para evitar "saltitos"
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);

                rb.gravityScale = 1;
            }
            StopFootsteps(); // Detener el sonido de pasos si está escalando
            StopFallingSound(); // Detener el sonido de caída si está escalando
        }
        // Si está tocando la cuerda pero aún no está escalando, permitirlo
        else if (isTouchingRope && moveInput.y != 0)
        {
            isClimbing = true;
            gameObject.layer = LayerMask.NameToLayer("PlayerClimbing");
            animator.SetBool("isClimbing", true);
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(0, moveInput.y * speed);
            // Aplicar alineación a la cuerda más cercana
            AlignToNearestRope();
        }
        // Movimiento normal en el suelo
        else if (isGrounded)
        {
            // Si está en el suelo y pulsa abajo, y hay una cuerda justo debajo, atravesar la plataforma
            if (moveInput.y < 0)
            {
                Vector2 abajo = new Vector2(transform.position.x, transform.position.y - 0.7f);
                Collider2D cuerdaDebajo = Physics2D.OverlapCircle(abajo, 0.2f, LayerMask.GetMask("Rope"));
                if (cuerdaDebajo != null)
                {
                    // Bajamos al jugador para salir del suelo
                    transform.position = new Vector3(transform.position.x, transform.position.y - 0.4f, transform.position.z);
                    // Activamos el modo de escalada
                    isClimbing = true;
                    gameObject.layer = LayerMask.NameToLayer("PlayerClimbing");
                    rb.gravityScale = 0;
                    AlignToNearestRope();
                    return; // Salimos de este bloque para que no se procese el resto como si estuviera en el suelo
                }
            }

            rb.gravityScale = 1;
            animator.SetBool("isClimbing", false);
            animator.SetBool("isClimbingIdle", false);

            if (moveInput.x != 0)
            {
                rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
                animator.SetBool("isRunning", true);

                // Reproducir sonido de pasos si no está ya reproduciéndose
                StartFootsteps();
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                animator.SetBool("isRunning", false);

                // Detener el sonido de los pasos si el jugador no se está moviendo
                StopFootsteps();
            }
            StopRopeSlideSound(); // Detener el sonido de deslizamiento por la cuerda si el jugador está en el suelo
            StopFallingSound(); // Detener el sonido de caída si el jugador está en el suelo
        }
        // Movimiento en el aire
        else
        {
            rb.gravityScale = 1;

            // Prohibir movimiento horizontal en el aire
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            animator.SetBool("isRunning", false);

            if (rb.linearVelocity.y < 0)
            {
                StartFallingSound();
            }
            
            if (isFalling)
            {
                fallDuration += Time.deltaTime;
            }

            // Detener el sonido de los pasos si el jugador está en el aire
            StopFootsteps();
            StopRopeSlideSound();
        }

        // Girar sprite según dirección
        if (moveInput.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveInput.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    /// <summary>
    /// Centra al jugador en la cuerda más cercana.
    /// </summary>
    void AlignToNearestRope()
    {
        float gridSize = 1f; // Tamaño de la cuadrícula
        float searchRadius = 1f;
        float direction = Mathf.Sign(moveInput.x != 0 ? moveInput.x : transform.localScale.x);

        // Buscar todas las cuerdas cercanas
        Collider2D[] ropes = Physics2D.OverlapCircleAll(transform.position, searchRadius, LayerMask.GetMask("Rope"));

        if (ropes.Length > 0)
        {
            Collider2D bestRope = null;
            float closestDistance = float.MaxValue;

            foreach (var rope in ropes)
            {
                float deltaX = rope.transform.position.x - transform.position.x;

                // Si estamos moviéndonos horizontalmente, solo considerar cuerdas en esa dirección
                if (moveInput.x != 0 && Mathf.Sign(deltaX) != direction)
                    continue;

                float distance = Mathf.Abs(deltaX);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    bestRope = rope;
                }
            }

            // Si encontramos una cuerda válida, alinearse a ella
            if (bestRope != null)
            {
                transform.position = new Vector3(
                    Mathf.Round(bestRope.transform.position.x / gridSize) * gridSize,
                    transform.position.y,
                    transform.position.z
                );
            }
        }
    }

    /// <summary>
    /// Inicia el sonido de pasos.
    /// </summary>
    private void StartFootsteps()
    {
        if (audioSource != null && footstepsSound != null && !audioSource.isPlaying && !isPlayingFootsteps)
        {
            audioSource.clip = footstepsSound;
            audioSource.loop = true;
            audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
            audioSource.Play();
            isPlayingFootsteps = true;
        }
    }

    /// <summary>
    /// Detiene el sonido de pasos.
    /// </summary>
    private void StopFootsteps()
    {
        if (audioSource != null && audioSource.isPlaying && isPlayingFootsteps)
        {
            audioSource.Stop();
            isPlayingFootsteps = false;
        }
    }

    /// <summary>
    /// Inicia el sonido de la cuerda.
    /// </summary>
    private void StartRopeSlideSound()
    {
        if (audioSource != null && footstepsSound != null && !audioSource.isPlaying && !isPlayingRopeSlideSound)
        {
            audioSource.clip = ropeSlideSound;
            audioSource.loop = true;
            audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
            audioSource.Play();
            isPlayingRopeSlideSound = true;
        }
    }

    /// <summary>
    /// Detiene el sonido de la cuerda.
    /// </summary>
    private void StopRopeSlideSound()
    {
        if (audioSource != null && audioSource.isPlaying && isPlayingRopeSlideSound)
        {
            audioSource.Stop();
            isPlayingRopeSlideSound = false;
        }
    }

    /// <summary>
    /// Inicia el sonido de caída.
    /// </summary>
    private void StartFallingSound()
    {
        if (audioSource != null && fallingSound != null && !audioSource.isPlaying && !isFalling)
        {
            audioSource.clip = fallingSound;
            audioSource.loop = false;
            audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
            audioSource.Play();
            isFalling = true;
            fallDuration = 0f;  // Reiniciar el contador de la duración de la caída
        }
    }

    /// <summary>
    /// Detiene el sonido de caída.
    /// </summary>
    private void StopFallingSound()
    {
        if (audioSource != null && audioSource.isPlaying && isFalling)
        {
            audioSource.Stop();
            isFalling = false;
        }
    }

    /// <summary>
    /// Ajusta la posición horizontal a la cuadrícula.
    /// </summary>
    void ApplyGridSnap()
    {
        float gridSize = 1f; // Tamaño de la cuadrícula

        // Redondea la posición X a los valores de la cuadrícula
        transform.position = new Vector3(
            Mathf.Round(transform.position.x / gridSize) * gridSize,
            transform.position.y,
            transform.position.z
        );
    }

    /// <summary>
    /// Indica si hay suelo bajo alguno de los dos bordes del collider.
    /// </summary>
    bool IsGrounded()
    {
        Collider2D col = GetComponent<Collider2D>(); // Obtener el Collider del jugador
        Bounds bounds = col.bounds; // Obtener los límites del collider

        // Posiciones de los raycasts en los bordes inferiores del collider
        Vector2 leftOrigin = new Vector2(bounds.min.x, bounds.min.y);
        Vector2 rightOrigin = new Vector2(bounds.max.x, bounds.min.y);

        RaycastHit2D leftHit = Physics2D.Raycast(leftOrigin, Vector2.down, groundCheckDistance, groundLayer);
        RaycastHit2D rightHit = Physics2D.Raycast(rightOrigin, Vector2.down, groundCheckDistance, groundLayer);

        Debug.DrawRay(leftOrigin, Vector2.down * groundCheckDistance, leftHit.collider ? Color.red : Color.green); // Visualizar Raycast izquierdo
        Debug.DrawRay(rightOrigin, Vector2.down * groundCheckDistance, rightHit.collider ? Color.red : Color.blue); // Visualizar Raycast derecho

        return leftHit.collider != null || rightHit.collider != null; // Es true si al menos uno detecta suelo
    }

    /// <summary>
    /// Lee la dirección y la limita a un solo eje.
    /// </summary>
    /// <param name="context">Datos de la acción Move.</param>
    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        Vector2 lockedDirection = Vector2.zero;

        if (context.performed)
        {
            if (lockedDirection == Vector2.zero && moveInput != Vector2.zero)
            {
                // Bloqueamos solo una dirección, vertical o horizontal
                if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
                    lockedDirection = new Vector2(Mathf.Sign(moveInput.x), 0); // Solo izquierda/derecha
                else
                    lockedDirection = new Vector2(0, Mathf.Sign(moveInput.y)); // Solo arriba/abajo
            }
        }
        else if (context.canceled)
        {
            lockedDirection = Vector2.zero; // Se libera el control
        }

        moveInput = lockedDirection;
    }

    /// <summary>
    /// Inicia un ataque si está vivo, en el suelo y libre.
    /// </summary>
    /// <param name="context">Datos de la acción Attack.</param>
    void OnAttack(InputAction.CallbackContext context)
    {
        if (!isDead && !isAttacking && !isClimbing && isGrounded)
        {
            StopFootsteps(); // Detener el sonido de los pasos al atacar
            
            isAttacking = true;
            rb.linearVelocity = Vector2.zero;
            animator.SetTrigger("isAttacking");
        }
    }

    /// <summary>
    /// Evento de animación: golpea el pilar o vaso más cercano.
    /// </summary>
    public void PerformAttack()
    {
        // Golpea los pilares
        Collider2D[] hitPilares = Physics2D.OverlapBoxAll(transform.position, attackBoxSize, 0f, pillarLayer);
        // Golpea los vasos
        Collider2D[] hitVasos = Physics2D.OverlapBoxAll(transform.position, attackBoxSize, 0f, breakableLayer);

        if (hitPilares.Length > 0 || hitVasos.Length > 0)
        {
            // Combina los dos arrays de objetos detectados (vasos y pilares)
            var allHits = hitPilares.Cast<Collider2D>().Concat(hitVasos).ToArray();

            // Ordenar todos los objetos detectados por la distancia al jugador
            Collider2D closestObject = allHits.OrderBy(o => Vector2.Distance(transform.position, o.transform.position)).First();

            // Verificar si es un pilar o un vaso y ejecutar la acción correspondiente
            PilarController pilar = closestObject.GetComponent<PilarController>();
            if (pilar != null)
            {
                pilar.Romper();
                return; // Si se golpeó un pilar, ya no buscamos más.
            }

            VasoController vaso = closestObject.GetComponent<VasoController>();
            if (vaso != null)
            {
                vaso.Golpear();
            }
        }
    }

    /// <summary>
    /// Evento de animación: termina el ataque.
    /// </summary>
    public void EndAttack()
    {
        isAttacking = false;
    }

    /// <summary>
    /// Desactiva el control, resta una vida e inicia la secuencia de muerte.
    /// </summary>
    public void OnDeath()
    {
        StopFootsteps(); // Detener el sonido de los pasos al morir
        StopRopeSlideSound(); // Detener el sonido de deslizamiento por la cuerda al morir
        StopFallingSound(); // Detener el sonido de caída al morir
        
        isDead = true;
        gameObject.layer = LayerMask.NameToLayer("Dead");
        // Desactivar colisiones
        foreach (var col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }
        playerInput.enabled = false; // Desactivar el PlayerInput
        animator.SetBool("isDead", true);
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 1; // Activar gravedad al morir

        // Restar vida en el GameManager
        GameManager.Instance.PerderVida();
        
        StartCoroutine(DeathSequence());
    }

    /// <summary>
    /// Pausa la partida.
    /// </summary>
    /// <param name="context">Datos de la acción Pause.</param>
    void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed && !isDead)
        {
            StopFootsteps(); // Detener el sonido de los pasos al pausar
            StopRopeSlideSound(); // Detener el sonido de deslizamiento por la cuerda al pausar
            
            GameManager.Instance.TogglePause();
        }
    }

    /// <summary>
    /// Anima la muerte y después reinicia el nivel o muestra Game Over.
    /// </summary>
    private IEnumerator DeathSequence()
    {
        // Hacer que el jugador salte un poco hacia arriba
        rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
        
        // Deshabilitar las colisiones con otros objetos
        Collider2D col = GetComponent<Collider2D>();
        col.enabled = false;

        // Esperar 4 segundos
        yield return new WaitForSeconds(4f);

        if (GameManager.Instance.Vidas <= 0)
        {
            // Si el jugador no tiene vidas, mostrar Game Over
            GameManager.Instance.GameOver();
        }
        else
        {
            // Si el jugador tiene vidas, reiniciar el juego
            GameManager.Instance.ReiniciarJuego();
        }
    }

    /// <summary>
    /// Corrige la altura al chocar de lado con una plataforma.
    /// </summary>
    /// <param name="collision">Colisión.</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plataforma"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (EsContactoLateral(contact.normal))
                {
                    float horizontalDistance = Mathf.Abs(contact.point.x - transform.position.x);
                    if (horizontalDistance < maxHorizontalDistance)
                    {
                        AjustarHaciaArribaSiCorresponde(collision);
                        AjustarHaciaAbajoSiCorresponde(contact);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Sube al jugador encima de la plataforma si casi llega.
    /// </summary>
    /// <param name="collision">Colisión con la plataforma.</param>
    private void AjustarHaciaArribaSiCorresponde(Collision2D collision)
    {
        float heightDifference = Mathf.Abs(transform.position.y - collision.transform.position.y);
        if (heightDifference < maxHeightDifference && rb.linearVelocity.y <= 0f)
        {
            float platformTopY = collision.transform.position.y + collision.collider.bounds.extents.y + alturaExtra;

            transform.position = new Vector2(transform.position.x, platformTopY);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        }
    }

    /// <summary>
    /// Baja al jugador si ha chocado por encima de la cabeza.
    /// </summary>
    /// <param name="contact">Punto de contacto.</param>
    private void AjustarHaciaAbajoSiCorresponde(ContactPoint2D contact)
    {
        float contactoY = contact.point.y;
        float jugadorTopY = transform.position.y + GetComponent<Collider2D>().bounds.extents.y;

        if (contactoY > jugadorTopY - 0.01f)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y - ajusteHaciaAbajo);
        }
    }

    /// <summary>
    /// Indica si el contacto es más horizontal que vertical.
    /// </summary>
    /// <param name="normal">Normal del contacto.</param>
    private bool EsContactoLateral(Vector2 normal)
    {
        return Mathf.Abs(normal.x) > Mathf.Abs(normal.y);
    }

    /// <summary>
    /// Detecta enemigos y cuerdas.
    /// </summary>
    /// <param name="collision">Collider tocado.</param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasBeenHit && collision.CompareTag("Enemy"))
        {
            hasBeenHit = true;
            // Llamamos a OnDeath solo si el jugador no está muerto
            if (!isDead)
            {
                OnDeath();
            }
        }

        if (collision.CompareTag("Rope"))
        {
            isTouchingRope = true;
        }
    }

    /// <summary>
    /// Anota que ha dejado de tocar la cuerda.
    /// </summary>
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Rope"))
        {
            isTouchingRope = false;
        }
    }
}
