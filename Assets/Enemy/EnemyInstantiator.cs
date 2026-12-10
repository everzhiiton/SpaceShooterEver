using System;
using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] private TwinBee player;
    [Space()]
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] float SpawnTime = 2.3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateEnemy());
    }

    IEnumerator InstantiateEnemy()
    {
        while (true)
        {   
            yield return new WaitForSeconds(SpawnTime);
            float randX = UnityEngine.Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = UnityEngine.Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            //Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);  .            
            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity).GetComponent<Enemy>().Initialize(player);
        }
    }
}
