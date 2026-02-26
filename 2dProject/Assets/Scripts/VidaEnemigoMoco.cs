using UnityEngine;

public class VidaEnemigoMoco : MonoBehaviour
{
    public float saludMax = 3f;
    private float saludActual;
    private Animator anim;
    private bool estaMuerto = false;

    void Start()
    {
        saludActual = saludMax;
        anim = GetComponent<Animator>();
    }

    public void TomarDano(float cantidad)
    {
        if (estaMuerto) return;

        saludActual -= cantidad;
        anim.SetTrigger("Hurt"); // Usará los sprites "hit-1, 2, 3" de tu imagen

        if (saludActual <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        estaMuerto = true;
        anim.SetTrigger("Death");
        
        // Avisamos al script de movimiento que se detenga
        GetComponent<IAEnemigoMoco>().DesactivarIA(); 
        
        if (GetComponent<Rigidbody2D>() != null) 
        {
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }

        GetComponent<Collider2D>().enabled = false;
        this.enabled = false; 
    }
}