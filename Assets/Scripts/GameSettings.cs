using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public float playerSpeed = 1f;
    public float monsterSpeed = 3.5f;
    public float armReach = 1f;
    public float volume = 0.8f;

    public void SetPlayerSpeed(float value)
    {
        playerSpeed = Mathf.Clamp(value, 0.8f, 1.3f);
    }

    public void SetMonsterSpeed(float value)
    {
        monsterSpeed = Mathf.Clamp(value, 2f, 5f);
    }

    public void SetArmReach(float value)
    {
        armReach = Mathf.Clamp(value, 0.8f, 1.5f);
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        AudioListener.volume = volume;
    }
}
