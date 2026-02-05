using UnityEngine;

public class PlayerLaneMovement : MonoBehaviour
{
    [Header("Lanes")]
    public float laneOffsetX = 2f; // відстань між лейнами
    public int laneIndex = 1;      // 0 = left, 1 = center, 2 = right

    [Header("Movement")]
    public float moveSpeed = 12f;

    private float targetX;

    private void Start()
    {
        laneIndex = Mathf.Clamp(laneIndex, 0, 2);
        targetX = LaneToX(laneIndex);

        var p = transform.position;
        transform.position = new Vector3(targetX, p.y, p.z);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            SetLane(laneIndex - 1);

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            SetLane(laneIndex + 1);

        var p = transform.position;
        float newX = Mathf.MoveTowards(p.x, targetX, moveSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, p.y, p.z);
    }

    private void SetLane(int newLane)
    {
        laneIndex = Mathf.Clamp(newLane, 0, 2);
        targetX = LaneToX(laneIndex);
    }

    private float LaneToX(int lane)
    {
        return (lane - 1) * laneOffsetX;
    }
}
