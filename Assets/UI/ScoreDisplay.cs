using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    private int score;

    private void Start()
    {
        scoreText.text = score.ToString("D3");
    }

    public void AddPoints(int points)
    {
        score += points;
        scoreText.text = score.ToString("D3");
    }
}
