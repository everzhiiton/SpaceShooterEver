using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Properties")]
    private const int MaxLives = 3;
    [SerializeField] private int lives = MaxLives;
    [SerializeField] private LivesDisplay livesDisplay;
    [SerializeField] private GameOverController gameOverController;
    [SerializeField] private ScoreDisplay scoreDisplay;
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("Shield")]
    [SerializeField] private float shieldDuration = 5f;
    private float shieldTimeRemaining;
    [SerializeField] private GameObject shieldVisual;
    public bool IsShieldActive => shieldTimeRemaining > 0f; //para saber si está activo o no el escudo

    [Header("Animation")]
    [SerializeField] private Animator playerAnimator;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private AudioClip shotSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip missionStartSound;

    [Header("Input Actions")]
    [SerializeField]
    private InputActionReference move;
    [Space()]
    [SerializeField]
    private InputActionReference shot;
    [SerializeField]
    private InputActionReference bomb;

    [Header("Bounds")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;

    private void Awake()
    {
        
    }
    private void OnEnable()
    {
        // Enable the input actions when the script is enabled
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        
        shot.action.started += OnShot;

        GameAudio.PlayEffect(missionStartSound); //FX
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        if (Time.timeScale > 0f && lives > 0) //primero verifico antes de permitirle disparar
        {
            mustShot = true;
            GameAudio.PlayEffect(shotSound); //FX
        }
    }

    Vector2 rawMovement;
    [SerializeField] float speed = 10f;
    private void OnMove(InputAction.CallbackContext context)
    {
        //Debug.Log($"OnMove {context.action}-{context.phase}");
        rawMovement = context.ReadValue<Vector2>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        livesDisplay.UpdateHearts(lives);
        shieldVisual.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (mustShot && lives > 0 && Time.timeScale > 0f)
        {            
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity );
            mustShot = false;
        }

        //transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime; //old sin bounds
        MovePlayer(); //restringe segun bounds

        if (shieldTimeRemaining > 0f) //cada que agarra un escudo se renueva el tiempo que dura activado
        {
            shieldTimeRemaining = Mathf.Max(0f, shieldTimeRemaining - Time.deltaTime);

            if (shieldTimeRemaining == 0f)
            {
                shieldVisual.SetActive(false); //lo desactivo al terminarse el tiempo del escudo
            }
        }
        //así no hacer
        //if(shot.action.WasPressedThisFrame())
        //{
        //    Debug.Log("Shot");
        //}
    }

    private void MovePlayer()
    {
        //Vector3 position = transform.position + (Vector3)(rawMovement * speed) * Time.deltaTime; //OLD sin auemnto de velocidad

        //ahora considero el aumento de velocidad del player segun el nivel de dificultad actual
        float currentSpeed = speed * difficultyManager.PlayerSpeedMultiplier;
        Vector3 position = transform.position + (Vector3)(rawMovement * currentSpeed) * Time.deltaTime;

        //limito la posicion del player para que no se salga de la pantalla segun los bounds
        position.x = Mathf.Clamp(position.x, topLeft.position.x, bottomRight.position.x);
        position.y = Mathf.Clamp(position.y, bottomRight.position.y, topLeft.position.y);

        transform.position = position;
    }

    #region PowerUps
    public void ActivateShield()
    {
        shieldTimeRemaining = shieldDuration;
        shieldVisual.SetActive(true); //muestro el visual del escudo
        //Debug.Log("Escudo activado.", this);
    }
    public bool TryRecoverLife()
    {
        if (lives <= 0 || lives >= MaxLives)
        {
            return false;
        }

        lives++;
        livesDisplay.UpdateHearts(lives);
        return true;
    }
    #endregion

    public void TakeDamage(bool ignoreShield = false) //lo de ignoreShield es para cuando el enemigo toca el extremo inferior
    {
        if (lives <= 0 || (IsShieldActive && !ignoreShield))
        {
            return;
        }

        lives--;
        
        playerAnimator.Play("takeDamage",0,0f);
        livesDisplay.UpdateHearts(lives);
        if (lives == 0)
        {
            gameOverController.ShowPanelGameOver();
            GameAudio.PlayEffect(deathSound); //FX
        }
        else
        {
            GameAudio.PlayEffect(hitSound); //FX
        }
        //Debug.Log($"Vidas restantes: {lives}");
    }

    public void AddPoints(int points)
    {
        scoreDisplay.AddPoints(points);
    }

    private void OnDisable()
    {
        // Disable the input actions when the script is disabled
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
    }
}
