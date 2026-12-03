using UnityEngine;
using UnityEngine.InputSystem;

// 用方向鍵或 A／D 左右移動籃子，並限制在攝影機看得到的範圍內。
public class BasketController : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] GameManager gameManager;

    Camera mainCamera;
    float halfWidth;

    void Start()
    {
        mainCamera = Camera.main;
        halfWidth = GetComponent<Renderer>().bounds.extents.x;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float direction = 0f;
        if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
        {
            direction -= 1f;
        }
        if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
        {
            direction += 1f;
        }

        Vector3 position = transform.position;
        position.x += direction * speed * Time.deltaTime;

        // 算出籃子所在深度的畫面左右邊界。
        float depth = Vector3.Dot(position - mainCamera.transform.position, mainCamera.transform.forward);
        float left = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, depth)).x + halfWidth;
        float right = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, depth)).x - halfWidth;
        position.x = Mathf.Clamp(position.x, left, right);

        transform.position = position;
    }

    // 籃子的 Box Collider 是 Trigger，東西碰到時會呼叫這裡。
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fruit"))
        {
            gameManager.AddScore(other.GetComponent<FallingItem>().Points);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            gameManager.LoseLife();
            Destroy(other.gameObject);
        }
    }
}
