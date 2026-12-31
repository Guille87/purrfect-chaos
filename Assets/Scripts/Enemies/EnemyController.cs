using UnityEngine;

/// <summary>
/// IA de los perros: patrulla, cambia de sentido al atascarse y trepa por cuerdas hacia el jugador.
/// </summary>
public class EnemyController : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Velocidad al patrullar y trepar, en unidades por segundo.")]
    public float speed = 2f;
    [Tooltip("Voltea el sprite según el sentido de la marcha.")]
    public bool flipSprite = true;

    private Rigidbody2D rb;
    private Transform player;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float moveDirection = 1f; // 1 para derecha, -1 para izquierda
    private bool isClimbing = false;
    private bool wasInAir = false;
    private int ropeTouchCount = 0;
    private string currentAnimation = "";
    
    private int defaultLayer;
    private int ignorePlatformLayer;

    private Vector2 lastPosition;
    private float stuckTime = 0f;
    private float stuckCheckInterval = 0.25f;
    private float stuckThreshold = 0.01f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO == null)
        {
            Debug.LogError("EnemyController no encontró ningún GameObject con tag 'Player' en la escena.");
        }
        else
        {
            player = playerGO.transform;
        }

        defaultLayer = gameObject.layer;
        ignorePlatformLayer = LayerMask.NameToLayer("EnemyIgnorePlatform");

        lastPosition = transform.position;
    }

    /// <summary>
    /// Decide en cada fotograma si trepar, moverse por la cuerda o patrullar.
    /// </summary>
    void Update()
    {
        // Si no hay referencia al jugador, salir de la función
        if (player == null) return;

        // Calcular la distancia vertical entre el enemigo y el jugador
        float verticalDistance = player.position.y - transform.position.y;

        // Buscar si hay una cuerda alineada con el enemigo
        Transform alignedRope = GetAlignedRope();

        // Si hay una cuerda alineada y el jugador está a una distancia vertical considerable
        if (alignedRope != null && Mathf.Abs(verticalDistance) > 0.1f)
        {
            isClimbing = true;

            // Si el jugador está por encima o si la cuerda se puede trepar (por no estar bloqueada por una plataforma)
            if (verticalDistance > 0f || CanClimbRope(alignedRope))
            {
                gameObject.layer = ignorePlatformLayer;
                Debug.DrawLine(transform.position, transform.position + Vector3.down * 0.7f, Color.green);

                // Determinar la dirección horizontal hacia el jugador
                moveDirection = Mathf.Sign(player.position.x - transform.position.x);

                // Trepar la cuerda en dirección al jugador
                Climb(verticalDistance);
            }
            else
            {
                // Si hay una plataforma debajo, cambiar el layer a defaultLayer y mover normalmente
                if (Physics2D.Raycast(transform.position, Vector2.down, 0.7f, LayerMask.GetMask("Plataforma")))
                {
                    gameObject.layer = defaultLayer;
                    NormalMovement();
                }
            }
        }
        // Si hay cuerda alineada, estamos alineados con el jugador y hay un camino libre hacia él
        else if (alignedRope != null && IsAlignedWithPlayer() && HasClearPathToPlayer())
        {
            TryFlipTowardsPlayer();
            MoveHorizontallyOnRope();
        }
        else
        {
            // Si no hay cuerda alineada, mover normalmente
            NormalMovement();
        }

        // Si el enemigo no está trepando y el jugador está más abajo, intentar bajar a una cuerda inferior
        if (!isClimbing && player.position.y < transform.position.y)
        {
            TryDownToRopeBelow();
        }

        UpdateAnimation();
    }

    /// <summary>
    /// Gira hacia el jugador si mira en sentido contrario.
    /// </summary>
    void TryFlipTowardsPlayer()
    {
        if (Mathf.Sign(player.position.x - transform.position.x) != Mathf.Sign(moveDirection))
        {
            moveDirection *= -1;
            if (flipSprite)
                spriteRenderer.flipX = moveDirection < 0;
        }
    }

    /// <summary>
    /// Avanza en horizontal estando sobre una cuerda.
    /// </summary>
    void MoveHorizontallyOnRope()
    {
        rb.gravityScale = ropeTouchCount > 0 ? 0f : 1f;
        rb.linearVelocity = new Vector2(moveDirection * speed, rb.linearVelocity.y * rb.gravityScale);

        gameObject.layer = defaultLayer;
        UpdateAnimation();
        if (flipSprite)
            spriteRenderer.flipX = moveDirection < 0;
    }

    /// <summary>
    /// Patrulla en horizontal y cambia de sentido si apenas se ha movido.
    /// </summary>
    void NormalMovement()
    {
        isClimbing = false;
        rb.gravityScale = 1f;
        rb.linearVelocity = new Vector2(moveDirection * speed, rb.linearVelocity.y);
        gameObject.layer = defaultLayer;

        if (flipSprite)
            spriteRenderer.flipX = moveDirection < 0;
        
        stuckTime += Time.deltaTime;
        if (stuckTime >= stuckCheckInterval)
        {
            float distanceMoved = Mathf.Abs(transform.position.x - lastPosition.x);
            if (distanceMoved < stuckThreshold)
            {
                // Cambiar dirección si casi no se movió
                moveDirection *= -1;
                if (flipSprite)
                    spriteRenderer.flipX = moveDirection < 0;
            }
            lastPosition = transform.position;
            stuckTime = 0f;
        }
    }

    /// <summary>
    /// Si hay una cuerda justo debajo, empieza a bajar por ella.
    /// </summary>
    void TryDownToRopeBelow()
    {
        Vector2 origin = transform.position;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.7f, LayerMask.GetMask("Rope"));

        if (hit.collider && Mathf.Abs(hit.collider.transform.position.x - transform.position.x) < 0.05f)
        {
            isClimbing = true;
            gameObject.layer = ignorePlatformLayer;
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0f, -speed);
        }
    }

    /// <summary>
    /// Sube o baja por la cuerda según dónde esté el jugador.
    /// </summary>
    /// <param name="verticalDistance">Altura del jugador respecto al perro.</param>
    void Climb(float verticalDistance)
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(0f, verticalDistance > 0f ? speed : -speed);
        UpdateAnimation();
    }

    /// <summary>
    /// Orienta la patrulla hacia el jugador.
    /// </summary>
    void RecalculateDirection()
    {
        if (player == null) return;
        moveDirection = Mathf.Sign(player.position.x - transform.position.x);
        if (flipSprite)
            spriteRenderer.flipX = moveDirection < 0;
    }

    /// <summary>
    /// Indica si se puede bajar por la cuerda sin plataforma ni contenedor que lo impidan.
    /// </summary>
    /// <param name="rope">Tramo de cuerda desde el que se comprueba.</param>
    bool CanClimbRope(Transform rope)
    {
        RaycastHit2D hit = Physics2D.Raycast(rope.position, Vector2.down, 2f, LayerMask.GetMask("Plataforma", "Container"));

        // Si detectamos una plataforma o contenedor, el descenso está bloqueado
        return hit.collider == null;
    }

    /// <summary>
    /// Indica si el jugador está a la misma altura.
    /// </summary>
    bool IsAlignedWithPlayer()
    {
        return Mathf.Abs(transform.position.y - player.position.y) < 0.01f;
    }

    /// <summary>
    /// Indica si no hay plataformas ni contenedores entre el perro y el jugador en horizontal.
    /// </summary>
    bool HasClearPathToPlayer()
    {
        Vector2 direction = new Vector2(player.position.x - transform.position.x, 0).normalized;
        float distance = Mathf.Abs(player.position.x - transform.position.x);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, LayerMask.GetMask("Plataforma", "Container"));
        return hit.collider == null;
    }

    /// <summary>
    /// Devuelve la cuerda centrada con el perro, o null si no hay.
    /// </summary>
    Transform GetAlignedRope()
    {
        foreach (var hit in Physics2D.OverlapCircleAll(transform.position, 0.2f, LayerMask.GetMask("Rope")))
        {
            if (Mathf.Abs(hit.transform.position.x - transform.position.x) < 0.05f)
                return hit.transform;
        }
        return null;
    }

    /// <summary>
    /// Elige la animación de trepar, correr o reposo.
    /// </summary>
    void UpdateAnimation()
    {
        if (isClimbing)
        {
            ChangeAnimation("EnemigoPerro1Climb");
        }
        else if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            ChangeAnimation("EnemigoPerro1Run");
        }
        else
        {
            ChangeAnimation("EnemigoPerro1Idle");
        }
    }

    void ChangeAnimation(string newAnimation)
    {
        animator.Play(newAnimation);
        currentAnimation = newAnimation;
    }

    /// <summary>
    /// Cuenta los tramos de cuerda tocados y mata al jugador al alcanzarlo.
    /// </summary>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Rope"))
        {
            ropeTouchCount++;
            rb.gravityScale = 0f;
        }

        if (other.CompareTag("Player"))
        {
            PlayerController playerController = other.GetComponent<PlayerController>();
            if (playerController != null && !playerController.IsDead)
            {
                playerController.OnDeath();
            }
        }
    }

    /// <summary>
    /// Recupera la gravedad al dejar el último tramo de cuerda.
    /// </summary>
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Rope"))
        {
            ropeTouchCount = Mathf.Max(0, ropeTouchCount - 1);
            if (ropeTouchCount == 0)
            {
                rb.gravityScale = 1f;
            }
        }
    }

    /// <summary>
    /// Corrige la altura al chocar con el borde de una plataforma y da la vuelta al chocar con un contenedor.
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plataforma"))
        {
            // Iteramos sobre los puntos de contacto de la colisión
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Verificamos si el contacto ocurre en los laterales de la plataforma
                if (Mathf.Abs(contact.normal.x) > Mathf.Abs(contact.normal.y))
                {
                    // Comprobamos si la distancia horizontal es pequeña, para ver si está cerca de los bordes
                    float horizontalDistance = Mathf.Abs(contact.point.x - transform.position.x);

                    // Si la distancia horizontal es pequeña, significa que el enemigo está cerca del borde de la plataforma
                    if (horizontalDistance < 0.5f)
                    {
                        // Verificamos la diferencia de altura entre el enemigo y la plataforma
                        float heightDifference = Mathf.Abs(transform.position.y - collision.transform.position.y);

                        // Si la diferencia de altura es pequeña, ajustamos la posición del enemigo
                        if (heightDifference < 0.25f) // Margen de corrección para la altura
                        {
                            float platformHeight = collision.transform.position.y + collision.collider.bounds.extents.y;
                            transform.position = new Vector2(transform.position.x, platformHeight);
                        }
                    }
                }
            }

            if (wasInAir)
            {
                RecalculateDirection();
                wasInAir = false;
            }
        }
        
        if (collision.gameObject.layer == LayerMask.NameToLayer("Container"))
        {
            // Iteramos sobre los puntos de contacto de la colisión
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Verificamos si el punto de contacto está en los lados del contenedor
                if (Mathf.Abs(contact.normal.x) > Mathf.Abs(contact.normal.y))
                {
                    // Si el contacto ocurre por un lado (normal.x es más fuerte que normal.y), cambiamos la dirección
                    moveDirection *= -1;

                    if (flipSprite)
                        spriteRenderer.flipX = moveDirection < 0;

                    // Salimos del bucle porque ya hemos cambiado la dirección
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Anota que ha dejado la plataforma para reorientarse al aterrizar.
    /// </summary>
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plataforma"))
        {
            wasInAir = true;
        }
    }
}
