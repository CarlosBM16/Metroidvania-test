using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float velocidad = 8f;
    public float fuerzaSalto = 12f;

    private Rigidbody2D rb;
    private Animator anim;
    private float direccionX;
    private bool estaEnElSuelo = true;
    private int comboAtaque = 1;
    private bool estaAtacando = false;

    // Variables para el wall slide
    public Transform wallCheck; // Un objeto vacío en el frente del caballero
    public LayerMask wallLayer;  // La capa de tus muros
    private bool isTouchingWall;
    private bool isWallSliding;
    public float wallSlideSpeed = 2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // ESTO HARÁ QUE EL JUGADOR IGNORE FÍSICAMENTE A LOS ENEMIGOS
        // Pero los Triggers (el daño) seguirán funcionando perfectamente.
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
        foreach (GameObject enemigo in enemigos)
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), enemigo.GetComponent<Collider2D>());
        }

        // Esto buscará un objeto llamado "WallCheck" que sea hijo del Player
        if (wallCheck == null)
        {
            wallCheck = transform.Find("WallCheck");
        }
    }

    public void OnMove(InputValue value)
    {
        if (saludActual <= 0) return;

        Vector2 inputVector = value.Get<Vector2>();
        direccionX = inputVector.x;

        // Control de AnimState: 0 = Idle, 1 = Run
        if (Mathf.Abs(direccionX) > 0.1f)
            anim.SetInteger("AnimState", 1);
        else
            anim.SetInteger("AnimState", 0);
    }

    public void OnJump(InputValue value)
    {
        if (saludActual <= 0) return;

        if (value.isPressed && estaEnElSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            estaEnElSuelo = false;
            
            // Parámetros de Hero Knight para saltar
            anim.SetTrigger("Jump");
            anim.SetBool("Grounded", false);
        }
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed && estaEnElSuelo && !estaAtacando)
        {
            estaAtacando = true;
            // El Caballero tiene 3 ataques (Attack1, Attack2, Attack3)
            anim.SetTrigger("Attack" + comboAtaque);
            
            // Ciclo de combo simple: 1 -> 2 -> 3 -> 1
            comboAtaque++;
            if (comboAtaque > 3) comboAtaque = 1;

            Invoke("FinalizarAtaque", 0.4f);
        }
    }

    void FinalizarAtaque()
    {
        estaAtacando = false;
    }

    void FixedUpdate()
    {
        float nuevaVelocidadX = 0;

        // 1. Lógica de movimiento horizontal
        if (!estaAtacando)
        {
            nuevaVelocidadX = direccionX * velocidad;
        }
        // Si atacamos, nuevaVelocidadX se queda en 0

        // 2. Aplicamos la velocidad calculada
        rb.linearVelocity = new Vector2(nuevaVelocidadX, rb.linearVelocity.y);

        // 3. Lógica de Wall Slide (Sobrescribe la caída si estamos en la pared)
        if (isWallSliding) 
        {
            float velocidadCaida = Mathf.Clamp(rb.linearVelocity.y, -wallSlideSpeed, float.MaxValue);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocidadCaida);        
        }

        // 4. Girar el Sprite (Flip)
        if (direccionX > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (direccionX < 0) transform.localScale = new Vector3(-1, 1, 1);

        anim.SetFloat("AirSpeedY", rb.linearVelocity.y);
    }
    void Update()
    {
        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);

        if (isTouchingWall && !estaEnElSuelo && direccionX != 0) 
        {
            isWallSliding = true;
        }
        else 
        {
            isWallSliding = false;
        }

        anim.SetBool("WallSlide", isWallSliding);
    }

    // Sistema de detección de suelo
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verificamos si chocamos con algo etiquetado como "Suelo"
        if (collision.gameObject.CompareTag("Suelo"))
        {
            estaEnElSuelo = true;
            anim.SetBool("Grounded", true); // Esto desbloquea la transición a Run
        }
    }

    [Header("Salud")]
    public float saludActual = 5f;
    private bool esInvulnerable = false;

    public void TomarDano(float cantidad)
    {
        if (!esInvulnerable)
        {
            saludActual -= cantidad;
            Debug.Log("Vida restante: " + saludActual);
            
            anim.SetTrigger("Hurt");

            if (saludActual <= 0)
            {
                // --- INICIO DEL CAMBIO ---
                anim.SetTrigger("Death");
                
                // 1. Detenemos la velocidad actual en seco
                rb.linearVelocity = Vector2.zero;

                // 2. Cambiamos el cuerpo a 'Static' para que no resbale ni caiga más
                rb.bodyType = RigidbodyType2D.Static;

                // 3. Desactivamos el collider para que no choque con enemigos mientras está muerto
                GetComponent<Collider2D>().enabled = false;

                this.enabled = false; 
                // --- FIN DEL CAMBIO ---
            }
            else
            {
                StartCoroutine(Invulnerabilidad());
            }
        }
    }

    private System.Collections.IEnumerator Invulnerabilidad()
    {
        esInvulnerable = true;
        yield return new WaitForSeconds(1f); // 1 segundo de gracia
        esInvulnerable = false;
    }

    [Header("Ajustes de Combate")]
    public Transform controladorGolpe; // Arrastra aquí un objeto vacío frente al player
    public float radioGolpe = 0.5f;
    public float danoAtaque = 1f;
    public LayerMask capaEnemigo; // Selecciona "Enemigos" en el Inspector

    // Esta función se debe llamar mediante un Evento de Animación o al final de OnAttack
    public void Golpe()
    {
        Debug.Log("1. ¡La animación ha llamado a la función Golpe()!");

        if (controladorGolpe == null)
        {
            Debug.LogError("¡ERROR: No has asignado el objeto ControladorGolpe en el Inspector!");
            return;
        }
        
        // Creamos un círculo invisible que detecta enemigos
        Collider2D[] objetos = Physics2D.OverlapCircleAll(controladorGolpe.position, radioGolpe, capaEnemigo);

        foreach (Collider2D colisionador in objetos)
        {
            if (colisionador.CompareTag("Enemigo"))
            {
                colisionador.GetComponent<VidaEnemigoMoco>().TomarDano(danoAtaque);
            }
        }
    }

    // Dibujar el círculo en el editor para verlo
    private void OnDrawGizmosSelected()
    {
        if (controladorGolpe != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(controladorGolpe.position, radioGolpe);
        }
    }
}   

