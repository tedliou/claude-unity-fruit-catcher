using UnityEngine;

// 掛在有 Audio Source 的物件上：播放接到水果、接到炸彈與 Game Over 的音效。
// 整體音量調 Audio Source 的 Volume，個別音效的音量調下面三個欄位。
[RequireComponent(typeof(AudioSource))]
public class SoundEffects : MonoBehaviour
{
    [SerializeField] AudioClip catchClip;
    [SerializeField] AudioClip bombClip;
    [SerializeField] AudioClip gameOverClip;
    [SerializeField, Range(0f, 1f)] float catchVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] float bombVolume = 1f;
    [SerializeField, Range(0f, 1f)] float gameOverVolume = 1f;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayCatch()
    {
        audioSource.PlayOneShot(catchClip, catchVolume);
    }

    public void PlayBomb()
    {
        audioSource.PlayOneShot(bombClip, bombVolume);
    }

    public void PlayGameOver()
    {
        audioSource.PlayOneShot(gameOverClip, gameOverVolume);
    }
}
