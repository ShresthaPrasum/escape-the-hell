using UnityEngine;

public class TreeBranch : MonoBehaviour
{
    public Transform pivot;
    public Transform tip;
    public float maxAngle = 25f;
    public float speed = 5f;
    public int dir = -1;

    private Transform player;
    private float baseAngle;
    private float currentOffset;

    void Start()
    {
        baseAngle = transform.localEulerAngles.z;

        if (baseAngle > 180f) baseAngle -= 360f;
    }

    void FixedUpdate()
    {
        float targetOffset = 0f;

        if (player != null)
        {
            float totalLen = Vector2.Distance(pivot.position, tip.position);

            float distance = Vector2.Distance(pivot.position, player.position);
            
            float time = Mathf.Clamp01(distance / Mathf.Max(0.001f, totalLen));

            targetOffset = dir * maxAngle * time;
        }

        currentOffset = Mathf.Lerp(currentOffset, targetOffset, speed * Time.fixedDeltaTime);

        transform.localRotation = Quaternion.Euler(0f, 0f, baseAngle + currentOffset);
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (col.collider.CompareTag("Player"))
        {
            player = col.transform;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.collider.CompareTag("Player") && player == col.transform)
        {
            player = null;
        }
    }
}