using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SilkCurtain : MonoBehaviour
{
    [Header("비단 휘장 크기 및 해상도")]
    public float width = 2.4f;
    public float height = 1.25f;
    [Range(16, 64)] public int segX = 48;
    [Range(8, 32)] public int segY = 20;

    [Header("창살 밀착 & 단방향 주름 수식")]
    public float archOpening = 0.78f;
    public float sideGather = 0.25f;
    public float pleatDepth = 0.10f;
    public float pleatCount = 10.0f;
    public float zOffset = 0.04f;
    public bool invertPleatDirection = false;

    private Mesh mesh;

    private void OnValidate() => GenerateCurvedMesh();
    private void Start() => GenerateCurvedMesh();

    public void GenerateCurvedMesh()
    {
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "SilkCurtain_CurvedMesh";
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        int vertCount = (segX + 1) * (segY + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[segX * segY * 6];

        float dir = invertPleatDirection ? -1f : 1f;

        int vIndex = 0;
        for (int y = 0; y <= segY; y++)
        {
            float v = (float)y / segY;
            for (int x = 0; x <= segX; x++)
            {
                float u = (float)x / segX;
                float centeredU = (u - 0.5f) * 2f;

                float edgePinMask = Mathf.Sin(u * Mathf.PI);

                float gatherFactor = 1f - sideGather * Mathf.Sin(v * Mathf.PI * 0.85f) * edgePinMask;
                float posX = (u - 0.5f) * width * gatherFactor;

                float archCut = Mathf.Cos(centeredU * Mathf.PI * 0.5f) * archOpening;
                float currentDrop = Mathf.Max(0.18f, height - archCut);
                float posY = -v * currentDrop;

                float wave1 = (Mathf.Sin(u * Mathf.PI * pleatCount) + 1f) * 0.5f;
                float wave2 = (Mathf.Cos(u * Mathf.PI * (pleatCount * 0.5f) + v * 1.2f) + 1f) * 0.2f;
                float outwardPleat = (wave1 + wave2) * pleatDepth * edgePinMask * (0.15f + 0.85f * v);
                float posZ = (zOffset + outwardPleat) * dir;

                vertices[vIndex] = new Vector3(posX, posY, posZ);
                uvs[vIndex] = new Vector2(u, 1f - v);
                vIndex++;
            }
        }

        int tIndex = 0;
        for (int y = 0; y < segY; y++)
        {
            for (int x = 0; x < segX; x++)
            {
                int row1 = y * (segX + 1);
                int row2 = (y + 1) * (segX + 1);

                triangles[tIndex++] = row1 + x;
                triangles[tIndex++] = row2 + x;
                triangles[tIndex++] = row1 + x + 1;

                triangles[tIndex++] = row1 + x + 1;
                triangles[tIndex++] = row2 + x;
                triangles[tIndex++] = row2 + x + 1;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
    }
}