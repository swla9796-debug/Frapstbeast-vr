using UnityEngine;

public class GorillaVRPlayer : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;
    public float moveForce = 8f;
    public float maxSpeed = 6f;

    private Rigidbody body;

    void Start()
    {
        body = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (body == null) return;

        Vector3 movement =
            (leftHand.position - transform.position) +
            (rightHand.position - transform.position);

        if (movement.magnitude > 1f)
        {
            body.AddForce(-movement.normalized * moveForce);
        }

        body.linearVelocity = Vector3.ClampMagnitude(
            body.linearVelocity, maxSpeed
        );
    }
}
