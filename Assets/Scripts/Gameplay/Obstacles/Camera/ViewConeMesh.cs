using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ViewConeShapeBuilder : MonoBehaviour
{
    [Min(0.1f)] public float viewDistance = 4f;
    [Range(1f, 179f)] public float viewAngle = 60f;
    [Range(2, 64)] public int resolution = 10;

    private PolygonCollider2D _poly;
    private MeshFilter _mf;

    private void Awake()
    {
        Cache();
        Rebuild();
    }

    private void OnValidate()
    {
        Cache();
        Rebuild();
    }

    private void Cache()
    {
        if (!_poly) _poly = GetComponent<PolygonCollider2D>();
        if (!_mf) _mf = GetComponent<MeshFilter>();
    }

    public void Rebuild()
    {
        if (!_poly || !_mf) return;

        // ---- 1) Build points (local space), cone faces +X
        int pointCount = resolution + 2; // tip + arc points
        Vector2[] pts2 = new Vector2[pointCount];
        Vector3[] verts = new Vector3[pointCount];

        pts2[0] = Vector2.zero;
        verts[0] = Vector3.zero;

        float half = viewAngle * 0.5f;

        for (int i = 0; i <= resolution; i++)
        {
            float t = (float)i / resolution;
            float angle = -half + viewAngle * t;
            float rad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(rad) * viewDistance;
            float y = Mathf.Sin(rad) * viewDistance;

            pts2[i + 1] = new Vector2(x, y);
            verts[i + 1] = new Vector3(x, y, 0f);
        }

        // ---- 2) Apply to PolygonCollider2D
        _poly.pathCount = 1;
        _poly.SetPath(0, pts2);

        // ---- 3) Build mesh from same verts
        var mesh = new Mesh();
        mesh.name = "ViewConeMesh";

        int[] tris = new int[resolution * 3];
        for (int i = 0; i < resolution; i++)
        {
            int k = i * 3;
            tris[k] = 0;
            tris[k + 1] = i + 1;
            tris[k + 2] = i + 2;
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        _mf.sharedMesh = mesh;
    }
}
