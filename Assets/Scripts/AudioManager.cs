using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip respawnSound;
    public AudioClip monsterFootsteps;
    public AudioClip monsterChase;
    public AudioClip forestAmbience;

    public void PlayRespawn()
    {
        PlaySound(respawnSound);
    }

    public void PlayMonsterFootsteps()
    {
        PlaySound(monsterFootsteps);
    }

    public void PlayMonsterChase()
    {
        PlaySound(monsterChase);
    }

    public void PlayForestAmbience()
    {
        PlaySound(forestAmbience);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
