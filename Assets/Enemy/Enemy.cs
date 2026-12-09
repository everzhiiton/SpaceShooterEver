using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -3f;
    [SerializeField] private float lifetime = 10f;

    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private Transform enemyShotPosition;
    [SerializeField] private float shotInterval = 2f;
    private float elapsedShotTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
        elapsedShotTime = 0f;
    }

    // Update is called once per frame

    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
        CountTimeToShot();
    }
    private void CountTimeToShot()
    {
        elapsedShotTime += Time.deltaTime;

        if (elapsedShotTime >= shotInterval)
        {
            Fire();
            elapsedShotTime = 0f;
        }
    }

    private void Fire() //instancio una bala enemiga en la posicion designada.
    {
        Instantiate(enemyShotPrefab, enemyShotPosition.position, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<TwinBee>(out var player))
        {
            player.TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("PlayerShot")) //veo si el objeto que colisiona es el player o la bala del player que tienen el mismo tag
        {            
            Destroy(gameObject);
        }
    }
}
