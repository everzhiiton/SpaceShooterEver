using UnityEngine;

public class EnemyShotHit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision.TryGetComponent<TwinBee>(out var player)) //veo si al q golpeó tiene el componente TwinBee para decirle que tome daño
        {
            player.TakeDamage();
            Destroy(gameObject);
        }
    }
}
