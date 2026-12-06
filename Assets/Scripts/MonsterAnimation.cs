using UnityEngine;

public class MonsterAnimation : MonoBehaviour
{
    public Animator monsterAnimator;

    public void SetRunning(bool running)
    {
        if (monsterAnimator == null) return;

        monsterAnimator.SetBool("IsRunning", running);
    }

    public void SetIdle()
    {
        if (monsterAnimator == null) return;

        monsterAnimator.SetBool("IsRunning", false);
    }
}
