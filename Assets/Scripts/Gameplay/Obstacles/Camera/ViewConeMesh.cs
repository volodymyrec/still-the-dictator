using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ViewConeMesh : MonoBehaviour
{
    public float viewDistance = 4f;
    public float viewAngle = 60f; // degrees
    public int resolution = 10;

    private MeshFilter mf;

    private void Awake()
    {
        mf = GetComponent<MeshFilter>();
        GenerateMesh();
    }

    public void GenerateMesh()
    {
        if (resolution < 1) resolution = 1;

        Mesh mesh = new Mesh();
        mesh.name = "ViewConeMesh";
        mf.sharedMesh = mesh;

        int vertCount = resolution + 2;
        Vector3[] vertices = new Vector3[vertCount];
        int[] triangles = new int[resolution * 3];

        // вершина конуса в нулі (там де камера)
        vertices[0] = Vector3.zero;

        float half = viewAngle * 0.5f;

        // Конус дивиться вправо (+X)
        for (int i = 0; i <= resolution; i++)
        {
            float t = (float)i / resolution;
            float angle = -half + viewAngle * t;
            float rad = angle * Mathf.Deg2Rad;

            // напрямок: X = cos, Y = sin  => "вперед" по +X
            vertices[i + 1] = new Vector3(
                Mathf.Cos(rad) * viewDistance,
                Mathf.Sin(rad) * viewDistance,
                0f
            );
        }

        for (int i = 0; i < resolution; i++)
        {
            int k = i * 3;
            triangles[k] = 0;
            triangles[k + 1] = i + 1;
            triangles[k + 2] = i + 2;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
    }
}
