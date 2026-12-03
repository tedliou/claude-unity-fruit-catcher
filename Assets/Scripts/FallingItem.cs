using UnityEngine;

// 掛在水果與炸彈上：記住接到時的分數；水果掉到地板以下算漏接。
public class FallingItem : MonoBehaviour
{
    [SerializeField] int points = 10;
    [SerializeField] float fallLimit = -3f;

    GameManager gameManager;

    public int Points => points;

    // 由 FruitSpawner 生成時呼叫，告訴它要回報給哪個 GameManager。
    public void Setup(GameManager manager)
    {
        gameManager = manager;
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            if (CompareTag("Fruit") && gameManager != null)
            {
                gameManager.LoseLife();
            }
            Destroy(gameObject);
        }
    }
}
