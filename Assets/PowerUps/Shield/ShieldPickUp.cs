using UnityEngine;

public class ShieldPickUp : MonoBehaviour
{
    [SerializeField] private float lifetime = 6f;
    [SerializeField] private AudioClip pickupSound; 
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<TwinBee>(out var player))
        {
            GameAudio.PlayEffect(pickupSound);
            player.ActivateShield(); //asigna el tiempo que dura activado el escudo
            Destroy(gameObject);
        }
    }
}
