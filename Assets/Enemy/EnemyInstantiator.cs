using System;
using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [Space()]
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateEnemy());
    }

    IEnumerator InstantiateEnemy()
    {
        while (true)
        {   
            yield return new WaitForSeconds(2.3f);
            float randX = UnityEngine.Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = UnityEngine.Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);            
        }
    }
}
