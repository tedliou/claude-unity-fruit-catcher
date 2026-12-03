using UnityEngine;

// 每隔 spawnInterval 秒，在畫面上方隨機的 X 位置生成一個水果或炸彈。
public class FruitSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] prefabs;
    [SerializeField] float spawnInterval = 1.2f;
    [SerializeField] float spawnHeight = 9f;
    [SerializeField] float spawnRangeX = 9f;

    float timer;

    void Update()
    {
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
        Instantiate(prefab, position, prefab.transform.rotation);
    }
}
