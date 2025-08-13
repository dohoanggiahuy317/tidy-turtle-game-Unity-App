using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("================Audio Sources================")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;   
    [SerializeField] AudioClip uiClick;   
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip boxSortedSound;
    [SerializeField] private AudioClip powerUpSound;
    [SerializeField] private AudioClip destroyBoxWithUpSound;

    [Header("================Audio Clips================")]
    public AudioClip background;

    public static AudioManager instance;
    private void Start() {
        musicSource.loop = true;
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource.clip = background;
            musicSource.Play();
        } 
        else {
            Destroy(gameObject);
        }
    }
    public void PlayUIClick()
    {
    if (uiClick != null)
        {
        sfxSource.PlayOneShot(uiClick);
        }
    }
    
    public void PlayWinSound()
    {
        if (winSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(winSound,4.0f);
        }
    }
    
    public void PlayBoxSortedSound()
    {
        if (boxSortedSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(boxSortedSound,4.0f);
        }
    }

    public void PlayPowerUpConsumption()
    {
        if (powerUpSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(powerUpSound);
        }
    }

    public void PlayDestroyBoxWithPU()
    {
        if (destroyBoxWithUpSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(destroyBoxWithUpSound);
        }
    }
}
