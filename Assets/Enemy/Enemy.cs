using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -3f;
    [SerializeField] private float lifetime = 10f;

    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private Transform enemyShotPosition;
    [SerializeField] private float shotInterval = 2f;
    private float elapsedShotTime;

    [Header("Puntos")]
    [SerializeField] private int pointsOnDefeat = 100;
    private TwinBee player;
    private bool defeated;
    public void Initialize(TwinBee player)
    {
        this.player = player; //le mando la referencia al player para poder asignarle los puntos cuando lo elimine. 
    }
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
        if(defeated)//para que no se ejecute el codigo de colision si ya fue derrotado.
        {
            return;
        }

        if (other.CompareTag("PlayerShot"))
        {
            Defeat(true); //solo le doy puntos si fue derrotado por un disparo del jugador.
        }
        else if (other.CompareTag("Player"))//con el escudo le doy puntos al jugador, si no tiene escudo no le doy puntos.
        {
            bool shieldWasActive = player.IsShieldActive;
            Defeat(shieldWasActive);
            player.TakeDamage();
        }
    }
    private void Defeat(bool awardPoints)
    {
        defeated = true;

        if (awardPoints)
        {
            player.AddPoints(pointsOnDefeat);
        }

        Destroy(gameObject);
    }
}
