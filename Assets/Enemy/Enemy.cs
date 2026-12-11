using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -3f;
    [SerializeField] private float lifetime = 10f;

    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private Transform enemyShotPosition;
    [SerializeField] private float shotInterval = 2f;
    [SerializeField] private AudioClip defeatSound;
    private float elapsedShotTime;

    [Header("Puntos")]
    [SerializeField] private int pointsOnDefeat = 100;
    private TwinBee player;
    private DifficultyManager difficultyManager;
    private bool defeated;
    [Space()]
    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    public void Initialize(TwinBee player, DifficultyManager difficultyManager)
    {
        this.player = player;
        this.difficultyManager = difficultyManager;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
        elapsedShotTime = 0f;
        Fire();
    }

    // Update is called once per frame

    void Update()
    {
        //transform.position += Vector3.up * Time.deltaTime * speed; //OLD no considera aumento velocidad

        float currentSpeed = speed * difficultyManager.EnemySpeedMultiplier;
        transform.position += Vector3.up * Time.deltaTime * currentSpeed;

        CountTimeToShot();
    }
    private void CountTimeToShot()
    {
        elapsedShotTime += Time.deltaTime;

        float currentShotInterval = shotInterval / difficultyManager.EnemyFireRateMultiplier;

        if (elapsedShotTime >= currentShotInterval)
        {
            Fire();
            elapsedShotTime = 0f;
        }
    }

    private void Fire() //instancio una bala enemiga en la posicion designada.
    {
        //Instantiate(enemyShotPrefab, enemyShotPosition.position, Quaternion.identity); //OLD no considera aumento velocidad

        GameObject spawnedShot = Instantiate(enemyShotPrefab, enemyShotPosition.position, Quaternion.identity);

        spawnedShot.GetComponent<Shot>().MultiplySpeed(difficultyManager.EnemyBulletSpeedMultiplier); //ahora si considero el aumento de velolcidad
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(defeated)//para que no se ejecute el codigo de colision si ya fue derrotado.
        {
            return;
        }
        
        if (other.CompareTag("EnemyExit")) //primero compruebo si llegó al final, sino vemos si fue una bala o el mismo player quien lo eliminó
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Defeat(false);//osea no doy puntos
            player.TakeDamage(ignoreShield: true);
            return;
        }
        if (other.CompareTag("PlayerShot"))
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Defeat(true); //solo le doy puntos si fue derrotado por un disparo del jugador.
        }
        else if (other.CompareTag("Player"))//con el escudo le doy puntos al jugador, si no tiene escudo no le doy puntos.
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            bool shieldWasActive = player.IsShieldActive;
            Defeat(shieldWasActive);
            player.TakeDamage();
        }
    }
    private void Defeat(bool awardPoints)
    {
        defeated = true;
        GameAudio.PlayEffect(defeatSound); //FX
        if (awardPoints)
        {
            player.AddPoints(pointsOnDefeat);
            difficultyManager.RegisterEnemyDefeat();
        }

        Destroy(gameObject);
    }
}
