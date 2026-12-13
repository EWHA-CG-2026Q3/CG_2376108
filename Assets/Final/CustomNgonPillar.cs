using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CustomNgonPillar : MonoBehaviour
{
    [Header("석등 형태 설정")]
    [SerializeField] private int sides = 6;

    void OnEnable()
    {
        GenerateLanternPillar();
    }

    void OnValidate()
    {
        if (sides < 3) sides = 3;
        GenerateLanternPillar();
    }

    void GenerateLanternPillar()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        Mesh mesh = new Mesh();
        mesh.name = "DetailedLanternPillar";

        float[] radii = new float[] { 0.7f, 0.6f, 0.3f, 0.3f, 0.5f, 0.5f, 0.8f, 0.1f };
        float[] heights = new float[] { 0.0f, 0.2f, 0.3f, 1.5f, 1.6f, 2.0f, 2.1f, 2.5f };

        int ringCount = radii.Length;
        Vector3[] vertices = new Vector3[sides * ringCount];
        Vector2[] uvs = new Vector2[sides * ringCount];
        int[] triangles = new int[sides * (ringCount - 1) * 6];

        float angleStep = (2f * Mathf.PI) / sides;

        for (int r = 0; r < ringCount; r++)
        {
            float currentRadius = radii[r];
            float currentHeight = heights[r];
            float v = currentHeight / 2.5f;

            for (int s = 0; s < sides; s++)
            {
                float angle = s * angleStep;
                float x = Mathf.Cos(angle) * currentRadius;
                float z = Mathf.Sin(angle) * currentRadius;

                int idx = r * sides + s;
                vertices[idx] = new Vector3(x, currentHeight, z);
                uvs[idx] = new Vector2((float)s / sides * 2f, v * 2f);
            }
        }

        int tIndex = 0;
        for (int r = 0; r < ringCount - 1; r++)
        {
            int currentRing = r * sides;
            int nextRing = (r + 1) * sides;

            for (int s = 0; s < sides; s++)
            {
                int nextS = (s + 1) % sides;

                int v1 = currentRing + s;
                int v2 = currentRing + nextS;
                int v3 = nextRing + s;
                int v4 = nextRing + nextS;

                triangles[tIndex++] = v1;
                triangles[tIndex++] = v3;
                triangles[tIndex++] = v2;

                triangles[tIndex++] = v2;
                triangles[tIndex++] = v3;
                triangles[tIndex++] = v4;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();

        meshFilter.sharedMesh = mesh;
    }
}