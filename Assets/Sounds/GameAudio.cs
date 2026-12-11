using UnityEngine;

public class GameAudio : MonoBehaviour
{
    private static GameAudio instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectsSource;

    private void Awake()
    {
        //verifico que no haya un gameaudio ya existente en la escena, si lo hay, destruyo este
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        musicSource.Play();
    }

    public static void PlayEffect(AudioClip clip)
    {
        if (instance != null && clip != null)
        {
            instance.effectsSource.PlayOneShot(clip);
        }
    }
}
