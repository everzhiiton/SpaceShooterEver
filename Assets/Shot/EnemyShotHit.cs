using UnityEngine;

public class EnemyShotHit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("La bala enemiga golpeó a TwinBee.");
            Destroy(gameObject);
        }
    }
}
