using UnityEngine;

public class TreeBranch : MonoBehaviour
{
    public Transform pivot;
    public Transform tip;
    public float maxAngle = 25f;
    public float speed = 5f;
    public int direction = -1;

    private Transform player;
    private float baseAngleZ;
    private float baseAngleX;
    private float baseAngleY;
    private float currentOffset;

    void Start()
    {
        baseAngleZ = transform.localEulerAngles.z;
        baseAngleX = transform.localEulerAngles.x;
        baseAngleY = transform.localEulerAngles.y;

        if (baseAngleZ > 180f) baseAngleZ -= 360f;
    }

    // Huge commit message problem

    void FixedUpdate()
    {
        float targetOffset = 0f;

        if (player != null)
        {
            float totalLen = Vector2.Distance(pivot.position, tip.position);

            float distance = Vector2.Distance(pivot.position, player.position);
            
            float time = Mathf.Clamp01(distance / Mathf.Max(0.001f, totalLen));

            targetOffset = direction * maxAngle * time;
        }

        currentOffset = Mathf.Lerp(currentOffset, targetOffset, speed * Time.fixedDeltaTime);

        transform.localRotation = Quaternion.Euler(baseAngleX, baseAngleY, baseAngleZ + currentOffset);
    }

    void OnTriggerStay2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            player = col.transform;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Player") && player == col.transform)
        {
            player = null;
        }
    }
}