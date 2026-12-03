using UnityEngine;

// 掛在水果與炸彈上：掉到地板以下就刪除自己。
public class FallingItem : MonoBehaviour
{
    [SerializeField] float fallLimit = -3f;

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            Destroy(gameObject);
        }
    }
}
