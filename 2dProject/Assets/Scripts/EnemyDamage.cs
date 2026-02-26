using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        // Buscamos el componente PlayerController en el objeto que tocamos
        // O en cualquiera de sus padres (por si el collider está en un hijo)
        PlayerController player = collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            Debug.Log("¡Encontré al Player por componente!");
            player.TomarDano(1f);
        }
    }
}