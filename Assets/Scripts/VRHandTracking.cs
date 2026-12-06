using UnityEngine;

public class VRHandTracking : MonoBehaviour
{
    public Transform leftController;
    public Transform rightController;

    public Transform leftHand;
    public Transform rightHand;

    void Update()
    {
        if (leftController != null && leftHand != null)
            leftHand.position = leftController.position;

        if (rightController != null && rightHand != null)
            rightHand.position = rightController.position;
    }
}
