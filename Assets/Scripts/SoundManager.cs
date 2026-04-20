using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [SerializeField] private Button mainButton;
    [SerializeField] private AudioSource audioSource;

    private AudioClip clipToPlay;
    private void Awake()
    {
        Instance = this;
        mainButton.onClick.AddListener(PlayClickSound);
    }
    
    public void Setup(AudioClip clip)
    {
        clipToPlay = clip;
    }
    private void PlayClickSound()
    {
        if(clipToPlay == null) return;
        if(audioSource.isPlaying) return;
        audioSource.PlayOneShot(clipToPlay);
    }
}
