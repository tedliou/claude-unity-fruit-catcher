using UnityEngine;
using UnityEngine.InputSystem;

// 用方向鍵或 A／D 左右移動籃子，並限制在攝影機看得到的範圍內。
public class BasketController : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] GameManager gameManager;

    [Header("Effects")]
    [SerializeField] ParticleSystem juiceSplashPrefab;
    [SerializeField] ParticleSystem bombBlastPrefab;
    [SerializeField] CameraShake cameraShake;
    [SerializeField] Vector3 effectOffset = new Vector3(0f, 0.5f, 0f);
    [SerializeField] SoundEffects soundEffects;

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
            PlayJuiceSplash(other.GetComponent<Renderer>().sharedMaterial.color);
            soundEffects.PlayCatch();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            gameManager.LoseLife();
            PlayBombBlast();
            soundEffects.PlayBomb();
            Destroy(other.gameObject);
        }
    }

    // 在籃子的位置噴出和水果同色的果汁，粒子播完後 Prefab 會自己刪除。
    void PlayJuiceSplash(Color color)
    {
        ParticleSystem juice = Instantiate(juiceSplashPrefab, transform.position + effectOffset, Quaternion.identity);
        ParticleSystem.MainModule main = juice.main;
        main.startColor = color;
        juice.Play();
    }

    // 炸彈：火花加煙，並讓鏡頭輕微震動。
    void PlayBombBlast()
    {
        Instantiate(bombBlastPrefab, transform.position + effectOffset, Quaternion.identity);
        cameraShake.Shake();
    }
}
