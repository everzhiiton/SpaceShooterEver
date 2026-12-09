using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private int lives = 3;
    [SerializeField] private GameOverController gameOverController;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;

    [Header("Input Actions")]
    [SerializeField]
    private InputActionReference move;
    [Space()]
    [SerializeField]
    private InputActionReference shot;
    [SerializeField]
    private InputActionReference bomb;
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
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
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
        
    }

    // Update is called once per frame
    void Update()
    {
        if(mustShot && lives > 0)
        {            
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity );
            mustShot = false;
        }

        transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;
        
        //así no hacer
        //if(shot.action.WasPressedThisFrame())
        //{
        //    Debug.Log("Shot");
        //}
    }
    public void TakeDamage()
    {
        if (lives <= 0)
        {            
            return;
        }

        lives--;
        if (lives == 0)
        {
            gameOverController.ShowPanelGameOver();
        }
        //Debug.Log($"Vidas restantes: {lives}");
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
