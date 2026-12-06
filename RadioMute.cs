using UnityEngine;

public class RadioMute : MonoBehaviour
{
    public AudioSource radioAudio;
    private bool isMuted = false;

    public void ToggleMute()
    {
        isMuted = !isMuted;
        radioAudio.mute = isMuted;
    }
}
