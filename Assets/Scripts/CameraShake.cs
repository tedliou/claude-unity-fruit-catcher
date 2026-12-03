using System.Collections;
using UnityEngine;

// 掛在 Main Camera 上：呼叫 Shake 讓鏡頭短暫隨機晃動，結束後回到原位。
public class CameraShake : MonoBehaviour
{
    [SerializeField] float duration = 0.25f;
    [SerializeField] float magnitude = 0.15f;

    Vector3 originalPosition;
    Coroutine shaking;

    void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake()
    {
        if (shaking != null)
        {
            StopCoroutine(shaking);
        }
        shaking = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // 晃動幅度隨時間遞減，最後停在原位。
            float strength = magnitude * (1f - elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * strength;
            transform.localPosition = originalPosition + new Vector3(offset.x, offset.y, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
        shaking = null;
    }
}
