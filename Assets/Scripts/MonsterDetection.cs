using UnityEngine;

public class MonsterDetection : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 10f;

    public bool CanSeePlayer()
    {
        if (player == null) return false;

        return Vector3.Distance(
            transform.position,
            player.position
        ) <= detectionRange;
    }
}
