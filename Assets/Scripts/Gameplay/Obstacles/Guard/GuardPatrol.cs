using UnityEngine;

public class GuardPatrol : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;

    private float leftX;
    private float rightX;
    private int dir = 1;

    public void Setup(float leftEdgeX, float rightEdgeX)
    {
        leftX = Mathf.Min(leftEdgeX, rightEdgeX);
        rightX = Mathf.Max(leftEdgeX, rightEdgeX);
    }

    private void Update()
    {
        if (rightX <= leftX) return;

        var p = transform.position;
        p.x += dir * speed * Time.deltaTime;

        if (p.x >= rightX)
        {
            p.x = rightX;
            dir = -1;
            Face(dir);
        }
        else if (p.x <= leftX)
        {
            p.x = leftX;
            dir = 1;
            Face(dir);
        }

        transform.position = p;
    }

    private void Face(int direction)
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.flipX = direction < 0;
    }
}
