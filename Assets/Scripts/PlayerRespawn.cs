using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform spawnPoint;
    public Rigidbody playerBody;

    public void Respawn()
    {
        if (spawnPoint == null) return;

        playerBody.position = spawnPoint.position;
        playerBody.linearVelocity = Vector3.zero;
        playerBody.angularVelocity = Vector3.zero;
    }
}
