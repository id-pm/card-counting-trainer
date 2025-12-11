using UnityEngine;

public class Audio : MonoBehaviour
{
    public AudioClip[] clip;
    private static AudioSource mS;
    private static Audio audioController;
    private void Awake()
    {
        audioController = this;
        mS = GetComponent<AudioSource>();
    }
    public static void PlaySound(int index, float p1 = 1f, float p2 = 1f)
    {
        mS.pitch = Random.Range(p1, p2);
        mS.PlayOneShot(audioController.clip[index]);
    }
    public static void ChangeVolume(float volume)
    {
        mS.volume = volume / 100;
    }
}
