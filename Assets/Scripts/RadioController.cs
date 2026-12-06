using UnityEngine;

public class RadioController : MonoBehaviour
{
    public AudioSource radioAudio;

    void Start()
    {
        if (radioAudio != null)
        {
            radioAudio.loop = true;
            radioAudio.Play();
        }
    }
}
