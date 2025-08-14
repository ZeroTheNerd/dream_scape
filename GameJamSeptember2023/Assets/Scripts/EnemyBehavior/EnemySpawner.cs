using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject badGuy = null;
    [SerializeField] private Transform spawnPoints = null;
    [SerializeField] private Transform enemyList = null;
    [SerializeField] private float spawnRate = 1.0f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnThem());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator SpawnThem()
    {
        yield return new WaitForSeconds(spawnRate);
        GameObject instance = Instantiate(badGuy, spawnPoints.GetChild(Random.Range(0, spawnPoints.childCount - 1)));
        instance.transform.SetParent(enemyList);
        StartCoroutine(SpawnThem());
    }
}
