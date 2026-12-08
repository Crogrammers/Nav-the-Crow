using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sound;


    public void playSound(AudioClip other)
    {
        audioSource.PlayOneShot(other);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playSound(sound);
        }
    }
}
