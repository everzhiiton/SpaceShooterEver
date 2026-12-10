using System.Collections;
using UnityEngine;

public class ShieldInstantiator : MonoBehaviour
{
    [SerializeField] private GameObject shieldPrefab;
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;
    [SerializeField] private float spawnInterval = 12f;

    private void Start()
    {
        StartCoroutine(SpawnShields());
    }

    private IEnumerator SpawnShields()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            float x = Random.Range(topLeft.position.x, bottomRight.position.x);
            float y = Random.Range(bottomRight.position.y, topLeft.position.y);

            Vector3 spawnPosition = new Vector3(x, y, 0f);
            Instantiate(shieldPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
