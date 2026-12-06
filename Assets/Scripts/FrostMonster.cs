using UnityEngine;

public class FrostMonster : MonoBehaviour
{
    public Transform body;
    public Transform head;
    public bool beTheMonster = false;

    public float normalSpeed = 2f;
    public float monsterSpeed = 3.5f;
    public float swayAmount = 12f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (beTheMonster)
        {
            // وضع الوحش: الجسم ينحني ويتحرك بدون أرجل
            if (body != null)
            {
                body.localRotation = Quaternion.Euler(
                    Mathf.Sin(timer * 4f) * 8f,
                    0,
                    Mathf.Sin(timer * 3f) * swayAmount
                );
            }
        }
        else
        {
            // الوحش العادي: حركة جسم ثقيلة ومخيفة
            if (body != null)
            {
                body.localRotation = Quaternion.Euler(
                    Mathf.Sin(timer * 2f) * 4f,
                    0,
                    Mathf.Sin(timer * 1.5f) * 5f
                );
            }
        }

        if (head != null)
        {
            head.localRotation = Quaternion.Euler(
                Mathf.Sin(timer * 3f) * 10f,
                Mathf.Sin(timer * 1.7f) * 12f,
                0
            );
        }
    }
}
