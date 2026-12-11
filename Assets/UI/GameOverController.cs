using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private float restartDelay = 1f;
    private bool canRestart;
    public bool IsGameOver => gameOverPanel.activeSelf; //para saber si el panel de Game Over está activo o no

    private void Start()
    {
        gameOverPanel.SetActive(false);
    }

    public void ShowPanelGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        StartCoroutine(EnableRestartAfterDelay());
    }

    private IEnumerator EnableRestartAfterDelay()
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        canRestart = true;
    }

    private void Update()
    {
        if (canRestart && Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("SpaceShooter");
        }
    }
}
