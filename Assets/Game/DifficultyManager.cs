using TMPro;
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private int enemiesPerLevel = 10;
    [SerializeField] private int maxLevel = 5;
    [SerializeField] private float playerSpeedPercentPerLevel = 25f;
    
    [Header("Enemy")]
    [SerializeField] private float enemySpeedPercentPerLevel = 15f;
    [SerializeField] private float enemyBulletSpeedPercentPerLevel = 25f;
    [SerializeField] private float enemyFireRatePercentPerLevel = 25f;
    [SerializeField] private float enemySpawnRatePercentPerLevel = 25f;

    private int defeatedEnemies;
    private int currentLevel = 1;
    //multiplicadores
    public float PlayerSpeedMultiplier => 1f + (currentLevel - 1) * (playerSpeedPercentPerLevel / 100f); //para generar ese multiplicador de velocidad para q el player llamen acá
    
    public float EnemySpeedMultiplier => 1f + (currentLevel - 1) * (enemySpeedPercentPerLevel / 100f);//lo mismo pero para el enemy
    public float EnemyBulletSpeedMultiplier => 1f + (currentLevel - 1) * (enemyBulletSpeedPercentPerLevel / 100f);
    public float EnemyFireRateMultiplier => 1f + (currentLevel - 1) * (enemyFireRatePercentPerLevel / 100f);
    public float EnemySpawnRateMultiplier => 1f + (currentLevel - 1) * (enemySpawnRatePercentPerLevel / 100f);

    private void Start()
    {
        UpdateLevelText();
    }

    private void UpdateLevelText()
    {
        levelText.text = currentLevel.ToString();
    }

    public void RegisterEnemyDefeat()
    {
        defeatedEnemies++;

        int newLevel = Mathf.Min(
            maxLevel, 1 + defeatedEnemies / enemiesPerLevel);

        if (newLevel > currentLevel)
        {
            currentLevel = newLevel;
            UpdateLevelText();
            Debug.Log($"Nivel {currentLevel} · {defeatedEnemies} bajas", this);
        }
    }
}
