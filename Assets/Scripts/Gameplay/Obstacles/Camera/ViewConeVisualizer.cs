using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(LineRenderer))]
public class ViewConeVisualizer : MonoBehaviour
{
    private PolygonCollider2D poly;
    private LineRenderer line;

    private void Awake()
    {
        poly = GetComponent<PolygonCollider2D>();
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.widthMultiplier = 0.05f;
    }

    private void LateUpdate()
    {
        var pts = poly.points;
        line.positionCount = pts.Length;

        for (int i = 0; i < pts.Length; i++)
            line.SetPosition(i, transform.TransformPoint(pts[i]));
    }
}
