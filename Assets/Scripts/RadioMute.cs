
using UnityEngine;

public class RadioMute : MonoBehaviour
{
    public AudioSource radioAudio;

    private bool isMuted = false;

    public void ToggleMute()
    {
        if (radioAudio == null) return;

        isMuted = !isMuted;
        radioAudio.mute = isMuted;
    }
}
