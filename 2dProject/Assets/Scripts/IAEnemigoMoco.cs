using UnityEngine;
using System.Collections; // Necesario para usar Corrutinas (IEnumerator)

public class IAEnemigoMoco : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 3f;
    public float radioDeteccion = 5f;
    public float distanciaAtaque = 1.5f;
    private bool muerto = false;
    public float tiempoEntreAtaques = 1.2f; // Puedes ajustarlo desde el Inspector
    
    private bool enCooldown = false; 
    private Transform player;
    private Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (muerto || player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia <= distanciaAtaque)
        {
            if (!enCooldown) 
            {
                Atacar();
            }
            else 
            {
                GirarHaciaPlayer();
                anim.SetInteger("AnimState", 0); 
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }
        else if (distancia <= radioDeteccion)
        {
            Perseguir();
        }
        else
        {
            anim.SetInteger("AnimState", 0);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void GirarHaciaPlayer()
    {
        float direccionX = player.position.x - transform.position.x;
        
        // Si antes tenías (3 y -3) y fallaba, cámbialos de sitio:
        // Ahora: si el player está a la derecha (>0), ponemos escala negativa
        float nuevaEscalaX = direccionX > 0 ? -3f : 3f; 
        
        transform.localScale = new Vector3(nuevaEscalaX, 3f, 3f);
    }

    void Perseguir()
    {
        anim.SetInteger("AnimState", 2); 
        GirarHaciaPlayer(); // Aprovechamos la función de giro aquí también
        
        Vector2 direccion = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direccion.x * velocidad, rb.linearVelocity.y);
    }

    void Atacar()
    {
        rb.linearVelocity = Vector2.zero; 
        GirarHaciaPlayer();

        anim.SetTrigger("Attack"); 
        StartCoroutine(CooldownAtaque()); // Iniciamos la espera
    }

    IEnumerator CooldownAtaque()
    {
        enCooldown = true; // Bloquea el ataque
        yield return new WaitForSeconds(tiempoEntreAtaques); // Espera los segundos que quieras
        enCooldown = false; // Desbloquea el ataque
    }

    // Esta función se llamará desde un frame de la animación de ataque
    public void RealizarDano()
    {
        if (player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        // Si el jugador sigue cerca cuando el hongo estira la cabeza/brazo
        if (distancia <= distanciaAtaque + 0.5f) 
        {
            // Buscamos el componente del Player y llamamos a su función TomarDano
            PlayerController jugadorScript = player.GetComponent<PlayerController>();
            if (jugadorScript != null)
            {
                jugadorScript.TomarDano(1f); // Quita 1 de vida (puedes cambiarlo)
            }
        }
    }

    public void DesactivarIA()
    {
        muerto = true;
        rb.linearVelocity = Vector2.zero; // Último ajuste de velocidad antes de ser estático
    }

    
}