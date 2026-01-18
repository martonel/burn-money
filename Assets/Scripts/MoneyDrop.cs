using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyDrop : MonoBehaviour
{
    public GameObject moneyPrefab; // Pénzköteg prefab
    public GameObject[] powerUps; // Gyorsító tárgyak tömbje
    public Transform spawnArea; // A spawn zóna (pl. a képernyõ teteje)
    public float spawnRate = 1f; // Mennyi idõnként esik egy tárgy

    public PlayerController playerController;

    void Start()
    {
        StartCoroutine(SpawnMoney());
    }

    IEnumerator SpawnMoney()
    {
        yield return new WaitForSeconds(3.0f);
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);
            SpawnRandomObject();
        }
    }

    void SpawnRandomObject()
    {
        float randomValue = Random.value;
        float chance = 0.85f;
        if (playerController.IsHikingShoeActive())
        {
            randomValue = 0;
            chance = 1f;
        }
        GameObject objToSpawn = (randomValue < chance) ? moneyPrefab : powerUps[Random.Range(0, powerUps.Length)];
        Vector3 spawnPosition = new Vector3(Random.Range(-7f, 7f), spawnArea.position.y, 0);
        Instantiate(objToSpawn, spawnPosition, Quaternion.identity);
    }
}
