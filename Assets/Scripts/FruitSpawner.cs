using UnityEngine;

// 每隔 spawnInterval 秒，在畫面上方隨機的 X 位置生成一個水果或炸彈。
// 每過 speedUpEvery 秒，間隔乘上 speedUpFactor，讓東西掉得更頻繁。
public class FruitSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] prefabs;
    [SerializeField] float spawnInterval = 1.2f;
    [SerializeField] float spawnHeight = 9f;
    [SerializeField] float spawnRangeX = 9f;

    [Header("Speed Up")]
    [SerializeField] float speedUpEvery = 15f;
    [SerializeField] float speedUpFactor = 0.8f;
    [SerializeField] float minSpawnInterval = 0.4f;

    [SerializeField] GameManager gameManager;

    float timer;
    float speedUpTimer;

    void Update()
    {
        if (gameManager.IsGameOver)
        {
            return;
        }

        speedUpTimer += Time.deltaTime;
        if (speedUpTimer >= speedUpEvery)
        {
            speedUpTimer = 0f;
            spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval * speedUpFactor);
        }

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        Vector3 position = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnHeight, 0f);
        GameObject item = Instantiate(prefab, position, prefab.transform.rotation);
        item.GetComponent<FallingItem>().Setup(gameManager);
    }
}
